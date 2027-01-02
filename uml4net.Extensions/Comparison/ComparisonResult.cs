// -------------------------------------------------------------------------------------------------
// <copyright file="ComparisonResult.cs" company="Starion Group S.A.">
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

    /// <summary>
    /// The result of the comparison of two models
    /// </summary>
    public class ComparisonResult
    {
        /// <summary>
        /// Gets or sets the changes, in the order of the new model
        /// </summary>
        public IReadOnlyList<ModelChange> Changes { get; set; } = [];

        /// <summary>
        /// Gets or sets the pairs of elements that correspond to each other, each with the strategy that matched them
        /// </summary>
        public IReadOnlyList<ElementMatch> Matches { get; set; } = [];

        /// <summary>
        /// Gets or sets the references that could not be compared because they could not be resolved; these are not counted
        /// as changes
        /// </summary>
        public IReadOnlyList<UndeterminedReference> UndeterminedReferences { get; set; } = [];

        /// <summary>
        /// Gets or sets the names of the stereotypes whose tagged values were compared as text, because their profile
        /// was not loaded
        /// </summary>
        public IReadOnlyList<string> StereotypesComparedAsText { get; set; } = [];

        /// <summary>
        /// Gets or sets the SHA-256 hash of the files when the result is based on it: the files are identical, and the
        /// models were not read or compared. Null when the models were compared on their content
        /// </summary>
        public string IdenticalFilesHash { get; set; }

        /// <summary>
        /// Gets a value indicating whether the result is based on the hash of the files and not on a comparison of the models
        /// </summary>
        public bool IsBasedOnHash => !string.IsNullOrEmpty(this.IdenticalFilesHash);

        /// <summary>
        /// Gets a value indicating whether there are changes
        /// </summary>
        public bool HasChanges => this.Changes.Count > 0;

        /// <summary>
        /// Gets the number of changes of the provided kind
        /// </summary>
        /// <param name="kind">
        /// The <see cref="ModelChangeKind"/>
        /// </param>
        /// <returns>
        /// The number of changes
        /// </returns>
        public int QueryNumberOfChanges(ModelChangeKind kind)
        {
            return this.Changes.Count(x => x.Kind == kind);
        }

        /// <summary>
        /// Creates the result for two identical files, which are not read or compared
        /// </summary>
        /// <param name="hash">
        /// The SHA-256 hash of both files
        /// </param>
        /// <returns>
        /// A <see cref="ComparisonResult"/> without changes that is based on the <paramref name="hash"/>
        /// </returns>
        public static ComparisonResult CreateForIdenticalFiles(string hash)
        {
            if (string.IsNullOrEmpty(hash))
            {
                throw new ArgumentException("The hash may not be null or empty", nameof(hash));
            }

            return new ComparisonResult { IdenticalFilesHash = hash };
        }
    }
}
