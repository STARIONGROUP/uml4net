// -------------------------------------------------------------------------------------------------
// <copyright file="TestModel.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Tests.Comparison
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml.Linq;

    using Microsoft.Extensions.Logging.Abstractions;

    using uml4net.CommonStructure;
    using uml4net.Extensions.Comparison;
    using uml4net.xmi;
    using uml4net.xmi.Readers;

    /// <summary>
    /// Provides the models that the tests compare
    /// </summary>
    internal static class TestModel
    {
        /// <summary>
        /// The XML namespace of XMI
        /// </summary>
        private static readonly XNamespace Xmi = "http://www.omg.org/spec/XMI/20131001";

        /// <summary>
        /// The names of the attributes that hold text, which is not a reference even when it is equal to an <c>xmi:id</c>
        /// </summary>
        private static readonly HashSet<string> TextAttributes = ["name", "body", "value", "language", "symbol"];

        /// <summary>
        /// Gets the directory that holds the test data
        /// </summary>
        internal static string RootPath => Path.Combine(NUnit.Framework.TestContext.CurrentContext.TestDirectory, "TestData");

        /// <summary>
        /// Reads the root elements of a model file
        /// </summary>
        /// <param name="pathSegments">The path of the file in the test data</param>
        /// <returns>The root elements of all documents that were read</returns>
        internal static List<IElement> Read(params string[] pathSegments)
        {
            using var stream = File.OpenRead(Path.Combine([RootPath, .. pathSegments]));

            return Read(stream, pathSegments[^1], Path.GetDirectoryName(Path.Combine([RootPath, .. pathSegments])));
        }

        /// <summary>
        /// Reads the root elements of a model
        /// </summary>
        /// <param name="stream">The stream that holds the model</param>
        /// <param name="documentName">The name of the document</param>
        /// <param name="localReferenceBasePath">The directory in which other documents are looked for</param>
        /// <returns>The root elements of all documents that were read</returns>
        internal static List<IElement> Read(Stream stream, string documentName, string localReferenceBasePath)
        {
            return ReadDocument(stream, documentName, localReferenceBasePath).RootElements.OfType<IElement>().ToList();
        }

        /// <summary>
        /// Reads a model
        /// </summary>
        /// <param name="stream">The stream that holds the model</param>
        /// <param name="documentName">The name of the document</param>
        /// <param name="localReferenceBasePath">The directory in which other documents are looked for</param>
        /// <returns>The <see cref="XmiReaderResult"/></returns>
        internal static XmiReaderResult ReadDocument(Stream stream, string documentName, string localReferenceBasePath)
        {
            using var reader = XmiReaderBuilder.Create()
                .UsingSettings(x =>
                {
                    x.LocalReferenceBasePath = localReferenceBasePath;
                    x.UseStrictReading = false;
                    x.PathMaps = new Dictionary<string, string> { ["pathmap://UML_LIBRARIES/UMLPrimitiveTypes.library.uml"] = Path.Combine(RootPath, "PrimitiveTypes.xmi") };
                })
                .WithLogger(NullLoggerFactory.Instance)
                .Build();

            return reader.Read(stream, documentName);
        }

        /// <summary>
        /// Reads a model from text
        /// </summary>
        /// <param name="packagedElements">The content of the <c>xmi:XMI</c> element</param>
        /// <param name="documentName">The name of the document</param>
        /// <returns>The root elements</returns>
        internal static List<IElement> Parse(string packagedElements, string documentName = "model.xmi")
        {
            var text = $"""
                        <?xml version="1.0" encoding="UTF-8"?>
                        <xmi:XMI xmlns:xmi="http://www.omg.org/spec/XMI/20131001" xmlns:uml="http://www.omg.org/spec/UML/20161101" xmlns:StandardProfile="http://www.omg.org/spec/UML/20161101/StandardProfile" xmlns:custom="http://www.example.org/custom">
                        {packagedElements}
                        </xmi:XMI>
                        """;

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(text));

            return Read(stream, documentName, RootPath);
        }

        /// <summary>
        /// Reads the root elements of a model file in which every <c>xmi:id</c> is replaced by a new one
        /// </summary>
        /// <param name="pathSegments">The path of the file in the test data</param>
        /// <returns>The root elements</returns>
        internal static List<IElement> ReadWithOtherIdentifiers(params string[] pathSegments)
        {
            var path = Path.Combine([RootPath, .. pathSegments]);
            // the encoding that the document declares, such as windows-1252, is not always available
            using var textReader = new StreamReader(path, Encoding.UTF8);
            var document = XDocument.Load(textReader, LoadOptions.PreserveWhitespace);
            document.Declaration = new XDeclaration("1.0", "utf-8", null);

            var xmiNamespace = document.Root!.Name.LocalName == "XMI" ? document.Root.Name.Namespace : Xmi;

            var identifiers = document.Descendants()
                .Select(x => x.Attribute(xmiNamespace + "id")?.Value)
                .Where(x => x != null)
                .Distinct()
                .ToDictionary(x => x, _ => $"_{Guid.NewGuid():N}");

            string Replace(string value)
            {
                var tokens = value.Split(' ');

                return tokens.All(x => identifiers.ContainsKey(x.TrimStart('#')))
                    ? string.Join(" ", tokens.Select(x => x.StartsWith('#') ? $"#{identifiers[x[1..]]}" : identifiers[x]))
                    : value;
            }

            foreach (var attribute in document.Descendants().Attributes().Where(x => !TextAttributes.Contains(x.Name.LocalName) && x.Name != xmiNamespace + "type"))
            {
                attribute.Value = Replace(attribute.Value);
            }

            using var stream = new MemoryStream();
            document.Save(stream);
            stream.Position = 0;

            return Read(stream, pathSegments[^1], Path.GetDirectoryName(path));
        }

        /// <summary>
        /// Describes the changes, used in the message of a failing test
        /// </summary>
        /// <param name="result">The <see cref="ComparisonResult"/></param>
        /// <param name="maximum">The maximum number of changes that is described</param>
        /// <returns>One line for each change</returns>
        internal static string Describe(this ComparisonResult result, int maximum = 40)
        {
            return string.Join(Environment.NewLine, result.Changes.Take(maximum).Select(x => $"{x.Kind} {x.Element.GetType().Name} {x.Element.XmiId} {x.StereotypeName} {x.PropertyName}: {Describe(x.OldValue)} -> {Describe(x.NewValue)}"));
        }

        /// <summary>
        /// Describes a value
        /// </summary>
        /// <param name="value">The value</param>
        /// <returns>The description</returns>
        private static string Describe(object value)
        {
            return value switch
            {
                IXmiElement element => element.XmiId,
                string text => text,
                System.Collections.IEnumerable values => string.Join(",", values.Cast<object>().Select(Describe)),
                _ => value?.ToString() ?? "null"
            };
        }
    }
}
