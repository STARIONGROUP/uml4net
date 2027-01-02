// -------------------------------------------------------------------------------------------------
// <copyright file="QualifiedNameMatchingStrategy.cs" company="Starion Group S.A.">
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

    using uml4net.Classification;

    /// <summary>
    /// The <see cref="IMatchingStrategy"/> that matches elements on their qualified name: on their name in an owner that is
    /// matched already, so that the elements of a renamed package or class are found as well
    /// </summary>
    public class QualifiedNameMatchingStrategy : OwnedElementMatchingStrategy
    {
        /// <summary>
        /// The (injected) <see cref="IElementKeyCalculator"/> used to tell elements with the same name apart
        /// </summary>
        private readonly IElementKeyCalculator elementKeyCalculator;

        /// <summary>
        /// Initializes a new instance of the <see cref="QualifiedNameMatchingStrategy"/> class.
        /// </summary>
        /// <param name="elementKeyCalculator">
        /// The (injected) <see cref="IElementKeyCalculator"/> used to tell elements with the same name apart
        /// </param>
        public QualifiedNameMatchingStrategy(IElementKeyCalculator elementKeyCalculator)
        {
            this.elementKeyCalculator = elementKeyCalculator ?? throw new ArgumentNullException(nameof(elementKeyCalculator));
        }

        /// <summary>
        /// Gets the name of the strategy, which is recorded with every match that it makes
        /// </summary>
        public override string Name => "qualified name";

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
            HashSet<string> overloadedOperationNames = ownerMatch == null
                ? []
                : new HashSet<string>(QueryOverloadedOperationNames(ownerMatch.OldNode).Concat(QueryOverloadedOperationNames(ownerMatch.NewNode)));

            bool IsOverloaded(ModelNode node) => node.Element is IOperation && overloadedOperationNames.Contains(node.Name);

            // overloads are told apart by the types of their parameters, an operation that is not overloaded is the same one
            // when the type of a parameter changes
            this.MatchOnKey(oldNodes.Where(IsOverloaded), newNodes.Where(IsOverloaded), matchingContext,
                x => QuerySignature(x, matchingContext.OldModel, matchingContext),
                x => QuerySignature(x, matchingContext.NewModel, matchingContext));

            var oldNamedNodes = oldNodes.Where(x => x.IsNamed && !IsOverloaded(x)).ToList();
            var newNamedNodes = newNodes.Where(x => x.IsNamed && !IsOverloaded(x)).ToList();

            this.MatchOnKey(oldNamedNodes, newNamedNodes, matchingContext, x => x.Name, x => x.Name, true);

            // elements that share their name, such as the associations of some tools, are told apart by their role and
            // content first; what is left is matched in its order
            this.MatchOnKey(oldNamedNodes, newNamedNodes, matchingContext,
                x => $"{x.Name} {this.elementKeyCalculator.QueryRoleKey(x, matchingContext.OldModel, matchingContext)}",
                x => $"{x.Name} {this.elementKeyCalculator.QueryRoleKey(x, matchingContext.NewModel, matchingContext)}",
                true);

            this.MatchOnKey(oldNamedNodes, newNamedNodes, matchingContext,
                x => this.elementKeyCalculator.QueryContentKey(x, matchingContext.OldModel, matchingContext),
                x => this.elementKeyCalculator.QueryContentKey(x, matchingContext.NewModel, matchingContext));

            this.MatchOnKey(oldNamedNodes, newNamedNodes, matchingContext, x => x.Name, x => x.Name);
        }

        /// <summary>
        /// Queries the names that several operations of an element share
        /// </summary>
        /// <param name="node">
        /// The <see cref="ModelNode"/> of the element
        /// </param>
        /// <returns>
        /// The names
        /// </returns>
        private static IEnumerable<string> QueryOverloadedOperationNames(ModelNode node)
        {
            return node.Children.Where(x => x.Element is IOperation && x.IsNamed).GroupBy(x => x.Name).Where(x => x.Count() > 1).Select(x => x.Key);
        }

        /// <summary>
        /// Queries the name of an operation and the types of its parameters
        /// </summary>
        /// <param name="node">
        /// The <see cref="ModelNode"/> of the operation
        /// </param>
        /// <param name="model">
        /// The <see cref="IModelIndex"/> of the model that the operation is part of
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> used to identify the types
        /// </param>
        /// <returns>
        /// The signature
        /// </returns>
        private static string QuerySignature(ModelNode node, IModelIndex model, IMatchingContext matchingContext)
        {
            var types = ((IOperation)node.Element).OwnedParameter
                .Where(x => x.Direction != ParameterDirectionKind.Return)
                .Select(x => matchingContext.QueryIdentity(model, x.Type) + string.Concat(x.QueryUnresolvedReferences("type")));

            return $"{node.Name}({string.Join(",", types)})";
        }
    }
}
