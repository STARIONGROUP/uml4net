// -------------------------------------------------------------------------------------------------
// <copyright file="ElementKeyCalculator.cs" company="Starion Group S.A.">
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
    using System.Globalization;
    using System.Linq;
    using System.Text;

    using uml4net.Activities;
    using uml4net.Classification;
    using uml4net.CommonBehavior;
    using uml4net.CommonStructure;
    using uml4net.Extensions.Comparison.Comparers;
    using uml4net.Packages;
    using uml4net.SimpleClassifiers;
    using uml4net.StateMachines;
    using uml4net.StructuredClassifiers;

    /// <summary>
    /// The purpose of the <see cref="ElementKeyCalculator"/> is to calculate the keys on which elements that have no name
    /// are matched
    /// </summary>
    public class ElementKeyCalculator : IElementKeyCalculator
    {
        /// <summary>
        /// The (injected) <see cref="IElementComparerFacade"/> used to query the properties of the elements
        /// </summary>
        private readonly IElementComparerFacade elementComparerFacade;

        /// <summary>
        /// Initializes a new instance of the <see cref="ElementKeyCalculator"/> class.
        /// </summary>
        /// <param name="elementComparerFacade">
        /// The (injected) <see cref="IElementComparerFacade"/> used to query the properties of the elements
        /// </param>
        public ElementKeyCalculator(IElementComparerFacade elementComparerFacade)
        {
            this.elementComparerFacade = elementComparerFacade ?? throw new ArgumentNullException(nameof(elementComparerFacade));
        }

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
        public string QueryRoleKey(ModelNode node, IModelIndex model, IMatchingContext matchingContext)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            if (matchingContext == null)
            {
                throw new ArgumentNullException(nameof(matchingContext));
            }

            switch (node.Element)
            {
                case IComment comment:
                    return comment.Body.QueryContent();
                case IConstraint:
                    return string.Concat(node.Children.Where(x => !x.IsDocumentation).Select(x => this.QueryContentKey(x, model, matchingContext)));
                case IParameter parameter:
                    return parameter.Direction == ParameterDirectionKind.Return ? "return" : null;
            }

            if (node.Element is IAssociation association)
            {
                return QueryAssociationKey(association, model, matchingContext);
            }

            var references = QueryIdentifyingReferences(node.Element);

            if (references == null)
            {
                return null;
            }

            return string.Join("|", references.Select(x => matchingContext.QueryIdentity(model, x)).Concat(node.Element.QueryUnresolvedReferences()));
        }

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
        public string QueryContentKey(ModelNode node, IModelIndex model, IMatchingContext matchingContext)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            var key = new StringBuilder();

            this.AppendContent(key, node, model, matchingContext);

            return key.ToString();
        }

        /// <summary>
        /// Queries the key of an association: the member ends that are an attribute of a class, since a property is the end
        /// of one association only. An association that owns all its ends is identified by their names and types
        /// </summary>
        /// <param name="association">
        /// The <see cref="IAssociation"/>
        /// </param>
        /// <param name="model">
        /// The <see cref="IModelIndex"/> of the model that the association is part of
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> used to identify the member ends
        /// </param>
        /// <returns>
        /// The key, null for an association without member ends
        /// </returns>
        private static string QueryAssociationKey(IAssociation association, IModelIndex model, IMatchingContext matchingContext)
        {
            var memberEnds = association.MemberEnd.Concat(model.QueryOppositeReferences(association, "memberEnd").OfType<IProperty>()).Distinct().ToList();
            var attributes = memberEnds.Where(x => model.TryGetNode(x, out var node) && !ReferenceEquals(node.Owner?.Element, association)).ToList();

            var keys = attributes.Count > 0
                ? attributes.Select(x => matchingContext.QueryIdentity(model, x))
                : memberEnds.Select(x => $"{x.Name}:{matchingContext.QueryIdentity(model, x.Type)}");

            return memberEnds.Count == 0 ? null : string.Join("|", keys.OrderBy(x => x, StringComparer.Ordinal));
        }

        /// <summary>
        /// Queries the elements that an element refers to and that identify it in its owner
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IElement"/>
        /// </param>
        /// <returns>
        /// The referenced elements, in which null stands for a reference without value; null when the metaclass has no
        /// identifying references
        /// </returns>
        private static IEnumerable<IElement> QueryIdentifyingReferences(IElement element)
        {
            return element switch
            {
                IGeneralization generalization => [generalization.General],
                IPackageImport packageImport => [packageImport.ImportedPackage],
                IElementImport elementImport => [elementImport.ImportedElement],
                IPackageMerge packageMerge => [packageMerge.MergedPackage],
                IProfileApplication profileApplication => [profileApplication.AppliedProfile],
                ITemplateBinding templateBinding => [templateBinding.Signature],
                ITemplateParameterSubstitution substitution => [substitution.Formal],
                IInterfaceRealization interfaceRealization => [interfaceRealization.Contract],
                IDependency dependency => dependency.Client.Concat(dependency.Supplier),
                ISlot slot => [slot.DefiningFeature],
                IConnectorEnd connectorEnd => [connectorEnd.Role, connectorEnd.PartWithPort],
                ITransition transition => [transition.Source, transition.Target],
                IActivityEdge activityEdge => [activityEdge.Source, activityEdge.Target],
                ITrigger trigger => [trigger.Event],
                _ => null
            };
        }

        /// <summary>
        /// Appends the content of an element, and of the elements that it contains, to a key
        /// </summary>
        /// <param name="key">
        /// The <see cref="StringBuilder"/> to which the content is appended
        /// </param>
        /// <param name="node">
        /// The <see cref="ModelNode"/> of the element
        /// </param>
        /// <param name="model">
        /// The <see cref="IModelIndex"/> of the model that the element is part of
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> used to identify the elements that it refers to
        /// </param>
        private void AppendContent(StringBuilder key, ModelNode node, IModelIndex model, IMatchingContext matchingContext)
        {
            key.Append('{').Append(node.Metaclass);

            this.elementComparerFacade.Compare(node.Metaclass, node.Element, node.Element, new ContentKeyContext(key, model, matchingContext));

            foreach (var child in node.Children)
            {
                key.Append(';').Append(child.Role).Append('=');

                this.AppendContent(key, child, model, matchingContext);
            }

            key.Append('}');
        }

        /// <summary>
        /// The <see cref="ComparisonContext"/> that appends the values of the properties of one element to a key
        /// </summary>
        private sealed class ContentKeyContext : ComparisonContext
        {
            /// <summary>
            /// The <see cref="StringBuilder"/> to which the values are appended
            /// </summary>
            private readonly StringBuilder key;

            /// <summary>
            /// The <see cref="IModelIndex"/> of the model that the element is part of
            /// </summary>
            private readonly IModelIndex model;

            /// <summary>
            /// The <see cref="IMatchingContext"/> used to identify the elements that it refers to
            /// </summary>
            private readonly IMatchingContext matchingContext;

            /// <summary>
            /// Initializes a new instance of the <see cref="ContentKeyContext"/> class.
            /// </summary>
            /// <param name="key">
            /// The <see cref="StringBuilder"/> to which the values are appended
            /// </param>
            /// <param name="model">
            /// The <see cref="IModelIndex"/> of the model that the element is part of
            /// </param>
            /// <param name="matchingContext">
            /// The <see cref="IMatchingContext"/> used to identify the elements that it refers to
            /// </param>
            public ContentKeyContext(StringBuilder key, IModelIndex model, IMatchingContext matchingContext)
            {
                this.key = key;
                this.model = model;
                this.matchingContext = matchingContext;
            }

            /// <summary>
            /// Appends the value of a single-valued property that is typed by a data type
            /// </summary>
            /// <typeparam name="TValue">The type of the value</typeparam>
            /// <param name="propertyName">The name of the property</param>
            /// <param name="oldValue">The value</param>
            /// <param name="newValue">The same value</param>
            public override void CompareValue<TValue>(string propertyName, TValue oldValue, TValue newValue)
            {
                this.Append(propertyName, Convert.ToString(oldValue, CultureInfo.InvariantCulture));
            }

            /// <summary>
            /// Appends the values of a multivalued property that is typed by a data type
            /// </summary>
            /// <typeparam name="TValue">The type of the values</typeparam>
            /// <param name="propertyName">The name of the property</param>
            /// <param name="oldValues">The values</param>
            /// <param name="newValues">The same values</param>
            /// <param name="isOrdered">A value indicating whether the order of the values is part of the content</param>
            public override void CompareValues<TValue>(string propertyName, IEnumerable<TValue> oldValues, IEnumerable<TValue> newValues, bool isOrdered)
            {
                this.Append(propertyName, oldValues.Select(x => Convert.ToString(x, CultureInfo.InvariantCulture)), isOrdered);
            }

            /// <summary>
            /// Appends the identity of a referenced element
            /// </summary>
            /// <param name="propertyName">The name of the property</param>
            /// <param name="oldValue">The referenced element</param>
            /// <param name="newValue">The same element</param>
            /// <param name="subsettedPropertyNames">The names of the other compared properties that the property subsets</param>
            public override void CompareReference(string propertyName, IElement oldValue, IElement newValue, params string[] subsettedPropertyNames)
            {
                this.Append(propertyName, this.matchingContext.QueryIdentity(this.model, oldValue));
            }

            /// <summary>
            /// Appends the identities of the referenced elements
            /// </summary>
            /// <param name="propertyName">The name of the property</param>
            /// <param name="oldValues">The referenced elements</param>
            /// <param name="newValues">The same elements</param>
            /// <param name="isOrdered">A value indicating whether the order of the references is part of the content</param>
            /// <param name="subsettedPropertyNames">The names of the other compared properties that the property subsets</param>
            public override void CompareReferences(string propertyName, IEnumerable<IElement> oldValues, IEnumerable<IElement> newValues, bool isOrdered, params string[] subsettedPropertyNames)
            {
                this.Append(propertyName, oldValues.Select(x => this.matchingContext.QueryIdentity(this.model, x)), isOrdered);
            }

            /// <summary>
            /// Appends the values of a property
            /// </summary>
            /// <param name="propertyName">The name of the property</param>
            /// <param name="values">The values</param>
            /// <param name="isOrdered">A value indicating whether the order of the values is part of the content</param>
            private void Append(string propertyName, IEnumerable<string> values, bool isOrdered)
            {
                this.Append(propertyName, string.Join("|", isOrdered ? values : values.OrderBy(x => x, StringComparer.Ordinal)));
            }

            /// <summary>
            /// Appends the value of a property, unless it is empty
            /// </summary>
            /// <param name="propertyName">The name of the property</param>
            /// <param name="value">The value</param>
            private void Append(string propertyName, string value)
            {
                if (!string.IsNullOrEmpty(value))
                {
                    this.key.Append(';').Append(propertyName).Append('=').Append(value.QueryContent());
                }
            }
        }
    }
}
