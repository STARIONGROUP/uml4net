// -------------------------------------------------------------------------------------------------
// <copyright file="IUmlComparerSettings.cs" company="Starion Group S.A.">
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
    /// The <see cref="IUmlComparerSettings"/> interface defines the settings of the <see cref="IUmlComparer"/>
    /// </summary>
    public interface IUmlComparerSettings
    {
        /// <summary>
        /// Gets or sets a value indicating whether derived properties are compared as well. The default is false, since the
        /// value of a derived property follows from the other properties
        /// </summary>
        bool IncludeDerivedProperties { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether documentation, the owned comments, is compared. The default is true;
        /// changes in documentation can be told apart by <see cref="ModelChange.IsDocumentation"/>
        /// </summary>
        bool IncludeDocumentation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether stereotype applications and their tagged values are compared. The
        /// default is true
        /// </summary>
        bool IncludeStereotypes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether elements that are left after all other strategies are matched on their
        /// similarity. The default is false, because such a match is a guess
        /// </summary>
        bool MatchOnSimilarity { get; set; }

        /// <summary>
        /// Gets or sets the similarity, between 0 and 1, from which two elements are matched when
        /// <see cref="MatchOnSimilarity"/> is true. The default is 0.6
        /// </summary>
        double SimilarityThreshold { get; set; }

        /// <summary>
        /// Gets or sets the qualified name of the package, such as <c>UML::Classification</c>, whose changes are reported.
        /// Empty, the default, to report the changes of the whole model
        /// </summary>
        string PackageName { get; set; }

        /// <summary>
        /// Gets or sets the names of the metaclasses, such as <c>Class</c>, whose changes are reported. Empty, the
        /// default, to report the changes of all metaclasses
        /// </summary>
        HashSet<string> Metaclasses { get; set; }
    }
}
