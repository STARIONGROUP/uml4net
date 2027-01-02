// -------------------------------------------------------------------------------------------------
// <copyright file="PropertyComparisonContext.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Comparers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using uml4net.CommonStructure;
    using uml4net.Extensions.Comparison.Matching;

    /// <summary>
    /// The <see cref="ComparisonContext"/> that determines the changes in the properties of two matched elements
    /// </summary>
    internal sealed class PropertyComparisonContext : ComparisonContext
    {
        /// <summary>
        /// The name of the property whose change is reported as <see cref="ModelChangeKind.Renamed"/>
        /// </summary>
        private const string NamePropertyName = "name";

        /// <summary>
        /// The <see cref="ElementMatch"/> of the elements that are compared
        /// </summary>
        private readonly ElementMatch match;

        /// <summary>
        /// The <see cref="IMatchingContext"/> used to compare the elements that they refer to
        /// </summary>
        private readonly IMatchingContext matchingContext;

        /// <summary>
        /// The changes
        /// </summary>
        private readonly List<ModelChange> changes = [];

        /// <summary>
        /// The references that could not be compared
        /// </summary>
        private readonly List<UndeterminedReference> undeterminedReferences = [];

        /// <summary>
        /// The reference and composite properties
        /// </summary>
        private readonly List<PropertyValues> properties = [];

        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyComparisonContext"/> class.
        /// </summary>
        /// <param name="match">
        /// The <see cref="ElementMatch"/> of the elements that are compared
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> used to compare the elements that they refer to
        /// </param>
        /// <param name="includeDerivedProperties">
        /// A value indicating whether derived properties are compared as well
        /// </param>
        public PropertyComparisonContext(ElementMatch match, IMatchingContext matchingContext, bool includeDerivedProperties)
        {
            this.match = match;
            this.matchingContext = matchingContext;
            this.IncludeDerivedProperties = includeDerivedProperties;
        }

        /// <summary>
        /// Gets a value indicating whether derived properties are compared as well
        /// </summary>
        public override bool IncludeDerivedProperties { get; }

        /// <summary>
        /// Gets the changes, available once <see cref="Complete"/> has been called
        /// </summary>
        public IReadOnlyList<ModelChange> Changes => this.changes;

        /// <summary>
        /// Gets the references that could not be compared, available once <see cref="Complete"/> has been called
        /// </summary>
        public IReadOnlyList<UndeterminedReference> UndeterminedReferences => this.undeterminedReferences;

        /// <summary>
        /// Compares the value of a single-valued property that is typed by a data type
        /// </summary>
        /// <typeparam name="TValue">The type of the value</typeparam>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oldValue">The value in the old model</param>
        /// <param name="newValue">The value in the new model</param>
        public override void CompareValue<TValue>(string propertyName, TValue oldValue, TValue newValue)
        {
            if (Equals(QueryContent(oldValue), QueryContent(newValue)))
            {
                return;
            }

            this.AddChange(propertyName == NamePropertyName ? ModelChangeKind.Renamed : ModelChangeKind.Changed, propertyName, oldValue, newValue);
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
            var oldList = oldValues.Cast<object>().ToList();
            var newList = newValues.Cast<object>().ToList();

            var oldContent = oldList.Select(QueryContent).ToList();
            var newContent = newList.Select(QueryContent).ToList();

            if (oldContent.SequenceEqual(newContent))
            {
                return;
            }

            var remainingValues = newContent.ToList();
            var hasSameValues = oldContent.Count == newContent.Count && oldContent.All(remainingValues.Remove);

            if (!hasSameValues)
            {
                this.AddChange(ModelChangeKind.Changed, propertyName, oldList, newList);
            }
            else if (isOrdered)
            {
                this.AddChange(ModelChangeKind.Reordered, propertyName, oldList, newList);
            }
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
            this.AddReferences(propertyName, oldValue == null ? [] : [oldValue], newValue == null ? [] : [newValue], true, false, subsettedPropertyNames);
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
            this.AddReferences(propertyName, oldValues.Where(x => x != null).ToList(), newValues.Where(x => x != null).ToList(), false, isOrdered, subsettedPropertyNames);
        }

        /// <summary>
        /// Compares a reference whose opposite is the property that is compared
        /// </summary>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oppositePropertyName">The name of the opposite, a property of the referenced element</param>
        /// <param name="oldValue">The referenced element in the old model, null when there is none</param>
        /// <param name="newValue">The referenced element in the new model, null when there is none</param>
        public override void CompareOppositeReference(string propertyName, string oppositePropertyName, IElement oldValue, IElement newValue)
        {
            this.AddReferences(propertyName, oldValue == null ? [] : [oldValue], newValue == null ? [] : [newValue], true, false, [], true);
        }

        /// <summary>
        /// Compares references whose opposite is the property that is compared
        /// </summary>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oppositePropertyName">The name of the opposite, a property of the referenced elements</param>
        /// <param name="oldValues">The referenced elements in the old model</param>
        /// <param name="newValues">The referenced elements in the new model</param>
        public override void CompareOppositeReferences(string propertyName, string oppositePropertyName, IEnumerable<IElement> oldValues, IEnumerable<IElement> newValues)
        {
            this.AddReferences(propertyName, oldValues.Where(x => x != null).ToList(), newValues.Where(x => x != null).ToList(), false, false, [], true);
        }

        /// <summary>
        /// Compares the references and the composite properties, once all properties have been received: a property can
        /// subset another one, in which case a change is reported once, for the property that subsets
        /// </summary>
        public void Complete()
        {
            this.AddCompositeProperties();

            foreach (var property in this.properties)
            {
                this.QueryAllValues(property);
            }

            foreach (var property in this.properties)
            {
                this.QueryDifferences(property);
            }

            foreach (var property in this.properties.OrderBy(x => x.Name, StringComparer.Ordinal))
            {
                this.AddReferenceChanges(property);
            }
        }

        /// <summary>
        /// Queries the content of a value, on which it is compared
        /// </summary>
        /// <param name="value">The value, may be null</param>
        /// <returns>The content, null for a text that is missing or empty</returns>
        private static object QueryContent(object value)
        {
            return value is string text ? QueryTextContent(text) : value;
        }

        /// <summary>
        /// Queries the content of a text
        /// </summary>
        /// <param name="text">The text</param>
        /// <returns>The content, null when the text is empty</returns>
        private static string QueryTextContent(string text)
        {
            return text.Length == 0 ? null : text.QueryContent();
        }

        /// <summary>
        /// Adds a reference property
        /// </summary>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oldElements">The referenced elements in the old model</param>
        /// <param name="newElements">The referenced elements in the new model</param>
        /// <param name="isSingleValued">A value indicating whether the property holds at most one value</param>
        /// <param name="isOrdered">A value indicating whether the order of the references is part of the content</param>
        /// <param name="subsettedPropertyNames">The names of the other compared properties that the property subsets</param>
        /// <param name="isComparedByOpposite">A value indicating whether the references to elements of the model are compared as the value of the opposite property</param>
        private void AddReferences(string propertyName, List<IElement> oldElements, List<IElement> newElements, bool isSingleValued, bool isOrdered, string[] subsettedPropertyNames, bool isComparedByOpposite = false)
        {
            this.properties.Add(new PropertyValues
            {
                Name = propertyName,
                IsComparedByOpposite = isComparedByOpposite,
                IsSingleValued = isSingleValued,
                IsOrdered = isOrdered,
                SubsettedPropertyNames = subsettedPropertyNames,
                OldElements = oldElements,
                NewElements = newElements,

                // a value that was set after reading takes the place of a reference that could not be resolved
                OldUnresolvedReferences = isSingleValued && oldElements.Count > 0 ? [] : this.match.OldElement.QueryUnresolvedReferences(propertyName).ToList(),
                NewUnresolvedReferences = isSingleValued && newElements.Count > 0 ? [] : this.match.NewElement.QueryUnresolvedReferences(propertyName).ToList()
            });
        }

        /// <summary>
        /// Adds the composite properties of both elements
        /// </summary>
        private void AddCompositeProperties()
        {
            var oldProperties = this.match.OldNode.CompositeProperties.ToDictionary(x => x.Name);
            var newProperties = this.match.NewNode.CompositeProperties.ToDictionary(x => x.Name);

            var names = oldProperties.Keys
                .Union(newProperties.Keys)
                .Union(this.match.OldElement.CompositeReferencePropertyIdentifiers.Keys)
                .Union(this.match.NewElement.CompositeReferencePropertyIdentifiers.Keys);

            foreach (var name in names)
            {
                oldProperties.TryGetValue(name, out var oldProperty);
                newProperties.TryGetValue(name, out var newProperty);

                var property = newProperty ?? oldProperty;

                this.properties.Add(new PropertyValues
                {
                    Name = name,
                    IsComposite = true,
                    IsSingleValued = property?.IsSingleValued ?? false,
                    IsOrdered = property?.IsOrdered ?? false,
                    SubsettedPropertyNames = property?.SubsettedPropertyNames ?? [],
                    OldElements = oldProperty?.Elements.ToList() ?? [],
                    NewElements = newProperty?.Elements.ToList() ?? [],
                    OldUnresolvedReferences = this.match.OldElement.QueryUnresolvedReferences(name).ToList(),
                    NewUnresolvedReferences = this.match.NewElement.QueryUnresolvedReferences(name).ToList()
                });
            }
        }

        /// <summary>
        /// Queries the properties whose value is included in that of a property
        /// </summary>
        /// <param name="property">
        /// The property that is subsetted
        /// </param>
        /// <returns>
        /// The properties that subset it
        /// </returns>
        private IEnumerable<PropertyValues> QuerySubsets(PropertyValues property)
        {
            return this.properties.Where(x => x.SubsettedPropertyNames.Contains(property.Name));
        }

        /// <summary>
        /// Determines all values of a property: those that it holds itself, those of the properties that subset it, and the
        /// elements that refer to it through the opposite. A model that is built in code, or written by another tool, does
        /// not always have a value at all these places
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        private void QueryAllValues(PropertyValues property)
        {
            var subsets = this.QuerySubsets(property).ToList();

            property.AllOldElements = property.OldElements
                .Concat(subsets.SelectMany(x => x.OldElements))
                .Concat(property.IsComposite ? [] : this.matchingContext.OldModel.QueryOppositeReferences(this.match.OldElement, property.Name))
                .Distinct()
                .ToList();

            property.AllNewElements = property.NewElements
                .Concat(subsets.SelectMany(x => x.NewElements))
                .Concat(property.IsComposite ? [] : this.matchingContext.NewModel.QueryOppositeReferences(this.match.NewElement, property.Name))
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// Determines the values of a property that only one of the models has
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        private void QueryDifferences(PropertyValues property)
        {
            var addedElements = new HashSet<IElement>(property.AllNewElements);

            foreach (var oldElement in property.AllOldElements)
            {
                var counterpart = this.QueryCounterpart(oldElement, addedElements);

                if (counterpart == null)
                {
                    property.RemovedElements.Add(oldElement);
                }
                else
                {
                    addedElements.Remove(counterpart);
                }
            }

            property.AddedElements = property.AllNewElements.Where(addedElements.Contains).ToList();
            property.RemovedReferences = property.OldUnresolvedReferences.Except(property.NewUnresolvedReferences).ToList();
            property.AddedReferences = property.NewUnresolvedReferences.Except(property.OldUnresolvedReferences).ToList();
        }

        /// <summary>
        /// Queries the element that corresponds to an element that the old model refers to
        /// </summary>
        /// <param name="oldElement">
        /// The element that the old model refers to
        /// </param>
        /// <param name="newElements">
        /// The elements that the new model refers to
        /// </param>
        /// <returns>
        /// The element in the <paramref name="newElements"/>, null when there is none
        /// </returns>
        private IElement QueryCounterpart(IElement oldElement, HashSet<IElement> newElements)
        {
            if (this.matchingContext.OldModel.TryGetNode(oldElement, out var oldNode) && this.matchingContext.TryGetMatchOfOld(oldNode, out var elementMatch))
            {
                return newElements.Contains(elementMatch.NewElement) ? elementMatch.NewElement : null;
            }

            return newElements.FirstOrDefault(x => this.matchingContext.AreEquivalent(oldElement, x));
        }

        /// <summary>
        /// Adds the changes in a reference or composite property
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        private void AddReferenceChanges(PropertyValues property)
        {
            var subsets = this.QuerySubsets(property).ToList();

            // what changed in a property that subsets this one is reported for that property
            var removedElements = property.RemovedElements.Where(x => !subsets.Exists(y => y.RemovedElements.Contains(x))).ToList();
            var addedElements = property.AddedElements.Where(x => !subsets.Exists(y => y.AddedElements.Contains(x))).ToList();
            var removedReferences = property.RemovedReferences.Where(x => !subsets.Exists(y => y.RemovedReferences.Contains(x))).ToList();
            var addedReferences = property.AddedReferences.Where(x => !subsets.Exists(y => y.AddedReferences.Contains(x))).ToList();

            // an element that was added, removed or moved is reported as such, unless a reference may be to that element
            var undeterminedRemovedElements = property.IsComposite ? removedElements.Count(x => this.IsUndetermined(x, property.Name, true)) : removedElements.Count;
            var undeterminedAddedElements = property.IsComposite ? addedElements.Count(x => this.IsUndetermined(x, property.Name, false)) : addedElements.Count;

            if (removedReferences.Count + addedReferences.Count > 0
                && undeterminedRemovedElements + removedReferences.Count > 0
                && undeterminedAddedElements + addedReferences.Count > 0)
            {
                this.undeterminedReferences.Add(new UndeterminedReference
                {
                    OldElement = this.match.OldElement,
                    NewElement = this.match.NewElement,
                    PropertyName = property.Name,
                    OldValue = property.QueryOldValue(),
                    NewValue = property.QueryNewValue()
                });

                return;
            }

            if (property.IsComparedByOpposite)
            {
                // these links are compared as the value of the opposite, a property of the other element
                removedElements.RemoveAll(x => this.matchingContext.OldModel.TryGetNode(x, out _));
                addedElements.RemoveAll(x => this.matchingContext.NewModel.TryGetNode(x, out _));
            }

            if (property.IsComposite)
            {
                // an element that was added, removed or moved is reported as such, here it is about the elements that the
                // owner still contains, but through other properties
                removedElements.RemoveAll(x => !this.IsStillContained(x, true));
                addedElements.RemoveAll(x => !this.IsStillContained(x, false));
            }

            if (removedElements.Count + addedElements.Count + removedReferences.Count + addedReferences.Count > 0)
            {
                this.AddChange(ModelChangeKind.Changed, property.Name, property.QueryOldValue(), property.QueryNewValue());

                if (!property.IsComposite)
                {
                    return;
                }
            }

            if (this.IsReordered(property, subsets))
            {
                this.AddChange(ModelChangeKind.Reordered, property.Name, property.QueryOldValue(), property.QueryNewValue());
            }
        }

        /// <summary>
        /// Queries whether it is not known that a contained element was added or removed, since a reference of the other
        /// owner that is not resolved may be to that element
        /// </summary>
        /// <param name="element">
        /// The contained element
        /// </param>
        /// <param name="propertyName">
        /// The name of the composite property
        /// </param>
        /// <param name="isOld">
        /// A value indicating whether the element is one of the old model
        /// </param>
        /// <returns>
        /// true when it is not known
        /// </returns>
        private bool IsUndetermined(IElement element, string propertyName, bool isOld)
        {
            if (isOld)
            {
                return this.matchingContext.OldModel.TryGetNode(element, out var oldNode)
                       && !this.matchingContext.TryGetMatchOfOld(oldNode, out _)
                       && oldNode.QueryPossibleReferences(this.match.NewNode, propertyName).Count > 0;
            }

            return this.matchingContext.NewModel.TryGetNode(element, out var newNode)
                   && !this.matchingContext.TryGetMatchOfNew(newNode, out _)
                   && newNode.QueryPossibleReferences(this.match.OldNode, propertyName).Count > 0;
        }

        /// <summary>
        /// Queries whether a contained element is matched with an element that the other owner contains
        /// </summary>
        /// <param name="element">
        /// The contained element
        /// </param>
        /// <param name="isOld">
        /// A value indicating whether the element is one of the old model
        /// </param>
        /// <returns>
        /// true when both elements that are compared contain the element
        /// </returns>
        private bool IsStillContained(IElement element, bool isOld)
        {
            ElementMatch elementMatch;

            if (isOld)
            {
                this.matchingContext.OldModel.TryGetNode(element, out var oldNode);
                this.matchingContext.TryGetMatchOfOld(oldNode, out elementMatch);
            }
            else
            {
                this.matchingContext.NewModel.TryGetNode(element, out var newNode);
                this.matchingContext.TryGetMatchOfNew(newNode, out elementMatch);
            }

            return elementMatch != null
                   && ReferenceEquals(elementMatch.OldNode.Owner, this.match.OldNode)
                   && ReferenceEquals(elementMatch.NewNode.Owner, this.match.NewNode);
        }

        /// <summary>
        /// Queries whether an ordered property holds the values that both models have in another order
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <param name="subsets">
        /// The properties that subset it
        /// </param>
        /// <returns>
        /// true when the order is another one, and this is not reported for one of the <paramref name="subsets"/>
        /// </returns>
        private bool IsReordered(PropertyValues property, List<PropertyValues> subsets)
        {
            if (!property.IsOrdered)
            {
                return false;
            }

            var reorderedSubsets = subsets.Where(x => this.IsReordered(x, [])).ToList();

            // the position in the new model of each of the values of the old model
            var remainingElements = new HashSet<IElement>(property.NewElements);
            var positions = new List<int>();

            foreach (var oldElement in property.OldElements.Where(x => !reorderedSubsets.Exists(y => y.OldElements.Contains(x))))
            {
                var counterpart = this.QueryCounterpart(oldElement, remainingElements);

                if (counterpart != null)
                {
                    remainingElements.Remove(counterpart);
                    positions.Add(property.NewElements.IndexOf(counterpart));
                }
            }

            return positions.Zip(positions.Skip(1), (x, y) => x > y).Any(x => x);
        }

        /// <summary>
        /// Adds a <see cref="ModelChange"/> of the elements that are compared
        /// </summary>
        /// <param name="kind">The kind of change</param>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oldValue">The value in the old model</param>
        /// <param name="newValue">The value in the new model</param>
        private void AddChange(ModelChangeKind kind, string propertyName, object oldValue, object newValue)
        {
            this.changes.Add(new ModelChange
            {
                Kind = kind,
                OldElement = this.match.OldElement,
                NewElement = this.match.NewElement,
                Match = this.match,
                PropertyName = propertyName,
                OldValue = oldValue,
                NewValue = newValue,
                IsDocumentation = this.match.NewNode.IsDocumentation
            });
        }
    }
}
