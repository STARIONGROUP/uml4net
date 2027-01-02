// -------------------------------------------------------------------------------------------------
// <copyright file="OwnedElementMatchingStrategy.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Matching
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using uml4net.Packages;

    /// <summary>
    /// The abstract super class of the <see cref="IMatchingStrategy"/> implementations that match the elements that are
    /// contained by two elements that are matched already
    /// </summary>
    public abstract class OwnedElementMatchingStrategy : IMatchingStrategy
    {
        /// <summary>
        /// Gets the name of the strategy, which is recorded with every match that it makes
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// Gets a value indicating whether the matches of the strategy are guesses
        /// </summary>
        public virtual bool IsLikely => false;

        /// <summary>
        /// Matches the contained elements of all elements that are matched, including those that this method matches unless
        /// these matches are guesses
        /// </summary>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> in which the matches are recorded
        /// </param>
        public void Match(IMatchingContext matchingContext)
        {
            if (matchingContext == null)
            {
                throw new ArgumentNullException(nameof(matchingContext));
            }

            // the root elements that are not a package have no owner, their document takes its place
            this.Match(null, matchingContext.OldModel.Roots.Where(x => x.Element is not IPackage), matchingContext.NewModel.Roots.Where(x => x.Element is not IPackage), matchingContext);

            // what a guessed owner contains is left to the strategies that are certain, which get the first chance again
            var numberOfMatches = matchingContext.Matches.Count;

            for (var index = 0; index < (this.IsLikely ? numberOfMatches : matchingContext.Matches.Count); index++)
            {
                var ownerMatch = matchingContext.Matches[index];

                this.Match(ownerMatch, ownerMatch.OldNode.Children, ownerMatch.NewNode.Children, matchingContext);
            }
        }

        /// <summary>
        /// Matches the contained elements of two elements that are matched
        /// </summary>
        /// <param name="ownerMatch">
        /// The <see cref="ElementMatch"/> of the owners, null for root elements
        /// </param>
        /// <param name="oldNodes">
        /// The contained elements in the old model that are not matched yet
        /// </param>
        /// <param name="newNodes">
        /// The contained elements in the new model that are not matched yet
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> in which the matches are recorded
        /// </param>
        protected abstract void MatchNodes(ElementMatch ownerMatch, IReadOnlyList<ModelNode> oldNodes, IReadOnlyList<ModelNode> newNodes, IMatchingContext matchingContext);

        /// <summary>
        /// Matches the elements that have the same key. Elements that share their key with others are matched in their order
        /// </summary>
        /// <param name="oldNodes">
        /// The elements in the old model
        /// </param>
        /// <param name="newNodes">
        /// The elements in the new model
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> in which the matches are recorded
        /// </param>
        /// <param name="queryOldKey">
        /// Queries the key of an element in the old model, null when it has none
        /// </param>
        /// <param name="queryNewKey">
        /// Queries the key of an element in the new model, null when it has none
        /// </param>
        /// <param name="isUniqueKeyRequired">
        /// A value indicating whether elements that share their key with others are left alone
        /// </param>
        protected void MatchOnKey(IEnumerable<ModelNode> oldNodes, IEnumerable<ModelNode> newNodes, IMatchingContext matchingContext,
            Func<ModelNode, string> queryOldKey, Func<ModelNode, string> queryNewKey, bool isUniqueKeyRequired = false)
        {
            var oldNodesByKey = GroupByKey(oldNodes.Where(x => !matchingContext.TryGetMatchOfOld(x, out _)), queryOldKey).ToList();

            if (oldNodesByKey.Count == 0)
            {
                return;
            }

            var newNodesByKey = GroupByKey(newNodes.Where(x => !matchingContext.TryGetMatchOfNew(x, out _)), queryNewKey).ToDictionary(x => x.Key, x => x.ToList());

            foreach (var oldNodesWithKey in oldNodesByKey)
            {
                if (!newNodesByKey.TryGetValue(oldNodesWithKey.Key, out var newNodesWithKey)
                    || (isUniqueKeyRequired && (oldNodesWithKey.Count() != 1 || newNodesWithKey.Count != 1)))
                {
                    continue;
                }

                foreach (var (oldNode, newNode) in oldNodesWithKey.Zip(newNodesWithKey, (x, y) => (x, y)))
                {
                    matchingContext.TryMatch(oldNode, newNode, this);
                }
            }
        }

        /// <summary>
        /// Matches the elements that are not matched yet
        /// </summary>
        /// <param name="ownerMatch">
        /// The <see cref="ElementMatch"/> of the owners, null for root elements
        /// </param>
        /// <param name="oldNodes">
        /// The elements in the old model
        /// </param>
        /// <param name="newNodes">
        /// The elements in the new model
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> in which the matches are recorded
        /// </param>
        private void Match(ElementMatch ownerMatch, IEnumerable<ModelNode> oldNodes, IEnumerable<ModelNode> newNodes, IMatchingContext matchingContext)
        {
            var unmatchedOldNodes = oldNodes.Where(x => !matchingContext.TryGetMatchOfOld(x, out _)).ToList();
            var unmatchedNewNodes = newNodes.Where(x => !matchingContext.TryGetMatchOfNew(x, out _)).ToList();

            if (unmatchedOldNodes.Count > 0 && unmatchedNewNodes.Count > 0)
            {
                this.MatchNodes(ownerMatch, unmatchedOldNodes, unmatchedNewNodes, matchingContext);
            }
        }

        /// <summary>
        /// Groups nodes by metaclass and key
        /// </summary>
        /// <param name="nodes">
        /// The nodes
        /// </param>
        /// <param name="queryKey">
        /// Queries the key of a node, null when it has none
        /// </param>
        /// <returns>
        /// The groups, without the nodes that have no key
        /// </returns>
        private static IEnumerable<IGrouping<(string Metaclass, string Key), ModelNode>> GroupByKey(IEnumerable<ModelNode> nodes, Func<ModelNode, string> queryKey)
        {
            return nodes
                .Select(x => (Node: x, Key: queryKey(x)))
                .Where(x => x.Key != null)
                .GroupBy(x => (x.Node.Metaclass, x.Key), x => x.Node);
        }
    }
}
