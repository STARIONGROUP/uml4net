// -------------------------------------------------------------------------------------------------
// <copyright file="ReportHandler.cs" company="Starion Group S.A.">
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

    using Spectre.Console;

    using uml4net.Reporting.Generators;
    using uml4net.Tools.Services;

    /// <summary>
    /// Abstract super class from which all Report <see cref="ReportHandler"/>s need to derive
    /// </summary>
    public abstract class ReportHandler : ModelHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReportHandler"/>
        /// </summary>
        /// <param name="reportGenerator">
        /// The <see cref="IReportGenerator"/> used to generate a UML report
        /// </param>
        /// <param name="versionChecker">
        /// The <see cref="IVersionChecker"/> used to check the github version
        /// </param>
        protected ReportHandler(IReportGenerator reportGenerator, IVersionChecker versionChecker) : base(versionChecker)
        {
            this.ReportGenerator = reportGenerator ?? throw new ArgumentNullException(nameof(reportGenerator));
        }

        /// <summary>
        /// The <see cref="IReportGenerator"/> used to generate a UML report
        /// </summary>
        public IReportGenerator ReportGenerator { get; private set; }

        /// <summary>
        /// The <see cref="FileInfo"/> where the UML model is located that is to be read
        /// </summary>
        private FileInfo inputModel;

        /// <summary>
        /// The unique identifier of the root package to report on
        /// </summary>
        private string rootPackageXmiId;

        /// <summary>
        /// The name of the root package to report on
        /// </summary>
        private string rootPackageName;

        /// <summary>
        /// Queries the models that are read
        /// </summary>
        /// <returns>
        /// The name of the command line option and the <see cref="FileInfo"/> of each model
        /// </returns>
        protected override IEnumerable<(string Option, FileInfo InputModel)> QueryInputModels()
        {
            return [("--input-model", this.inputModel)];
        }

        /// <summary>
        /// Queries the name of the type of report that is generated
        /// </summary>
        /// <returns>
        /// human-readable name of the report type
        /// </returns>
        protected override string QueryReportType()
        {
            return this.ReportGenerator.QueryReportType();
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
            return this.ReportGenerator.IsValidReportExtension(this.OutputReport);
        }

        /// <summary>
        /// Generates the report and writes it to the output report
        /// </summary>
        protected override void GenerateReport()
        {
            this.ReportGenerator.GenerateReport(this.inputModel, this.inputModel.Directory, this.rootPackageXmiId, this.rootPackageName, this.UseStrictReading, this.PathMap, this.OutputReport);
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

            this.inputModel = parseResult.GetValue<FileInfo>("--input-model");
            this.rootPackageXmiId = parseResult.GetValue<string>("--root-package-xmi-id");
            this.rootPackageName = parseResult.GetValue<string>("--root-package-name");

            // --include-operations only applies to the inspection report, and is only defined on the inspect command
            if (this.ReportGenerator is IModelInspector modelInspector
                && parseResult.CommandResult.Command.Options.Any(option => option.Name == "--include-operations"))
            {
                modelInspector.IncludeOperations = parseResult.GetValue<bool>("--include-operations");
            }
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

            if (string.IsNullOrEmpty(this.rootPackageXmiId) && string.IsNullOrEmpty(this.rootPackageName))
            {
                AnsiConsole.WriteLine("");
                AnsiConsole.MarkupLine($"[red]Both xmi-id and root-namespace are empty. Provide at least one[/]");
                AnsiConsole.WriteLine("");
                return false;
            }

            return true;
        }
    }
}
