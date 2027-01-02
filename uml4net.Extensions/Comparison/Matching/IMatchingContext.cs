// -------------------------------------------------------------------------------------------------
// <copyright file="IMatchingContext.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Matching
{
    using System.Collections.Generic;

    using uml4net.CommonStructure;

    /// <summary>
    /// The purpose of the <see cref="IMatchingContext"/> is to record which element of the old model corresponds to which
    /// element of the new model
    /// </summary>
    public interface IMatchingContext
    {
        /// <summary>
        /// Gets the old model
        /// </summary>
        IModelIndex OldModel { get; }

        /// <summary>
        /// Gets the new model
        /// </summary>
        IModelIndex NewModel { get; }

        /// <summary>
        /// Gets the matches, in the order in which they were made
        /// </summary>
        IReadOnlyList<ElementMatch> Matches { get; }

        /// <summary>
        /// Tries to match two elements. An element is matched once, and both elements need to have the same metaclass; a
        /// root <c>Package</c> and a root <c>Model</c> can be matched as well
        /// </summary>
        /// <param name="oldNode">
        /// The <see cref="ModelNode"/> in the old model
        /// </param>
        /// <param name="newNode">
        /// The <see cref="ModelNode"/> in the new model
        /// </param>
        /// <param name="strategy">
        /// The <see cref="IMatchingStrategy"/> that makes the match
        /// </param>
        /// <returns>
        /// true when the elements are matched
        /// </returns>
        bool TryMatch(ModelNode oldNode, ModelNode newNode, IMatchingStrategy strategy);

        /// <summary>
        /// Tries to get the <see cref="ElementMatch"/> of an element of the old model
        /// </summary>
        /// <param name="oldNode">
        /// The <see cref="ModelNode"/>, may be null
        /// </param>
        /// <param name="match">
        /// The <see cref="ElementMatch"/> when the element is matched
        /// </param>
        /// <returns>
        /// true when the element is matched
        /// </returns>
        bool TryGetMatchOfOld(ModelNode oldNode, out ElementMatch match);

        /// <summary>
        /// Tries to get the <see cref="ElementMatch"/> of an element of the new model
        /// </summary>
        /// <param name="newNode">
        /// The <see cref="ModelNode"/>, may be null
        /// </param>
        /// <param name="match">
        /// The <see cref="ElementMatch"/> when the element is matched
        /// </param>
        /// <returns>
        /// true when the element is matched
        /// </returns>
        bool TryGetMatchOfNew(ModelNode newNode, out ElementMatch match);

        /// <summary>
        /// Queries whether an element that the old model refers to and one that the new model refers to are the same:
        /// two elements of the models are when they are matched, elements of other documents when they have the same
        /// metaclass and qualified name
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="IElement"/> that the old model refers to
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IElement"/> that the new model refers to
        /// </param>
        /// <returns>
        /// true when the elements are the same
        /// </returns>
        bool AreEquivalent(IElement oldElement, IElement newElement);

        /// <summary>
        /// Queries a text that identifies an element in both models: the same text is returned for both elements of a match
        /// </summary>
        /// <param name="model">
        /// The <see cref="IModelIndex"/> of the model that refers to the element
        /// </param>
        /// <param name="element">
        /// The <see cref="IElement"/>, may be null
        /// </param>
        /// <returns>
        /// The text, empty for null
        /// </returns>
        string QueryIdentity(IModelIndex model, IElement element);
    }
}
