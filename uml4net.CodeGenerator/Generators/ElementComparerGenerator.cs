// -------------------------------------------------------------------------------------------------
// <copyright file="ElementComparerGenerator.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.CodeGenerator.Generators
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using uml4net.Extensions;
    using uml4net.StructuredClassifiers;
    using uml4net.xmi.Readers;

    /// <summary>
    /// A Handlebars based element comparer code generator
    /// </summary>
    public class ElementComparerGenerator : UmlHandleBarsGenerator
    {
        /// <summary>
        /// Generates the ElementComparer classes based on the <see cref="IClass"/> instances
        /// that are in the provided <see cref="XmiReaderResult"/>
        /// </summary>
        /// <param name="xmiReaderResult">
        /// the <see cref="XmiReaderResult"/> that contains the UML model to generate from
        /// </param>
        /// <param name="rootPackageXmiId">
        /// the unique identifier of the root package to report in
        /// </param>
        /// <param name="rootPackageName">
        /// the name of the root package to report in
        /// </param>
        /// <param name="outputDirectory">
        /// The target <see cref="DirectoryInfo"/>
        /// </param>
        /// <returns>
        /// an awaitable <see cref="Task"/>
        /// </returns>
        public override async Task GenerateAsync(XmiReaderResult xmiReaderResult, string rootPackageXmiId, string rootPackageName, DirectoryInfo outputDirectory)
        {
            ArgumentNullException.ThrowIfNull(xmiReaderResult);

            ArgumentNullException.ThrowIfNull(outputDirectory);

            var root = xmiReaderResult.QueryRoot(rootPackageXmiId, rootPackageName);

            var classes = root.QueryPackages()
                .SelectMany(x => x.PackagedElement.OfType<IClass>())
                .Where(x => !x.IsAbstract)
                .ToList();

            foreach (var cls in classes)
            {
                await this.GenerateElementComparerAsync(outputDirectory, cls);
            }
        }

        /// <summary>
        /// Generates the element comparer class for a concrete class
        /// </summary>
        /// <param name="outputDirectory">
        /// The target <see cref="DirectoryInfo"/>
        /// </param>
        /// <param name="class">
        /// The <see cref="IClass"/> for which the ElementComparer is to be generated
        /// </param>
        /// <returns>
        /// a string representation of the generated code
        /// </returns>
        public async Task<string> GenerateElementComparerAsync(DirectoryInfo outputDirectory, IClass @class)
        {
            ArgumentNullException.ThrowIfNull(outputDirectory);

            ArgumentNullException.ThrowIfNull(@class);

            var template = this.Templates["element-comparer-template"];

            if (@class.IsAbstract)
            {
                throw new InvalidOperationException("ElementComparer should not be abstract");
            }

            var generatedCode = template(@class);

            generatedCode = this.CodeCleanup(generatedCode);

            var fileName = $"{@class.Name}Comparer.cs";

            await WriteAsync(generatedCode, outputDirectory, fileName);

            return generatedCode;
        }

        /// <summary>
        /// Generates the ElementComparerFacade based on the <see cref="IClass"/> instances
        /// that are in the provided <see cref="XmiReaderResult"/>
        /// </summary>
        /// <param name="xmiReaderResult">
        /// the <see cref="XmiReaderResult"/> that contains the UML model to generate from
        /// </param>
        /// <param name="rootPackageXmiId">
        /// the unique identifier of the root package to report in
        /// </param>
        /// <param name="rootPackageName">
        /// the name of the root package to report in
        /// </param>
        /// <param name="outputDirectory">
        /// The target <see cref="DirectoryInfo"/>
        /// </param>
        /// <returns>
        /// an awaitable <see cref="Task"/>
        /// </returns>
        public async Task GenerateElementComparerFacadeAsync(XmiReaderResult xmiReaderResult, string rootPackageXmiId, string rootPackageName, DirectoryInfo outputDirectory)
        {
            ArgumentNullException.ThrowIfNull(xmiReaderResult);

            ArgumentNullException.ThrowIfNull(outputDirectory);

            var root = xmiReaderResult.QueryRoot(rootPackageXmiId, rootPackageName);

            var classes = root.QueryPackages()
                .SelectMany(x => x.PackagedElement.OfType<IClass>())
                .Where(x => !x.IsAbstract)
                .ToList();

            var template = this.Templates["ElementComparerFacade-template"];

            var generatedCode = template(classes);

            generatedCode = this.CodeCleanup(generatedCode);

            const string fileName = "ElementComparerFacade.cs";

            await WriteAsync(generatedCode, outputDirectory, fileName);
        }

        /// <summary>
        /// Register the custom helpers
        /// </summary>
        protected override void RegisterHelpers()
        {
            uml4net.HandleBars.StringHelper.RegisterStringHelper(this.Handlebars);
            uml4net.HandleBars.IEnumerableHelper.RegisterEnumerableHelper(this.Handlebars);
            uml4net.HandleBars.ClassHelper.RegisterClassHelper(this.Handlebars);
            uml4net.HandleBars.PropertyHelper.RegisterPropertyHelper(this.Handlebars);
            uml4net.HandleBars.GeneralizationHelper.RegisterGeneralizationHelper(this.Handlebars);
            uml4net.HandleBars.DocumentationHelper.RegisterDocumentationHelper(this.Handlebars);
            uml4net.HandleBars.EnumHelper.RegisterEnumHelper(this.Handlebars);
            uml4net.HandleBars.DecoratorHelper.RegisterDecoratorHelper(this.Handlebars);
            uml4net.HandleBars.ElementComparerHelper.RegisterElementComparerHelper(this.Handlebars);
        }

        /// <summary>
        /// Register the handlebars templates
        /// </summary>
        protected override void RegisterTemplates()
        {
            this.RegisterTemplate("element-comparer-template");
            this.RegisterTemplate("ElementComparerFacade-template");
        }
    }
}
