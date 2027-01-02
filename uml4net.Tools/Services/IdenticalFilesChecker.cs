// -------------------------------------------------------------------------------------------------
// <copyright file="IdenticalFilesChecker.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Tools.Services
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Xml;
    using System.Xml.Schema;

    using Microsoft.Extensions.Logging;

    using uml4net.CommonStructure;
    using uml4net.xmi.ReferenceResolver;
    using uml4net.xmi.Resources;
    using uml4net.xmi.Settings;

    /// <summary>
    /// The purpose of the <see cref="IdenticalFilesChecker"/> is to find out, without reading the models, whether two model
    /// files hold the same model because the files are identical
    /// </summary>
    /// <remarks>
    /// The references to other documents are resolved with the <see cref="ExternalReferenceResolver"/> that is used to read a
    /// model, such that the documents that are checked are the ones that would be read
    /// </remarks>
    public class IdenticalFilesChecker : IIdenticalFilesChecker
    {
        /// <summary>
        /// The (injected) <see cref="ILoggerFactory"/> used to set up logging
        /// </summary>
        private readonly ILoggerFactory loggerFactory;

        /// <summary>
        /// The <see cref="ILogger"/> used to log
        /// </summary>
        private readonly ILogger<IdenticalFilesChecker> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="IdenticalFilesChecker"/> class.
        /// </summary>
        /// <param name="loggerFactory">
        /// The (injected) <see cref="ILoggerFactory"/> used to set up logging
        /// </param>
        public IdenticalFilesChecker(ILoggerFactory loggerFactory)
        {
            this.loggerFactory = loggerFactory;
            this.logger = loggerFactory.CreateLogger<IdenticalFilesChecker>();
        }

        /// <summary>
        /// Queries the SHA-256 hash of two model files when they are identical, and the documents that they refer to are
        /// identical as well
        /// </summary>
        /// <param name="oldModel">
        /// The <see cref="FileInfo"/> of the old model
        /// </param>
        /// <param name="newModel">
        /// The <see cref="FileInfo"/> of the new model
        /// </param>
        /// <param name="pathMap">
        /// a dictionary of key-value pairs used to map PATHMAP references to local xmi files
        /// </param>
        /// <returns>
        /// The hash, or null when the files differ or when it can not be established that the documents they refer to are
        /// identical. The models then have to be read and compared
        /// </returns>
        public string QueryHash(FileInfo oldModel, FileInfo newModel, Dictionary<string, string> pathMap)
        {
            ArgumentNullException.ThrowIfNull(oldModel);
            ArgumentNullException.ThrowIfNull(newModel);
            ArgumentNullException.ThrowIfNull(pathMap);

            using var oldStream = oldModel.OpenRead();
            using var newStream = newModel.OpenRead();

            var hash = QueryHash(oldStream);

            if (hash != QueryHash(newStream))
            {
                if (this.logger.IsEnabled(LogLevel.Information))
                {
                    this.logger.LogInformation("The files {OldModel} and {NewModel} have different hashes", oldModel.FullName, newModel.FullName);
                }

                return null;
            }

            if (!this.TryQueryReferencedDocumentHashes(oldModel, pathMap, out var oldHashes)
                || !this.TryQueryReferencedDocumentHashes(newModel, pathMap, out var newHashes)
                || oldHashes.Count != newHashes.Count || oldHashes.Except(newHashes).Any())
            {
                if (this.logger.IsEnabled(LogLevel.Information))
                {
                    this.logger.LogInformation("The files {OldModel} and {NewModel} are identical, but it can not be established that the documents they refer to are as well", oldModel.FullName, newModel.FullName);
                }

                return null;
            }

            return hash;
        }

        /// <summary>
        /// Tries to query the hash of each document that a model file refers to, directly or through another document
        /// </summary>
        /// <param name="model">
        /// The <see cref="FileInfo"/> of the model
        /// </param>
        /// <param name="pathMap">
        /// a dictionary of key-value pairs used to map PATHMAP references to local xmi files
        /// </param>
        /// <param name="hashes">
        /// The hashes by the name of the document as used in the references, which are only complete when the method returns true
        /// </param>
        /// <returns>
        /// true when all documents are resolved and read, false otherwise
        /// </returns>
        private bool TryQueryReferencedDocumentHashes(FileInfo model, Dictionary<string, string> pathMap, out Dictionary<string, string> hashes)
        {
            hashes = new Dictionary<string, string>();

            var settings = new DefaultSettings { LocalReferenceBasePath = model.DirectoryName, PathMaps = pathMap };
            var cache = new XmiElementCache();
            var resolver = new ExternalReferenceResolver(new ResourceLoader(), cache, settings, this.loggerFactory.CreateLogger<ExternalReferenceResolver>());

            resolver.RegisterDocumentLocation(model.Name, model.FullName);

            var referencedDocuments = new HashSet<string>();
            var documents = new Queue<(string Name, Stream Stream)>();
            documents.Enqueue((model.Name, model.OpenRead()));

            try
            {
                while (documents.Count > 0)
                {
                    var (name, stream) = documents.Dequeue();

                    using (stream)
                    {
                        if (name != model.Name)
                        {
                            hashes[name] = QueryHash(stream);
                            stream.Position = 0;
                        }

                        // the resolver resolves the references of the elements in the cache
                        var references = QueryReferences(stream);
                        cache.TryAdd(new Comment { XmiId = "references", DocumentName = name, MultiValueReferencePropertyIdentifiers = { ["href"] = references } });
                        referencedDocuments.UnionWith(references.Select(x => x.Split('#')[0]));
                    }

                    foreach (var document in resolver.TryResolve(name))
                    {
                        documents.Enqueue(document);
                    }
                }
            }
            catch (XmlException exception)
            {
                this.logger.LogWarning(exception, "The references of {Model} can not be read", model.FullName);
                return false;
            }
            finally
            {
                foreach (var (_, stream) in documents)
                {
                    stream.Dispose();
                }
            }

            referencedDocuments.Remove(model.Name);

            return referencedDocuments.All(hashes.ContainsKey);
        }

        /// <summary>
        /// Queries the references to other documents. Every attribute is looked at, since a reference is read from an
        /// <c>href</c> as well as from the attribute of the property itself. A text that looks like a reference can not be
        /// resolved, in which case the models are compared
        /// </summary>
        /// <param name="stream">
        /// The <see cref="Stream"/> that holds the document
        /// </param>
        /// <returns>
        /// The references, such as <c>PrimitiveTypes.xmi#String</c>
        /// </returns>
        private static List<string> QueryReferences(Stream stream)
        {
            var references = new HashSet<string>();

            using var streamReader = new StreamReader(stream);
            using var xmlReader = XmlReader.Create(streamReader);

            while (xmlReader.Read())
            {
                // the value of a MOF tag and the body of a comment or an expression are text; the value of a qualifier and the
                // body of a clause are references
                var textAttribute = xmlReader.LocalName switch
                {
                    "Tag" => "value",
                    "clause" => null,
                    _ => "body"
                };

                while (xmlReader.MoveToNextAttribute())
                {
                    if (xmlReader.Prefix == "xmlns" || xmlReader.NamespaceURI == XmlSchema.InstanceNamespace || xmlReader.LocalName == textAttribute)
                    {
                        continue;
                    }

                    // an attribute can hold several references, one that starts with # is to an element of the document itself
                    references.UnionWith(xmlReader.Value.Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Where(x => x.Split('#') is [{ Length: > 0 }, { Length: > 0 }]));
                }
            }

            return references.ToList();
        }

        /// <summary>
        /// Queries the SHA-256 hash of a stream
        /// </summary>
        /// <param name="stream">
        /// The <see cref="Stream"/>
        /// </param>
        /// <returns>
        /// The hash, in hexadecimal notation
        /// </returns>
        private static string QueryHash(Stream stream)
        {
            return Convert.ToHexString(SHA256.HashData(stream));
        }
    }
}
