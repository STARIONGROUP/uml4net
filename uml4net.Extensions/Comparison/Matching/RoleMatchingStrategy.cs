// -------------------------------------------------------------------------------------------------
// <copyright file="RoleMatchingStrategy.cs" company="Starion Group S.A.">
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

    using uml4net.CommonStructure;
    using uml4net.StructuredClassifiers;

    /// <summary>
    /// The <see cref="IMatchingStrategy"/> that matches elements without a name on their role in an owner that is matched
    /// already: a generalization on its general classifier, a literal on the property that holds it, a comment or constraint
    /// on its text. An association is matched on its member ends, also when it has another name
    /// </summary>
    public class RoleMatchingStrategy : OwnedElementMatchingStrategy
    {
        /// <summary>
        /// The (injected) <see cref="IElementKeyCalculator"/> used to determine the role of an element
        /// </summary>
        private readonly IElementKeyCalculator elementKeyCalculator;

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleMatchingStrategy"/> class.
        /// </summary>
        /// <param name="elementKeyCalculator">
        /// The (injected) <see cref="IElementKeyCalculator"/> used to determine the role of an element
        /// </param>
        public RoleMatchingStrategy(IElementKeyCalculator elementKeyCalculator)
        {
            this.elementKeyCalculator = elementKeyCalculator ?? throw new ArgumentNullException(nameof(elementKeyCalculator));
        }

        /// <summary>
        /// Gets the name of the strategy, which is recorded with every match that it makes
        /// </summary>
        public override string Name => "role";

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
        protected override void MatchNodes(ElementMatch ownerMatch, IReadOnlyList<ModelNode> oldNodes, IReadOnlyList<ModelNode> newNodes, IMatchingContext matchingContext)
        {
            var oldNamelessNodes = oldNodes.Where(x => !x.IsNamed).ToList();
            var newNamelessNodes = newNodes.Where(x => !x.IsNamed).ToList();

            string QueryOldRoleKey(ModelNode node) => this.elementKeyCalculator.QueryRoleKey(node, matchingContext.OldModel, matchingContext);
            string QueryNewRoleKey(ModelNode node) => this.elementKeyCalculator.QueryRoleKey(node, matchingContext.NewModel, matchingContext);

            this.MatchOnKey(oldNamelessNodes, newNamelessNodes, matchingContext, QueryOldRoleKey, QueryNewRoleKey, true);

            // the name of an association often follows from its ends, and is missing in some exports: its ends identify it
            this.MatchOnKey(oldNodes.Where(x => x.Element is IAssociation), newNodes.Where(x => x.Element is IAssociation), matchingContext, QueryOldRoleKey, QueryNewRoleKey, true);

            this.MatchOnKey(oldNamelessNodes, newNamelessNodes, matchingContext,
                x => this.elementKeyCalculator.QueryContentKey(x, matchingContext.OldModel, matchingContext),
                x => this.elementKeyCalculator.QueryContentKey(x, matchingContext.NewModel, matchingContext));

            this.MatchOnKey(oldNamelessNodes, newNamelessNodes, matchingContext, QueryOldRoleKey, QueryNewRoleKey);

            // the value of a single-valued property, such as a default value, is identified by that property
            this.MatchOnKey(oldNodes, newNodes, matchingContext, QuerySingleValuedRole, QuerySingleValuedRole);

            this.MatchUnresolvedReferences(oldNamelessNodes, newNamelessNodes, matchingContext);

            // without a key an element is identified by its position in an ordered property, or by being the only one
            this.MatchOnKey(oldNamelessNodes, newNamelessNodes, matchingContext,
                x => x.ContainingProperties.Any(y => y.IsOrdered) && QueryOldRoleKey(x) == null ? x.Role : null,
                x => x.ContainingProperties.Any(y => y.IsOrdered) && QueryNewRoleKey(x) == null ? x.Role : null);

            this.MatchOnKey(oldNamelessNodes, newNamelessNodes, matchingContext,
                x => QueryOldRoleKey(x) == null ? x.Role : null,
                x => QueryNewRoleKey(x) == null ? x.Role : null,
                true);
        }

        /// <summary>
        /// Queries the name of the single-valued property that holds an element
        /// </summary>
        /// <param name="node">
        /// The <see cref="ModelNode"/> of the element
        /// </param>
        /// <returns>
        /// The name of the property, null when the element is held by multivalued properties only
        /// </returns>
        private static string QuerySingleValuedRole(ModelNode node)
        {
            return node.ContainingProperties.FirstOrDefault(x => x.IsSingleValued)?.Name;
        }

        /// <summary>
        /// Matches relationships of which at least one has a reference that could not be resolved, such as a generalization
        /// whose general classifier is in a document that was not available. Whether they refer to the same element is not
        /// known, so they are not reported as removed and added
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
        private void MatchUnresolvedReferences(List<ModelNode> oldNodes, List<ModelNode> newNodes, IMatchingContext matchingContext)
        {
            static bool HasUnresolvedReference(ModelNode node) => node.Element is not (IComment or IConstraint) && node.Element.QueryUnresolvedReferences().Count > 0;

            foreach (var oldNode in oldNodes.Where(x => !matchingContext.TryGetMatchOfOld(x, out _)))
            {
                var newNode = newNodes.FirstOrDefault(x => x.Metaclass == oldNode.Metaclass
                                                           && x.Role == oldNode.Role
                                                           && !matchingContext.TryGetMatchOfNew(x, out _)
                                                           && (HasUnresolvedReference(oldNode) || HasUnresolvedReference(x)));

                if (newNode != null)
                {
                    matchingContext.TryMatch(oldNode, newNode, this);
                }
            }
        }
    }
}
