// -------------------------------------------------------------------------------------------------
// <copyright file="IMatchingStrategy.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Matching
{
    /// <summary>
    /// The interface definition of a strategy that determines which element of the old model corresponds to which element
    /// of the new model
    /// </summary>
    public interface IMatchingStrategy
    {
        /// <summary>
        /// Gets the name of the strategy, which is recorded with every match that it makes
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets a value indicating whether the matches of the strategy are guesses
        /// </summary>
        bool IsLikely { get; }

        /// <summary>
        /// Matches elements that are not matched yet. The strategy is called again when a later strategy has made matches,
        /// since those may allow it to match more
        /// </summary>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> in which the matches are recorded
        /// </param>
        void Match(IMatchingContext matchingContext);
    }
}
