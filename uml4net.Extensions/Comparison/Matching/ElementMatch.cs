// -------------------------------------------------------------------------------------------------
// <copyright file="ElementMatch.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Matching
{
    using uml4net.CommonStructure;

    /// <summary>
    /// A pair of elements that correspond to each other
    /// </summary>
    public class ElementMatch
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ElementMatch"/> class.
        /// </summary>
        /// <param name="oldNode">
        /// The <see cref="ModelNode"/> in the old model
        /// </param>
        /// <param name="newNode">
        /// The <see cref="ModelNode"/> in the new model
        /// </param>
        /// <param name="strategyName">
        /// The name of the <see cref="IMatchingStrategy"/> that matched the elements
        /// </param>
        /// <param name="isLikely">
        /// A value indicating whether the match is a guess
        /// </param>
        internal ElementMatch(ModelNode oldNode, ModelNode newNode, string strategyName, bool isLikely)
        {
            this.OldNode = oldNode;
            this.NewNode = newNode;
            this.StrategyName = strategyName;
            this.IsLikely = isLikely;
        }

        /// <summary>
        /// Gets the <see cref="ModelNode"/> in the old model
        /// </summary>
        public ModelNode OldNode { get; }

        /// <summary>
        /// Gets the <see cref="ModelNode"/> in the new model
        /// </summary>
        public ModelNode NewNode { get; }

        /// <summary>
        /// Gets the element in the old model
        /// </summary>
        public IElement OldElement => this.OldNode.Element;

        /// <summary>
        /// Gets the element in the new model
        /// </summary>
        public IElement NewElement => this.NewNode.Element;

        /// <summary>
        /// Gets the name of the <see cref="IMatchingStrategy"/> that matched the elements
        /// </summary>
        public string StrategyName { get; }

        /// <summary>
        /// Gets a value indicating whether the match is a guess, as opposed to one that follows from the content
        /// </summary>
        public bool IsLikely { get; }
    }
}
