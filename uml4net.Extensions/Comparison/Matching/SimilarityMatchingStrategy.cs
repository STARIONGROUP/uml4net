// -------------------------------------------------------------------------------------------------
// <copyright file="SimilarityMatchingStrategy.cs" company="Starion Group S.A.">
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
    using uml4net.Extensions.Comparison.Comparers;
    using uml4net.Extensions.Comparison.Settings;
    using uml4net.Values;

    /// <summary>
    /// The <see cref="IMatchingStrategy"/> that matches the elements that are left in an owner that is matched already on
    /// their similarity: the type, the multiplicity, the other properties and the features that they have in common. Since
    /// this is a guess, it is only used when <see cref="IUmlComparerSettings.MatchOnSimilarity"/> is true
    /// </summary>
    public class SimilarityMatchingStrategy : OwnedElementMatchingStrategy
    {
        /// <summary>
        /// The characters that separate the words of a text
        /// </summary>
        private static readonly char[] WordSeparators = [' ', '\t', '\r', '\n', '.', ',', ';', ':', '(', ')', '<', '>'];

        /// <summary>
        /// The (injected) <see cref="IElementComparerFacade"/> used to compare the properties of the elements
        /// </summary>
        private readonly IElementComparerFacade elementComparerFacade;

        /// <summary>
        /// The (injected) <see cref="IUmlComparerSettings"/>
        /// </summary>
        private readonly IUmlComparerSettings settings;

        /// <summary>
        /// Initializes a new instance of the <see cref="SimilarityMatchingStrategy"/> class.
        /// </summary>
        /// <param name="elementComparerFacade">
        /// The (injected) <see cref="IElementComparerFacade"/> used to compare the properties of the elements
        /// </param>
        /// <param name="settings">
        /// The (injected) <see cref="IUmlComparerSettings"/>
        /// </param>
        public SimilarityMatchingStrategy(IElementComparerFacade elementComparerFacade, IUmlComparerSettings settings)
        {
            this.elementComparerFacade = elementComparerFacade ?? throw new ArgumentNullException(nameof(elementComparerFacade));
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <summary>
        /// Gets the name of the strategy, which is recorded with every match that it makes
        /// </summary>
        public override string Name => "similarity";

        /// <summary>
        /// Gets a value indicating whether the matches of the strategy are guesses
        /// </summary>
        public override bool IsLikely => true;

        /// <summary>
        /// Matches the contained elements of two elements that are matched, the most similar ones first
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
            if (!this.settings.MatchOnSimilarity)
            {
                return;
            }

            var candidates = oldNodes
                .SelectMany(oldNode => newNodes
                    .Where(newNode => newNode.Metaclass == oldNode.Metaclass)
                    .Select(newNode => (OldNode: oldNode, NewNode: newNode, Similarity: this.QuerySimilarity(oldNode, newNode, matchingContext))))
                .Where(x => x.Similarity >= this.settings.SimilarityThreshold)
                .OrderByDescending(x => x.Similarity)
                .ToList();

            foreach (var candidate in candidates)
            {
                matchingContext.TryMatch(candidate.OldNode, candidate.NewNode, this);
            }
        }

        /// <summary>
        /// Queries the similarity of two elements
        /// </summary>
        /// <param name="oldNode">
        /// The <see cref="ModelNode"/> in the old model
        /// </param>
        /// <param name="newNode">
        /// The <see cref="ModelNode"/> in the new model
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> used to compare the elements that they refer to
        /// </param>
        /// <returns>
        /// The similarity: 1 when all that they have is the same, 0 when nothing is or when there is nothing to compare
        /// </returns>
        private double QuerySimilarity(ModelNode oldNode, ModelNode newNode, IMatchingContext matchingContext)
        {
            var similarityContext = new SimilarityContext(matchingContext);

            this.elementComparerFacade.Compare(oldNode.Metaclass, oldNode.Element, newNode.Element, similarityContext);

            // the features count as much as the other properties together, they say most about what an element is
            var oldFeatures = QueryFeatures(oldNode);
            var newFeatures = QueryFeatures(newNode);

            if (oldFeatures.Count + newFeatures.Count > 0)
            {
                similarityContext.Add(QueryOverlap(oldFeatures, newFeatures), Math.Max(1, similarityContext.Weight));
            }

            return similarityContext.Similarity;
        }

        /// <summary>
        /// Queries what identifies the elements that an element contains, documentation excluded
        /// </summary>
        /// <param name="node">
        /// The <see cref="ModelNode"/> of the element
        /// </param>
        /// <returns>
        /// The metaclass and name of each contained element, or the words of its text when it is an expression
        /// </returns>
        private static List<string> QueryFeatures(ModelNode node)
        {
            return node.Children.Where(x => !x.IsDocumentation).SelectMany(QueryChildFeatures).ToList();

            static IEnumerable<string> QueryChildFeatures(ModelNode child)
            {
                var words = QueryText(child.Element).SelectMany(SimilarityContext.SplitWords).ToList();

                return words.Count > 0 ? words.Select(x => $"{child.Role} {child.Metaclass} {x}") : [$"{child.Role} {child.Metaclass} {child.Name}"];
            }
        }

        /// <summary>
        /// Queries the text of an expression, such as the specification of a constraint. These mostly have no name, while
        /// their text says what the element that contains them is
        /// </summary>
        /// <param name="element">
        /// The <see cref="IElement"/>
        /// </param>
        /// <returns>
        /// The text, empty when the element is not an expression
        /// </returns>
        private static IEnumerable<string> QueryText(IElement element)
        {
            return element switch
            {
                IOpaqueExpression opaqueExpression => opaqueExpression.Body.Where(x => x != null),
                ILiteralString { Value: { } value } => [value],
                _ => []
            };
        }

        /// <summary>
        /// Queries the share of two lists that they have in common
        /// </summary>
        /// <param name="oldValues">
        /// The values in the old model
        /// </param>
        /// <param name="newValues">
        /// The values in the new model
        /// </param>
        /// <returns>
        /// The overlap, between 0 and 1
        /// </returns>
        private static double QueryOverlap(List<string> oldValues, List<string> newValues)
        {
            var remainingValues = newValues.ToList();
            var numberOfCommonValues = oldValues.Count(remainingValues.Remove);

            return 2.0 * numberOfCommonValues / (oldValues.Count + newValues.Count);
        }

        /// <summary>
        /// The <see cref="ComparisonContext"/> that calculates the similarity of two elements. Values that are missing in both
        /// or that are the default of their type say nothing and are not counted
        /// </summary>
        private sealed class SimilarityContext : ComparisonContext
        {
            /// <summary>
            /// The <see cref="IMatchingContext"/> used to compare the elements that are referred to
            /// </summary>
            private readonly IMatchingContext matchingContext;

            /// <summary>
            /// The sum of the similarities of the values
            /// </summary>
            private double total;

            /// <summary>
            /// Initializes a new instance of the <see cref="SimilarityContext"/> class.
            /// </summary>
            /// <param name="matchingContext">
            /// The <see cref="IMatchingContext"/> used to compare the elements that are referred to
            /// </param>
            public SimilarityContext(IMatchingContext matchingContext)
            {
                this.matchingContext = matchingContext;
            }

            /// <summary>
            /// Gets the number of values that were compared
            /// </summary>
            public double Weight { get; private set; }

            /// <summary>
            /// Gets the similarity, between 0 and 1
            /// </summary>
            public double Similarity => this.Weight > 0 ? this.total / this.Weight : 0;

            /// <summary>
            /// Adds the similarity of a value
            /// </summary>
            /// <param name="similarity">
            /// The similarity, between 0 and 1
            /// </param>
            /// <param name="weight">
            /// The weight of the value
            /// </param>
            public void Add(double similarity, double weight)
            {
                this.total += similarity * weight;
                this.Weight += weight;
            }

            /// <summary>
            /// Compares the value of a single-valued property that is typed by a data type
            /// </summary>
            /// <typeparam name="TValue">The type of the value</typeparam>
            /// <param name="propertyName">The name of the property</param>
            /// <param name="oldValue">The value in the old model</param>
            /// <param name="newValue">The value in the new model</param>
            public override void CompareValue<TValue>(string propertyName, TValue oldValue, TValue newValue)
            {
                // the name differs, otherwise the elements would have been matched already; most elements are public
                if (propertyName is "name" or "visibility" || (IsDefault(propertyName, oldValue) && IsDefault(propertyName, newValue)))
                {
                    return;
                }

                if (oldValue is string oldText && newValue is string newText)
                {
                    this.Add(QueryOverlap(SplitWords(oldText), SplitWords(newText)), 1);
                    return;
                }

                this.Add(EqualityComparer<TValue>.Default.Equals(oldValue, newValue) ? 1 : 0, 1);
            }

            /// <summary>
            /// Compares the values of a multivalued property that is typed by a data type
            /// </summary>
            /// <typeparam name="TValue">The type of the values</typeparam>
            /// <param name="propertyName">The name of the property</param>
            /// <param name="oldValues">The values in the old model</param>
            /// <param name="newValues">The values in the new model</param>
            /// <param name="isOrdered">A value indicating whether the order of the values is part of the content</param>
            public override void CompareValues<TValue>(string propertyName, IEnumerable<TValue> oldValues, IEnumerable<TValue> newValues, bool isOrdered)
            {
                this.CompareValue(propertyName, string.Join(" ", oldValues), string.Join(" ", newValues));
            }

            /// <summary>
            /// Compares a single-valued reference to an element
            /// </summary>
            /// <param name="propertyName">The name of the property</param>
            /// <param name="oldValue">The referenced element in the old model, null when there is none</param>
            /// <param name="newValue">The referenced element in the new model, null when there is none</param>
            /// <param name="subsettedPropertyNames">The names of the other compared properties that the property subsets</param>
            public override void CompareReference(string propertyName, IElement oldValue, IElement newValue, params string[] subsettedPropertyNames)
            {
                if (oldValue != null || newValue != null)
                {
                    this.Add(this.matchingContext.AreEquivalent(oldValue, newValue) ? 1 : 0, 1);
                }
            }

            /// <summary>
            /// Compares a multivalued reference to elements
            /// </summary>
            /// <param name="propertyName">The name of the property</param>
            /// <param name="oldValues">The referenced elements in the old model</param>
            /// <param name="newValues">The referenced elements in the new model</param>
            /// <param name="isOrdered">A value indicating whether the order of the references is part of the content</param>
            /// <param name="subsettedPropertyNames">The names of the other compared properties that the property subsets</param>
            public override void CompareReferences(string propertyName, IEnumerable<IElement> oldValues, IEnumerable<IElement> newValues, bool isOrdered, params string[] subsettedPropertyNames)
            {
                var oldIdentities = oldValues.Select(x => this.matchingContext.QueryIdentity(this.matchingContext.OldModel, x)).ToList();
                var newIdentities = newValues.Select(x => this.matchingContext.QueryIdentity(this.matchingContext.NewModel, x)).ToList();

                if (oldIdentities.Count + newIdentities.Count > 0)
                {
                    this.Add(QueryOverlap(oldIdentities, newIdentities), 1);
                }
            }

            /// <summary>
            /// Queries whether a value is missing or the default of its type
            /// </summary>
            /// <typeparam name="TValue">The type of the value</typeparam>
            /// <param name="propertyName">The name of the property</param>
            /// <param name="value">The value</param>
            /// <returns>true when the value says nothing about the element</returns>
            private static bool IsDefault<TValue>(string propertyName, TValue value)
            {
                return EqualityComparer<TValue>.Default.Equals(value, default)
                       || value is ""
                       || (propertyName is "isUnique" && value is true)
                       || (propertyName is "lower" or "upper" && (value is 1 || value is "1"));
            }

            /// <summary>
            /// Splits a text into words
            /// </summary>
            /// <param name="text">The text</param>
            /// <returns>The words</returns>
            public static List<string> SplitWords(string text)
            {
                return text.Split(WordSeparators, StringSplitOptions.RemoveEmptyEntries).ToList();
            }
        }
    }
}
