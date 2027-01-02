// -------------------------------------------------------------------------------------------------
// <copyright file="IElementMatcher.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Matching
{
    /// <summary>
    /// The purpose of the <see cref="IElementMatcher"/> is to pair each element of the old model with its counterpart in
    /// the new model
    /// </summary>
    public interface IElementMatcher
    {
        /// <summary>
        /// Matches the elements of two models
        /// </summary>
        /// <param name="oldModel">
        /// The old model
        /// </param>
        /// <param name="newModel">
        /// The new model
        /// </param>
        /// <returns>
        /// The <see cref="IMatchingContext"/> that holds the matches
        /// </returns>
        IMatchingContext Match(IModelIndex oldModel, IModelIndex newModel);
    }
}
