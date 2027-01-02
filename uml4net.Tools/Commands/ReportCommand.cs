// -------------------------------------------------------------------------------------------------
// <copyright file="ReportCommand.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Tools.Commands
{
    using System.CommandLine;
    using System.IO;

    /// <summary>
    /// Abstract super class from which all report commands shall inherit
    /// </summary>
    public abstract class ReportCommand : ModelCommand
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReportCommand"/>
        /// </summary>
        /// <param name="name">The name of the command.</param>
        /// <param name="description">The description of the command, shown in help.</param>
        protected ReportCommand(string name, string description = null) : base(name, description)
        {
            var inputModelFileOption = new Option<FileInfo>(name: "--input-model")
            {
                Description = "The path to the UML XMI file",
                DefaultValueFactory = parseResult => new FileInfo("model.xmi"),
                Required = true
            };
    
            inputModelFileOption.Aliases.Add("-i");

            this.Options.Add(inputModelFileOption);

            var xmiIdOption = new Option<string>(name: "--root-package-xmi-id")
            {
                Description = "The unique identifier of the of the root package to report on",
                DefaultValueFactory = parseResult => "",
                Required = false
            };

            xmiIdOption.Aliases.Add("-rmi");

            this.Options.Add(xmiIdOption);

            var rootPackageNameOption = new Option<string>(name: "--root-package-name")
            {
                Description = "The name of the of the root package to report on",
                DefaultValueFactory = parseResult => "",
                Required = false
            };

            rootPackageNameOption.Aliases.Add("-rn");

            this.Options.Add(rootPackageNameOption);
        }
    }
}
