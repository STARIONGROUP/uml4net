// -------------------------------------------------------------------------------------------------
// <copyright file="IStereoTypeApplicationComparer.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Comparers
{
    using System.Collections.Generic;

    using uml4net.Extensions.Comparison.Matching;

    /// <summary>
    /// The purpose of the <see cref="IStereoTypeApplicationComparer"/> is to compare the stereotypes that are applied to
    /// two matched elements, and their tagged values
    /// </summary>
    public interface IStereoTypeApplicationComparer
    {
        /// <summary>
        /// Compares the stereotype applications of two matched elements
        /// </summary>
        /// <param name="match">
        /// The <see cref="ElementMatch"/> of the elements that are extended
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> used to compare the elements that the tagged values refer to
        /// </param>
        /// <param name="stereotypesComparedAsText">
        /// The names of the stereotypes whose tagged values are compared as text are added to this set
        /// </param>
        /// <returns>
        /// The changes, which are reported on the elements that are extended
        /// </returns>
        IReadOnlyList<ModelChange> Compare(ElementMatch match, IMatchingContext matchingContext, ISet<string> stereotypesComparedAsText);
    }
}
