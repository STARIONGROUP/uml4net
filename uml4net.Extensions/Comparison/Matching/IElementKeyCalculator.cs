// -------------------------------------------------------------------------------------------------
// <copyright file="IElementKeyCalculator.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Matching
{
    /// <summary>
    /// The purpose of the <see cref="IElementKeyCalculator"/> is to calculate the keys on which elements that have no name
    /// are matched
    /// </summary>
    public interface IElementKeyCalculator
    {
        /// <summary>
        /// Queries the key that identifies an element in its owner by its role: the general classifier of a generalization,
        /// the text of a comment or constraint, the elements that a relationship refers to
        /// </summary>
        /// <param name="node">
        /// The <see cref="ModelNode"/> of the element
        /// </param>
        /// <param name="model">
        /// The <see cref="IModelIndex"/> of the model that the element is part of
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> used to identify the elements that it refers to
        /// </param>
        /// <returns>
        /// The key, null when the metaclass has none
        /// </returns>
        string QueryRoleKey(ModelNode node, IModelIndex model, IMatchingContext matchingContext);

        /// <summary>
        /// Queries the key that identifies an element by its whole content, the elements that it contains included
        /// </summary>
        /// <param name="node">
        /// The <see cref="ModelNode"/> of the element
        /// </param>
        /// <param name="model">
        /// The <see cref="IModelIndex"/> of the model that the element is part of
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> used to identify the elements that it refers to
        /// </param>
        /// <returns>
        /// The key
        /// </returns>
        string QueryContentKey(ModelNode node, IModelIndex model, IMatchingContext matchingContext);
    }
}
