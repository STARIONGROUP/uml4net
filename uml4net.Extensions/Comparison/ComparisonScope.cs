// -------------------------------------------------------------------------------------------------
// <copyright file="ComparisonScope.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using uml4net.Extensions.Comparison.Matching;
    using uml4net.Extensions.Comparison.Settings;
    using uml4net.Packages;

    /// <summary>
    /// The purpose of the <see cref="ComparisonScope"/> is to determine of which elements the changes are reported, based on
    /// the <see cref="IUmlComparerSettings"/>. Both models are always matched as a whole
    /// </summary>
    internal sealed class ComparisonScope
    {
        /// <summary>
        /// The <see cref="IUmlComparerSettings"/>
        /// </summary>
        private readonly IUmlComparerSettings settings;

        /// <summary>
        /// The packages whose changes are reported, null for the whole model
        /// </summary>
        private readonly HashSet<ModelNode> packages;

        /// <summary>
        /// Initializes a new instance of the <see cref="ComparisonScope"/> class.
        /// </summary>
        /// <param name="settings">
        /// The <see cref="IUmlComparerSettings"/>
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> that holds both models and the matches between them
        /// </param>
        /// <param name="supportedMetaclasses">
        /// The names of the metaclasses that are supported
        /// </param>
        /// <exception cref="InvalidComparisonSettingsException">
        /// Thrown when the settings name a package or metaclass that does not exist, since a result without changes would
        /// then be misleading
        /// </exception>
        public ComparisonScope(IUmlComparerSettings settings, IMatchingContext matchingContext, IReadOnlyCollection<string> supportedMetaclasses)
        {
            this.settings = settings;

            var unknownMetaclasses = settings.Metaclasses.Except(supportedMetaclasses).OrderBy(x => x, StringComparer.Ordinal).ToList();

            if (unknownMetaclasses.Count > 0)
            {
                throw new InvalidComparisonSettingsException($"The comparison can not be restricted to: {string.Join(", ", unknownMetaclasses)}. These are not concrete UML metaclasses.");
            }

            if (string.IsNullOrEmpty(settings.PackageName))
            {
                return;
            }

            this.packages = new HashSet<ModelNode>(QueryPackages(matchingContext, settings.PackageName));

            if (this.packages.Count == 0)
            {
                throw new InvalidComparisonSettingsException($"The comparison can not be restricted to the package {settings.PackageName}. It does not exist in the old or the new model.");
            }
        }

        /// <summary>
        /// Queries whether the changes of an element are reported
        /// </summary>
        /// <param name="node">
        /// The <see cref="ModelNode"/> of the element
        /// </param>
        /// <returns>
        /// true when the changes are reported
        /// </returns>
        public bool Contains(ModelNode node)
        {
            if (this.settings.Metaclasses.Count > 0 && !this.settings.Metaclasses.Contains(node.Metaclass))
            {
                return false;
            }

            if (!this.settings.IncludeDocumentation && node.IsDocumentation)
            {
                return false;
            }

            if (this.packages == null)
            {
                return true;
            }

            for (var ancestor = node; ancestor != null; ancestor = ancestor.Owner)
            {
                if (this.packages.Contains(ancestor))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Queries whether an element that was added is reported: it is when its changes are, and when it is not part of
        /// another added element that is reported
        /// </summary>
        /// <param name="node">
        /// The <see cref="ModelNode"/> of the element
        /// </param>
        /// <param name="isAdded">
        /// Queries whether an element was added
        /// </param>
        /// <returns>
        /// true when the element is reported
        /// </returns>
        public bool IsTopmost(ModelNode node, Func<ModelNode, bool> isAdded)
        {
            if (!this.Contains(node))
            {
                return false;
            }

            for (var owner = node.Owner; owner != null && isAdded(owner); owner = owner.Owner)
            {
                if (this.Contains(owner))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Queries the packages with a qualified name in either model, and the packages that these are matched with: these have
        /// another name when the package, or one that contains it, was renamed or moved
        /// </summary>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> that holds both models and the matches between them
        /// </param>
        /// <param name="packageName">
        /// The qualified name
        /// </param>
        /// <returns>
        /// The packages
        /// </returns>
        private static IEnumerable<ModelNode> QueryPackages(IMatchingContext matchingContext, string packageName)
        {
            foreach (var oldNode in matchingContext.OldModel.Nodes.Where(x => x.Element is IPackage && QueryQualifiedName(x) == packageName))
            {
                yield return oldNode;

                if (matchingContext.TryGetMatchOfOld(oldNode, out var match))
                {
                    yield return match.NewNode;
                }
            }

            foreach (var newNode in matchingContext.NewModel.Nodes.Where(x => x.Element is IPackage && QueryQualifiedName(x) == packageName))
            {
                yield return newNode;

                if (matchingContext.TryGetMatchOfNew(newNode, out var match))
                {
                    yield return match.OldNode;
                }
            }
        }

        /// <summary>
        /// Queries the qualified name of a package, from the root package
        /// </summary>
        /// <param name="node">
        /// The <see cref="ModelNode"/> of the package
        /// </param>
        /// <returns>
        /// The qualified name
        /// </returns>
        private static string QueryQualifiedName(ModelNode node)
        {
            return node.Owner == null ? node.Name : $"{QueryQualifiedName(node.Owner)}::{node.Name}";
        }
    }
}
