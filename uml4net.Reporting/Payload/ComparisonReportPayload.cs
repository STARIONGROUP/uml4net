// -------------------------------------------------------------------------------------------------
// <copyright file="ComparisonReportPayload.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Reporting.Payload
{
    using System.Collections.Generic;

    /// <summary>
    /// The content of a report of the changes between two UML models
    /// </summary>
    public class ComparisonReportPayload
    {
        /// <summary>
        /// Gets or sets the name of the old model
        /// </summary>
        public string OldModelName { get; set; }

        /// <summary>
        /// Gets or sets the name of the new model
        /// </summary>
        public string NewModelName { get; set; }

        /// <summary>
        /// Gets or sets the options with which the models were compared
        /// </summary>
        public IReadOnlyList<ComparisonReportOption> Options { get; set; } = [];

        /// <summary>
        /// Gets or sets the number of changes per kind
        /// </summary>
        public IReadOnlyList<ComparisonReportCount> Counts { get; set; } = [];

        /// <summary>
        /// Gets or sets the total of the <see cref="Counts"/>
        /// </summary>
        public ComparisonReportCount Total { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether there are changes
        /// </summary>
        public bool HasChanges { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether there are elements that were matched on their similarity
        /// </summary>
        public bool HasLikelyMatches { get; set; }

        /// <summary>
        /// Gets or sets the SHA-256 hash of both files when they are identical and were not compared, null otherwise
        /// </summary>
        public string IdenticalFilesHash { get; set; }

        /// <summary>
        /// Gets or sets the packages with changes, other than those in documentation
        /// </summary>
        public IReadOnlyList<ComparisonReportPackage> Packages { get; set; } = [];

        /// <summary>
        /// Gets or sets the packages with changes in documentation
        /// </summary>
        public IReadOnlyList<ComparisonReportPackage> DocumentationPackages { get; set; } = [];

        /// <summary>
        /// Gets or sets the references that could not be compared
        /// </summary>
        public IReadOnlyList<ComparisonReportChange> UndeterminedReferences { get; set; } = [];

        /// <summary>
        /// Gets or sets the names of the stereotypes whose tagged values were compared as text
        /// </summary>
        public IReadOnlyList<string> StereotypesComparedAsText { get; set; } = [];
    }

    /// <summary>
    /// An option with which two models were compared
    /// </summary>
    public class ComparisonReportOption
    {
        /// <summary>
        /// Gets or sets the name of the option
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the value of the option
        /// </summary>
        public string Value { get; set; }
    }

    /// <summary>
    /// The number of changes of a kind
    /// </summary>
    public class ComparisonReportCount
    {
        /// <summary>
        /// Gets or sets the kind of change
        /// </summary>
        public string Kind { get; set; }

        /// <summary>
        /// Gets or sets the number of changes, other than those in documentation
        /// </summary>
        public int Model { get; set; }

        /// <summary>
        /// Gets or sets the number of changes in documentation
        /// </summary>
        public int Documentation { get; set; }
    }

    /// <summary>
    /// A package with changes
    /// </summary>
    public class ComparisonReportPackage
    {
        /// <summary>
        /// Gets or sets the qualified name of the package
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the changed elements
        /// </summary>
        public IReadOnlyList<ComparisonReportElement> Elements { get; set; } = [];
    }

    /// <summary>
    /// A changed element
    /// </summary>
    public class ComparisonReportElement
    {
        /// <summary>
        /// Gets or sets the name of the metaclass
        /// </summary>
        public string Metaclass { get; set; }

        /// <summary>
        /// Gets or sets the name of the element in its package
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the element was matched on its similarity
        /// </summary>
        public bool IsLikelyMatch { get; set; }

        /// <summary>
        /// Gets or sets the changes of the element
        /// </summary>
        public IReadOnlyList<ComparisonReportChange> Changes { get; set; } = [];
    }

    /// <summary>
    /// A change of an element, or a reference that could not be compared
    /// </summary>
    public class ComparisonReportChange
    {
        /// <summary>
        /// Gets or sets the name of the element, only set for a reference that could not be compared
        /// </summary>
        public string ElementName { get; set; }

        /// <summary>
        /// Gets or sets the kind of change
        /// </summary>
        public string Kind { get; set; }

        /// <summary>
        /// Gets or sets the name of the property, or of the stereotype and the tagged value
        /// </summary>
        public string PropertyName { get; set; }

        /// <summary>
        /// Gets or sets the value in the old model
        /// </summary>
        public string OldValue { get; set; }

        /// <summary>
        /// Gets or sets the value in the new model
        /// </summary>
        public string NewValue { get; set; }
    }
}
