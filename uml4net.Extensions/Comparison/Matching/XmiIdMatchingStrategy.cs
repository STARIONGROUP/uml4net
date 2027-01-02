// -------------------------------------------------------------------------------------------------
// <copyright file="XmiIdMatchingStrategy.cs" company="Starion Group S.A.">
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

    /// <summary>
    /// The <see cref="IMatchingStrategy"/> that matches elements on their <c>xmi:id</c>
    /// </summary>
    /// <remarks>
    /// The <c>xmi:id</c> of an element without a name often holds its position, such as <c>Boolean-_ownedComment.0</c>, and
    /// shifts when another element is inserted. Such a match is not made when the role of one of the elements points to
    /// another element of the same owner: a generalization with the same general classifier, or a comment or constraint
    /// with the same text. Those are left to the <see cref="RoleMatchingStrategy"/>
    /// </remarks>
    public class XmiIdMatchingStrategy : IMatchingStrategy
    {
        /// <summary>
        /// The (injected) <see cref="IElementKeyCalculator"/> used to determine the role of an element without a name
        /// </summary>
        private readonly IElementKeyCalculator elementKeyCalculator;

        /// <summary>
        /// Initializes a new instance of the <see cref="XmiIdMatchingStrategy"/> class.
        /// </summary>
        /// <param name="elementKeyCalculator">
        /// The (injected) <see cref="IElementKeyCalculator"/> used to determine the role of an element without a name
        /// </param>
        public XmiIdMatchingStrategy(IElementKeyCalculator elementKeyCalculator)
        {
            this.elementKeyCalculator = elementKeyCalculator ?? throw new ArgumentNullException(nameof(elementKeyCalculator));
        }

        /// <summary>
        /// Gets the name of the strategy, which is recorded with every match that it makes
        /// </summary>
        public string Name => "xmi:id";

        /// <summary>
        /// Gets a value indicating whether the matches of the strategy are guesses
        /// </summary>
        public bool IsLikely => false;

        /// <summary>
        /// Matches elements that are not matched yet and have the same <c>xmi:id</c>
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

            var oldNodes = GroupByIdentifier(matchingContext.OldModel.Nodes.Where(x => !matchingContext.TryGetMatchOfOld(x, out _)));
            var newNodes = GroupByIdentifier(matchingContext.NewModel.Nodes.Where(x => !matchingContext.TryGetMatchOfNew(x, out _)));

            var candidates = new List<(ModelNode OldNode, ModelNode NewNode)>();

            foreach (var oldNode in matchingContext.OldModel.Nodes)
            {
                if (TryQueryIdentifier(oldNode, out var identifier)
                    && oldNodes.TryGetValue(identifier, out var sameOldNodes)
                    && newNodes.TryGetValue(identifier, out var sameNewNodes)
                    && sameOldNodes.Contains(oldNode)
                    && TryQueryCandidate(oldNode, sameOldNodes, sameNewNodes, matchingContext, out var newNode))
                {
                    candidates.Add((oldNode, newNode));
                }
            }

            // the elements with a name come first, those without one are identified by the elements that they refer to
            foreach (var (oldNode, newNode) in candidates.Where(x => x.OldNode.IsNamed || x.NewNode.IsNamed))
            {
                matchingContext.TryMatch(oldNode, newNode, this);
            }

            var oldRoles = new RoleIndex(x => this.elementKeyCalculator.QueryRoleKey(x, matchingContext.OldModel, matchingContext), x => matchingContext.TryGetMatchOfOld(x, out _));
            var newRoles = new RoleIndex(x => this.elementKeyCalculator.QueryRoleKey(x, matchingContext.NewModel, matchingContext), x => matchingContext.TryGetMatchOfNew(x, out _));

            foreach (var (oldNode, newNode) in candidates.Where(x => !x.OldNode.IsNamed && !x.NewNode.IsNamed))
            {
                if (!IsOwnerMatchedOtherwise(oldNode, newNode, matchingContext) && !this.IsOverruledByRole(oldNode, newNode, oldRoles, newRoles, matchingContext))
                {
                    matchingContext.TryMatch(oldNode, newNode, this);
                }
            }
        }

        /// <summary>
        /// Groups nodes by metaclass and <c>xmi:id</c>; an <c>xmi:id</c> is unique in a document but not in a model that
        /// is spread over several documents
        /// </summary>
        /// <param name="nodes">
        /// The nodes
        /// </param>
        /// <returns>
        /// The nodes by identifier
        /// </returns>
        private static Dictionary<string, List<ModelNode>> GroupByIdentifier(IEnumerable<ModelNode> nodes)
        {
            var nodesByIdentifier = new Dictionary<string, List<ModelNode>>();

            foreach (var node in nodes)
            {
                if (!TryQueryIdentifier(node, out var identifier))
                {
                    continue;
                }

                if (!nodesByIdentifier.TryGetValue(identifier, out var sameNodes))
                {
                    sameNodes = [];
                    nodesByIdentifier.Add(identifier, sameNodes);
                }

                sameNodes.Add(node);
            }

            return nodesByIdentifier;
        }

        /// <summary>
        /// Tries to query the identifier on which a node is matched
        /// </summary>
        /// <param name="node">
        /// The <see cref="ModelNode"/>
        /// </param>
        /// <param name="identifier">
        /// The metaclass and <c>xmi:id</c>
        /// </param>
        /// <returns>
        /// true when the element has an <c>xmi:id</c>
        /// </returns>
        private static bool TryQueryIdentifier(ModelNode node, out string identifier)
        {
            identifier = $"{node.Metaclass}#{node.Element.XmiId}";

            return !string.IsNullOrEmpty(node.Element.XmiId);
        }

        /// <summary>
        /// Tries to query the node with the same identifier; when there are several, that is the only one in the
        /// counterpart of the root package
        /// </summary>
        /// <param name="oldNode">
        /// The <see cref="ModelNode"/> in the old model
        /// </param>
        /// <param name="sameOldNodes">
        /// The nodes in the old model with the same identifier
        /// </param>
        /// <param name="sameNewNodes">
        /// The nodes in the new model with the same identifier
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> that holds the matches of the root packages
        /// </param>
        /// <param name="newNode">
        /// The node with the same identifier
        /// </param>
        /// <returns>
        /// true when there is one
        /// </returns>
        private static bool TryQueryCandidate(ModelNode oldNode, List<ModelNode> sameOldNodes, List<ModelNode> sameNewNodes, IMatchingContext matchingContext, out ModelNode newNode)
        {
            newNode = null;

            if (sameOldNodes.Count == 1 && sameNewNodes.Count == 1)
            {
                newNode = sameNewNodes[0];
                return true;
            }

            var oldRoot = QueryRoot(oldNode);

            if (!matchingContext.TryGetMatchOfOld(oldRoot, out var rootMatch) || sameOldNodes.Count(x => ReferenceEquals(QueryRoot(x), oldRoot)) != 1)
            {
                return false;
            }

            var newNodesInRoot = sameNewNodes.Where(x => ReferenceEquals(QueryRoot(x), rootMatch.NewNode)).ToList();

            if (newNodesInRoot.Count != 1)
            {
                return false;
            }

            newNode = newNodesInRoot[0];
            return true;
        }

        /// <summary>
        /// Queries the node of the root package of a node
        /// </summary>
        /// <param name="node">
        /// The <see cref="ModelNode"/>
        /// </param>
        /// <returns>
        /// The <see cref="ModelNode"/> of the root package
        /// </returns>
        private static ModelNode QueryRoot(ModelNode node)
        {
            while (node.Owner != null)
            {
                node = node.Owner;
            }

            return node;
        }

        /// <summary>
        /// Queries whether the owner of an element has no name and is not matched with the owner of the other element. The
        /// <c>xmi:id</c> of both elements then starts with that of their owner, and shifted together with it
        /// </summary>
        /// <param name="oldNode">
        /// The <see cref="ModelNode"/> in the old model
        /// </param>
        /// <param name="newNode">
        /// The <see cref="ModelNode"/> in the new model
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> that holds the matches
        /// </param>
        /// <returns>
        /// true when the elements shall not be matched
        /// </returns>
        private static bool IsOwnerMatchedOtherwise(ModelNode oldNode, ModelNode newNode, IMatchingContext matchingContext)
        {
            if (oldNode.Owner == null || oldNode.Owner.IsNamed)
            {
                return false;
            }

            return !matchingContext.TryGetMatchOfOld(oldNode.Owner, out var ownerMatch) || !ReferenceEquals(ownerMatch.NewNode, newNode.Owner);
        }

        /// <summary>
        /// Queries whether the role of one of two elements without a name points to another element of the same owner
        /// </summary>
        /// <param name="oldNode">
        /// The <see cref="ModelNode"/> in the old model
        /// </param>
        /// <param name="newNode">
        /// The <see cref="ModelNode"/> in the new model
        /// </param>
        /// <param name="oldRoles">
        /// The <see cref="RoleIndex"/> of the old model
        /// </param>
        /// <param name="newRoles">
        /// The <see cref="RoleIndex"/> of the new model
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> that holds the matches
        /// </param>
        /// <returns>
        /// true when the elements shall not be matched
        /// </returns>
        private bool IsOverruledByRole(ModelNode oldNode, ModelNode newNode, RoleIndex oldRoles, RoleIndex newRoles, IMatchingContext matchingContext)
        {
            var oldKey = this.elementKeyCalculator.QueryRoleKey(oldNode, matchingContext.OldModel, matchingContext);
            var newKey = this.elementKeyCalculator.QueryRoleKey(newNode, matchingContext.NewModel, matchingContext);

            if (oldKey == newKey)
            {
                return false;
            }

            if (oldNode.Owner == null || newNode.Owner == null)
            {
                return false;
            }

            return (matchingContext.TryGetMatchOfOld(oldNode.Owner, out var oldOwnerMatch) && newRoles.ContainsUnmatched(oldOwnerMatch.NewNode, oldNode.Metaclass, oldKey))
                   || (matchingContext.TryGetMatchOfNew(newNode.Owner, out var newOwnerMatch) && oldRoles.ContainsUnmatched(newOwnerMatch.OldNode, newNode.Metaclass, newKey));
        }

        /// <summary>
        /// Finds the elements that an owner contains by their role. The roles are calculated once for each owner, since all ids
        /// of the elements that follow are different when an element is inserted in a model with ids that are based on a position
        /// </summary>
        private sealed class RoleIndex
        {
            /// <summary>
            /// The function that queries the key of the role of an element
            /// </summary>
            private readonly Func<ModelNode, string> queryRoleKey;

            /// <summary>
            /// The function that queries whether an element is matched
            /// </summary>
            private readonly Func<ModelNode, bool> isMatched;

            /// <summary>
            /// The contained elements that were not matched when the owner was first visited, by metaclass and key
            /// </summary>
            private readonly Dictionary<ModelNode, Dictionary<(string Metaclass, string Key), Stack<ModelNode>>> nodesByOwner = [];

            /// <summary>
            /// Initializes a new instance of the <see cref="RoleIndex"/> class.
            /// </summary>
            /// <param name="queryRoleKey">
            /// The function that queries the key of the role of an element
            /// </param>
            /// <param name="isMatched">
            /// The function that queries whether an element is matched
            /// </param>
            public RoleIndex(Func<ModelNode, string> queryRoleKey, Func<ModelNode, bool> isMatched)
            {
                this.queryRoleKey = queryRoleKey;
                this.isMatched = isMatched;
            }

            /// <summary>
            /// Queries whether an owner contains an element with a role that is not matched
            /// </summary>
            /// <param name="owner">
            /// The <see cref="ModelNode"/> of the owner
            /// </param>
            /// <param name="metaclass">
            /// The name of the metaclass of the element
            /// </param>
            /// <param name="key">
            /// The key of the role
            /// </param>
            /// <returns>
            /// true when there is such an element
            /// </returns>
            public bool ContainsUnmatched(ModelNode owner, string metaclass, string key)
            {
                if (!this.nodesByOwner.TryGetValue(owner, out var nodesByRole))
                {
                    nodesByRole = owner.Children.Where(x => !this.isMatched(x))
                        .GroupBy(x => (x.Metaclass, this.queryRoleKey(x)))
                        .ToDictionary(x => x.Key, x => new Stack<ModelNode>(x));

                    this.nodesByOwner.Add(owner, nodesByRole);
                }

                if (!nodesByRole.TryGetValue((metaclass, key), out var nodes))
                {
                    return false;
                }

                // an element stays matched, so it does not have to be looked at again
                while (nodes.Count > 0 && this.isMatched(nodes.Peek()))
                {
                    nodes.Pop();
                }

                return nodes.Count > 0;
            }
        }
    }
}
