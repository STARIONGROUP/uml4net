// -------------------------------------------------------------------------------------------------
// <copyright file="DefaultComparerSettings.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Settings
{
    using System.Collections.Generic;

    /// <summary>
    /// Represents the default settings of the <see cref="IUmlComparer"/>
    /// </summary>
    public class DefaultComparerSettings : IUmlComparerSettings
    {
        /// <summary>
        /// Gets or sets a value indicating whether derived properties are compared as well. The default is false, since the
        /// value of a derived property follows from the other properties
        /// </summary>
        public bool IncludeDerivedProperties { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether documentation, the owned comments, is compared. The default is true;
        /// changes in documentation can be told apart by <see cref="ModelChange.IsDocumentation"/>
        /// </summary>
        public bool IncludeDocumentation { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether stereotype applications and their tagged values are compared. The
        /// default is true
        /// </summary>
        public bool IncludeStereotypes { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether elements that are left after all other strategies are matched on their
        /// similarity. The default is false, because such a match is a guess
        /// </summary>
        public bool MatchOnSimilarity { get; set; }

        /// <summary>
        /// Gets or sets the similarity, between 0 and 1, from which two elements are matched when
        /// <see cref="MatchOnSimilarity"/> is true. The default is 0.6
        /// </summary>
        public double SimilarityThreshold { get; set; } = 0.6;

        /// <summary>
        /// Gets or sets the qualified name of the package, such as <c>UML::Classification</c>, whose changes are reported.
        /// Empty, the default, to report the changes of the whole model
        /// </summary>
        public string PackageName { get; set; } = "";

        /// <summary>
        /// Gets or sets the names of the metaclasses, such as <c>Class</c>, whose changes are reported. Empty, the
        /// default, to report the changes of all metaclasses
        /// </summary>
        public HashSet<string> Metaclasses { get; set; } = [];
    }
}
