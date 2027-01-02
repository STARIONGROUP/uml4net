// -------------------------------------------------------------------------------------------------
// <copyright file="ComparisonReportPayloadFactory.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Reporting.Payload
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    using uml4net.Classification;
    using uml4net.CommonStructure;
    using uml4net.Extensions.Comparison;
    using uml4net.Extensions.Comparison.Settings;
    using uml4net.Packages;
    using uml4net.Profiling;

    /// <summary>
    /// The purpose of the <see cref="ComparisonReportPayloadFactory"/> class is to create an instance of
    /// <see cref="ComparisonReportPayload"/> based on an instance of <see cref="ComparisonResult"/>
    /// </summary>
    public static class ComparisonReportPayloadFactory
    {
        /// <summary>
        /// The separator of the names in a qualified name
        /// </summary>
        private const string Separator = "::";

        /// <summary>
        /// Creates a <see cref="ComparisonReportPayload"/>
        /// </summary>
        /// <param name="comparisonResult">
        /// The <see cref="ComparisonResult"/> that holds the changes
        /// </param>
        /// <param name="oldModelName">
        /// The name of the old model
        /// </param>
        /// <param name="newModelName">
        /// The name of the new model
        /// </param>
        /// <param name="settings">
        /// The <see cref="IUmlComparerSettings"/> with which the models were compared
        /// </param>
        /// <returns>
        /// an instance of <see cref="ComparisonReportPayload"/>
        /// </returns>
        public static ComparisonReportPayload CreateComparisonReportPayload(ComparisonResult comparisonResult, string oldModelName, string newModelName, IUmlComparerSettings settings)
        {
            if (comparisonResult == null)
            {
                throw new ArgumentNullException(nameof(comparisonResult));
            }

            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            var counts = Enum.GetValues(typeof(ModelChangeKind)).Cast<ModelChangeKind>()
                .Select(kind => CreateCount(kind.ToString(), comparisonResult.Changes.Where(x => x.Kind == kind).ToList()))
                .ToList();

            return new ComparisonReportPayload
            {
                OldModelName = oldModelName,
                NewModelName = newModelName,
                Options = CreateOptions(settings),
                Counts = counts,
                Total = CreateCount("Total", comparisonResult.Changes),
                HasChanges = comparisonResult.HasChanges,
                HasLikelyMatches = comparisonResult.Changes.Any(x => x.Match is { IsLikely: true }),
                IdenticalFilesHash = comparisonResult.IdenticalFilesHash,
                Packages = CreatePackages(comparisonResult.Changes.Where(x => !x.IsDocumentation)),
                DocumentationPackages = CreatePackages(comparisonResult.Changes.Where(x => x.IsDocumentation)),
                UndeterminedReferences = comparisonResult.UndeterminedReferences.Select(CreateUndeterminedReference).ToList(),
                StereotypesComparedAsText = comparisonResult.StereotypesComparedAsText
            };
        }

        /// <summary>
        /// Creates the number of changes of a kind
        /// </summary>
        /// <param name="kind">
        /// The name of the kind
        /// </param>
        /// <param name="changes">
        /// The changes
        /// </param>
        /// <returns>
        /// The <see cref="ComparisonReportCount"/>
        /// </returns>
        private static ComparisonReportCount CreateCount(string kind, IReadOnlyList<ModelChange> changes)
        {
            return new ComparisonReportCount
            {
                Kind = kind,
                Model = changes.Count(x => !x.IsDocumentation),
                Documentation = changes.Count(x => x.IsDocumentation)
            };
        }

        /// <summary>
        /// Creates the options that are shown in the report
        /// </summary>
        /// <param name="settings">
        /// The <see cref="IUmlComparerSettings"/>
        /// </param>
        /// <returns>
        /// The options
        /// </returns>
        private static List<ComparisonReportOption> CreateOptions(IUmlComparerSettings settings)
        {
            static string YesNo(bool value) => value ? "yes" : "no";

            var similarity = settings.MatchOnSimilarity
                ? $"yes, from {settings.SimilarityThreshold.ToString(CultureInfo.InvariantCulture)}"
                : "no";

            return
            [
                new ComparisonReportOption { Name = "Derived properties", Value = YesNo(settings.IncludeDerivedProperties) },
                new ComparisonReportOption { Name = "Documentation", Value = YesNo(settings.IncludeDocumentation) },
                new ComparisonReportOption { Name = "Stereotypes", Value = YesNo(settings.IncludeStereotypes) },
                new ComparisonReportOption { Name = "Match on similarity", Value = similarity },
                new ComparisonReportOption { Name = "Package", Value = string.IsNullOrEmpty(settings.PackageName) ? "all" : settings.PackageName },
                new ComparisonReportOption { Name = "Metaclasses", Value = settings.Metaclasses.Count == 0 ? "all" : string.Join(", ", settings.Metaclasses.OrderBy(x => x, StringComparer.Ordinal)) }
            ];
        }

        /// <summary>
        /// Groups changes by package, and then by element
        /// </summary>
        /// <param name="changes">
        /// The changes
        /// </param>
        /// <returns>
        /// The packages, ordered by name
        /// </returns>
        private static List<ComparisonReportPackage> CreatePackages(IEnumerable<ModelChange> changes)
        {
            return changes
                .GroupBy(x => QueryQualifiedName(QueryPackage(x.Element)))
                .OrderBy(x => x.Key, StringComparer.Ordinal)
                .Select(x => new ComparisonReportPackage
                {
                    Name = x.Key,
                    Elements = x.GroupBy(y => y.Element).Select(y => CreateElement(y.Key, y.ToList())).ToList()
                })
                .ToList();
        }

        /// <summary>
        /// Creates a changed element
        /// </summary>
        /// <param name="element">
        /// The <see cref="IElement"/>
        /// </param>
        /// <param name="changes">
        /// The changes of the element
        /// </param>
        /// <returns>
        /// The <see cref="ComparisonReportElement"/>
        /// </returns>
        private static ComparisonReportElement CreateElement(IElement element, List<ModelChange> changes)
        {
            return new ComparisonReportElement
            {
                Metaclass = element.GetType().Name,
                Name = QueryNameInPackage(element),
                IsLikelyMatch = changes.Exists(x => x.Match is { IsLikely: true }),
                Changes = changes.Select(CreateChange).ToList()
            };
        }

        /// <summary>
        /// Creates a change
        /// </summary>
        /// <param name="change">
        /// The <see cref="ModelChange"/>
        /// </param>
        /// <returns>
        /// The <see cref="ComparisonReportChange"/>
        /// </returns>
        private static ComparisonReportChange CreateChange(ModelChange change)
        {
            var propertyName = change.PropertyName ?? string.Empty;

            if (change.StereotypeName != null)
            {
                propertyName = $"«{change.StereotypeName}» {propertyName}".TrimEnd();
            }

            // the text of a comment says what was added or removed, it has no name
            return new ComparisonReportChange
            {
                Kind = change.Kind.ToString(),
                PropertyName = propertyName,
                OldValue = change.NewElement == null && change.OldElement is IComment oldComment ? oldComment.Body : QueryText(change.OldValue),
                NewValue = change.OldElement == null && change.NewElement is IComment newComment ? newComment.Body : QueryText(change.NewValue)
            };
        }

        /// <summary>
        /// Creates a reference that could not be compared
        /// </summary>
        /// <param name="undeterminedReference">
        /// The <see cref="UndeterminedReference"/>
        /// </param>
        /// <returns>
        /// The <see cref="ComparisonReportChange"/>
        /// </returns>
        private static ComparisonReportChange CreateUndeterminedReference(UndeterminedReference undeterminedReference)
        {
            return new ComparisonReportChange
            {
                ElementName = QueryQualifiedName(undeterminedReference.NewElement),
                PropertyName = undeterminedReference.PropertyName,
                OldValue = QueryText(undeterminedReference.OldValue),
                NewValue = QueryText(undeterminedReference.NewValue)
            };
        }

        /// <summary>
        /// Queries the package under which the changes of an element are shown: the nearest one that contains it, or the
        /// element itself for a root package
        /// </summary>
        /// <param name="element">
        /// The <see cref="IElement"/>
        /// </param>
        /// <returns>
        /// The package
        /// </returns>
        private static IElement QueryPackage(IElement element)
        {
            var container = element;

            while (container.Possessor != null)
            {
                container = container.Possessor;

                if (container is IPackage)
                {
                    return container;
                }
            }

            return container;
        }

        /// <summary>
        /// Queries the name of an element in the package under which its changes are shown
        /// </summary>
        /// <param name="element">
        /// The <see cref="IElement"/>
        /// </param>
        /// <returns>
        /// The name, such as <c>Vehicle::mass</c>
        /// </returns>
        private static string QueryNameInPackage(IElement element)
        {
            return element.Possessor == null || element.Possessor is IPackage
                ? QueryName(element)
                : $"{QueryNameInPackage(element.Possessor)}{Separator}{QueryName(element)}";
        }

        /// <summary>
        /// Queries the qualified name of an element
        /// </summary>
        /// <param name="element">
        /// The <see cref="IElement"/>
        /// </param>
        /// <returns>
        /// The qualified name, such as <c>Vehicles::Vehicle::mass</c>
        /// </returns>
        private static string QueryQualifiedName(IElement element)
        {
            return element.Possessor == null
                ? QueryName(element)
                : $"{QueryQualifiedName(element.Possessor)}{Separator}{QueryName(element)}";
        }

        /// <summary>
        /// Queries the name of an element. An element without a name is shown as its metaclass
        /// </summary>
        /// <param name="element">
        /// The <see cref="IElement"/>
        /// </param>
        /// <returns>
        /// The name
        /// </returns>
        private static string QueryName(IElement element)
        {
            return element switch
            {
                INamedElement { Name: { Length: > 0 } name } => name,
                IGeneralization { General.Name: { Length: > 0 } general } => $"(Generalization {general})",
                IPackageImport { ImportedPackage.Name: { Length: > 0 } importedPackage } => $"(PackageImport {importedPackage})",
                IPackageMerge { MergedPackage.Name: { Length: > 0 } mergedPackage } => $"(PackageMerge {mergedPackage})",
                _ => $"({element.GetType().Name})"
            };
        }

        /// <summary>
        /// Queries the text that shows a value
        /// </summary>
        /// <param name="value">
        /// The value: that of a property, an element, a stereotype application or a list of them
        /// </param>
        /// <returns>
        /// The text, empty for null
        /// </returns>
        private static string QueryText(object value)
        {
            return value switch
            {
                null => string.Empty,
                string text => text,
                bool boolean => boolean ? "true" : "false",
                Enum literal => literal.ToString().Substring(0, 1).ToLowerInvariant() + literal.ToString().Substring(1),
                IElement element => QueryQualifiedName(element),
                StereoTypeApplication application => $"{application.Stereotype?.Name ?? application.StereoTypeName} of {QueryText(application.ExtendedElement)}",
                IEnumerable values => string.Join("\n", values.Cast<object>().Select(QueryText)),
                _ => Convert.ToString(value, CultureInfo.InvariantCulture)
            };
        }
    }
}
