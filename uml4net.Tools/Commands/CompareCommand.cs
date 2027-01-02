// -------------------------------------------------------------------------------------------------
// <copyright file="CompareCommand.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Tools.Commands
{
    using System;
    using System.Collections.Generic;
    using System.CommandLine;
    using System.IO;
    using System.Linq;
    using System.Xml;

    using Microsoft.Extensions.Logging;

    using Spectre.Console;

    using uml4net.CommonStructure;
    using uml4net.Extensions.Comparison;
    using uml4net.Extensions.Comparison.Comparers;
    using uml4net.Extensions.Comparison.Settings;
    using uml4net.Reporting.Generators;
    using uml4net.Reporting.Loaders;
    using uml4net.Tools.Services;

    /// <summary>
    /// The <see cref="CompareCommand"/> that compares two UML models on their content and generates a report of the changes
    /// </summary>
    public class CompareCommand : ModelCommand
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CompareCommand"/>
        /// </summary>
        public CompareCommand() : base("compare", "Compares two UML models on their content and generates a Markdown or HTML report of the changes")
        {
            this.Options.Add(new Option<FileInfo>(name: "--old-model")
            {
                Description = "The path to the UML XMI file of the old model",
                Required = true
            });

            this.Options.Add(new Option<FileInfo>(name: "--new-model")
            {
                Description = "The path to the UML XMI file of the new model",
                Required = true
            });

            var reportFileOption = new Option<FileInfo>(name: "--output-report")
            {
                Description = "The path to the report file. Supported extensions are '.md' and '.html'",
                DefaultValueFactory = parseResult => new FileInfo("comparison-report.md"),
                Required = true
            };

            reportFileOption.Aliases.Add("-o");

            this.Options.Add(reportFileOption);

            this.Options.Add(new Option<bool>(name: "--include-derived-properties")
            {
                Description = "Compare the derived properties as well",
                DefaultValueFactory = parseResult => false,
                Required = false
            });

            this.Options.Add(new Option<bool>(name: "--exclude-documentation")
            {
                Description = "Leave out the documentation (owned comments). Otherwise, its changes are listed apart",
                DefaultValueFactory = parseResult => false,
                Required = false
            });

            this.Options.Add(new Option<bool>(name: "--exclude-stereotypes")
            {
                Description = "Leave out the stereotype applications and their tagged values",
                DefaultValueFactory = parseResult => false,
                Required = false
            });

            this.Options.Add(new Option<bool>(name: "--match-on-similarity")
            {
                Description = "Match the elements that are left on their similarity. This is a guess, these matches are marked in the report",
                DefaultValueFactory = parseResult => false,
                Required = false
            });

            this.Options.Add(new Option<string>(name: "--package")
            {
                Description = "The qualified name of the package to which the comparison is restricted",
                DefaultValueFactory = parseResult => "",
                Required = false
            });

            this.Options.Add(new Option<string[]>(name: "--metaclasses")
            {
                Description = "The names of the metaclasses to which the comparison is restricted, such as Class and Property",
                AllowMultipleArgumentsPerToken = true
            });
        }

        /// <summary>
        /// The Command Handler of the <see cref="CompareCommand"/>
        /// </summary>
        public class Handler : ModelHandler
        {
            /// <summary>
            /// The (injected) report generators, one for each supported extension
            /// </summary>
            private readonly IComparisonReportGenerator[] reportGenerators;

            /// <summary>
            /// The (injected) <see cref="IModelLoader"/> used to read the models
            /// </summary>
            private readonly IModelLoader modelLoader;

            /// <summary>
            /// The (injected) <see cref="IIdenticalFilesChecker"/> used to recognise identical files without reading the models
            /// </summary>
            private readonly IIdenticalFilesChecker identicalFilesChecker;

            /// <summary>
            /// The (injected) <see cref="ILoggerFactory"/> used to set up logging
            /// </summary>
            private readonly ILoggerFactory loggerFactory;

            /// <summary>
            /// The <see cref="FileInfo"/> where the old UML model is located
            /// </summary>
            private FileInfo oldModel;

            /// <summary>
            /// The (injected) <see cref="IElementComparerFacade"/> used to validate the names of the metaclasses
            /// </summary>
            private readonly IElementComparerFacade elementComparerFacade;

            /// <summary>
            /// The <see cref="FileInfo"/> where the new UML model is located
            /// </summary>
            private FileInfo newModel;

            /// <summary>
            /// The <see cref="DefaultComparerSettings"/> with which the models are compared
            /// </summary>
            private DefaultComparerSettings settings;

            /// <summary>
            /// The <see cref="IComparisonReportGenerator"/> that supports the extension of the output report
            /// </summary>
            private IComparisonReportGenerator reportGenerator;

            /// <summary>
            /// Initializes a new instance of the <see cref="Handler"/> class.
            /// </summary>
            /// <param name="markdownReportGenerator">
            /// The (injected) <see cref="IMarkdownComparisonReportGenerator"/> that is used to generate the Markdown report
            /// </param>
            /// <param name="htmlReportGenerator">
            /// The (injected) <see cref="IHtmlComparisonReportGenerator"/> that is used to generate the HTML report
            /// </param>
            /// <param name="modelLoader">
            /// The (injected) <see cref="IModelLoader"/> used to read the models
            /// </param>
            /// <param name="identicalFilesChecker">
            /// The (injected) <see cref="IIdenticalFilesChecker"/> used to recognise identical files without reading the models
            /// </param>
            /// <param name="elementComparerFacade">
            /// The (injected) <see cref="IElementComparerFacade"/> used to validate the names of the metaclasses
            /// </param>
            /// <param name="versionChecker">
            /// The <see cref="IVersionChecker"/> used to check the github version
            /// </param>
            /// <param name="loggerFactory">
            /// The (injected) <see cref="ILoggerFactory"/> used to set up logging
            /// </param>
            public Handler(IMarkdownComparisonReportGenerator markdownReportGenerator, IHtmlComparisonReportGenerator htmlReportGenerator, IModelLoader modelLoader,
                IIdenticalFilesChecker identicalFilesChecker, IElementComparerFacade elementComparerFacade, IVersionChecker versionChecker, ILoggerFactory loggerFactory) : base(versionChecker)
            {
                this.reportGenerators = [markdownReportGenerator, htmlReportGenerator];
                this.modelLoader = modelLoader;
                this.identicalFilesChecker = identicalFilesChecker;
                this.elementComparerFacade = elementComparerFacade;
                this.loggerFactory = loggerFactory;
            }

            /// <summary>
            /// Queries the models that are read
            /// </summary>
            /// <returns>
            /// The name of the command line option and the <see cref="FileInfo"/> of each model
            /// </returns>
            protected override IEnumerable<(string Option, FileInfo InputModel)> QueryInputModels()
            {
                return [("--old-model", this.oldModel), ("--new-model", this.newModel)];
            }

            /// <summary>
            /// Queries the name of the type of report that is generated
            /// </summary>
            /// <returns>
            /// human-readable name of the report type
            /// </returns>
            protected override string QueryReportType()
            {
                return this.reportGenerator.QueryReportType();
            }

            /// <summary>
            /// Verifies whether the extension of the output report is valid or not
            /// </summary>
            /// <returns>
            /// A Tuple of bool and string, where the string contains a description of the verification.
            /// Either stating that the extension is valid or not.
            /// </returns>
            protected override Tuple<bool, string> IsValidReportExtension()
            {
                this.reportGenerator = Array.Find(this.reportGenerators, x => x.IsValidReportExtension(this.OutputReport).Item1);

                return this.reportGenerator != null
                    ? this.reportGenerator.IsValidReportExtension(this.OutputReport)
                    : new Tuple<bool, string>(false, $"The Extension of the output file '{this.OutputReport.Extension}' is not supported. Supported extensions are '.md' and '.html'");
            }

            /// <summary>
            /// Process the <see cref="ParseResult"/> and set to the associated properties
            /// </summary>
            /// <param name="parseResult">
            /// The instance of <see cref="ParseResult"/> that contains the parsed commandline arguments
            /// </param>
            protected override void ProcessParseResult(ParseResult parseResult)
            {
                base.ProcessParseResult(parseResult);

                this.oldModel = parseResult.GetValue<FileInfo>("--old-model");
                this.newModel = parseResult.GetValue<FileInfo>("--new-model");

                this.settings = new DefaultComparerSettings
                {
                    IncludeDerivedProperties = parseResult.GetValue<bool>("--include-derived-properties"),
                    IncludeDocumentation = !parseResult.GetValue<bool>("--exclude-documentation"),
                    IncludeStereotypes = !parseResult.GetValue<bool>("--exclude-stereotypes"),
                    MatchOnSimilarity = parseResult.GetValue<bool>("--match-on-similarity"),
                    PackageName = parseResult.GetValue<string>("--package"),
                    Metaclasses = [.. parseResult.GetValue<string[]>("--metaclasses") ?? []]
                };
            }

            /// <summary>
            /// validates the options
            /// </summary>
            /// <returns>
            /// true when the options are valid, false when not
            /// </returns>
            protected override bool InputValidation()
            {
                if (!base.InputValidation())
                {
                    return false;
                }

                // identical files are not read, so the comparer does not always get to validate the names
                var unknownMetaclasses = this.settings.Metaclasses.Except(this.elementComparerFacade.Metaclasses).OrderBy(x => x, StringComparer.Ordinal).ToList();

                if (unknownMetaclasses.Count == 0)
                {
                    return true;
                }

                AnsiConsole.WriteLine("");
                AnsiConsole.MarkupLine("[red]The specified metaclasses are not concrete UML metaclasses[/]");
                AnsiConsole.MarkupLine($"[purple]{Markup.Escape(string.Join(", ", unknownMetaclasses))}[/]");
                AnsiConsole.WriteLine("");

                return false;
            }

            /// <summary>
            /// Compares the models, generates the report and writes it to the output report
            /// </summary>
            protected override void GenerateReport()
            {
                // the models have to be read to know whether the package exists
                var hash = string.IsNullOrEmpty(this.settings.PackageName)
                    ? this.identicalFilesChecker.QueryHash(this.oldModel, this.newModel, this.PathMap)
                    : null;

                var comparisonResult = hash != null
                    ? ComparisonResult.CreateForIdenticalFiles(hash)
                    : this.CompareModels();

                // the models are named as they are on the command line
                this.reportGenerator.GenerateReport(comparisonResult, this.oldModel.ToString(), this.newModel.ToString(), this.settings, this.OutputReport);
            }

            /// <summary>
            /// Reads both models and compares them on their content
            /// </summary>
            /// <returns>
            /// The <see cref="ComparisonResult"/>
            /// </returns>
            private ComparisonResult CompareModels()
            {
                using var comparer = UmlComparerBuilder.Create()
                    .UsingSettings(this.settings)
                    .WithLogger(this.loggerFactory)
                    .Build();

                return comparer.Compare(this.LoadRootElements(this.oldModel), this.LoadRootElements(this.newModel));
            }

            /// <summary>
            /// Loads the root elements of a model, and of the documents that it refers to
            /// </summary>
            /// <param name="model">
            /// The <see cref="FileInfo"/> of the model
            /// </param>
            /// <returns>
            /// The root elements
            /// </returns>
            /// <exception cref="InvalidDataException">
            /// Thrown when the file is not valid XML, and when it holds no UML elements, since a report without changes would then
            /// be misleading
            /// </exception>
            private List<IElement> LoadRootElements(FileInfo model)
            {
                try
                {
                    var rootElements = this.modelLoader.Load(model, model.Directory, this.UseStrictReading, this.PathMap).RootElements.OfType<IElement>().ToList();

                    return rootElements.Count > 0 ? rootElements : throw new InvalidDataException($"The file {model} does not contain UML elements.");
                }
                catch (XmlException ex)
                {
                    // the message of the exception does not say in which of both models the error is
                    throw new InvalidDataException($"The model {model} can not be read, it is not valid XML: {ex.Message}", ex);
                }
            }
        }
    }
}
