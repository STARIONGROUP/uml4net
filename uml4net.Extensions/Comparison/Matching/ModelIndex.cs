// -------------------------------------------------------------------------------------------------
// <copyright file="ModelIndex.cs" company="Starion Group S.A.">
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
    using uml4net.Packages;
    using uml4net.Profiling;
    using uml4net.Values;

    /// <summary>
    /// The purpose of the <see cref="ModelIndex"/> is to provide access to all the elements of a model that is compared
    /// </summary>
    public class ModelIndex : IModelIndex
    {
        /// <summary>
        /// The (injected) <see cref="IElementComparerFacade"/> used to query the properties of the elements
        /// </summary>
        private readonly IElementComparerFacade elementComparerFacade;

        /// <summary>
        /// The nodes by element
        /// </summary>
        private readonly Dictionary<IXmiElement, ModelNode> nodesByElement = [];

        /// <summary>
        /// The elements that refer to an element through the opposite of a property, by element and name of the property
        /// </summary>
        private readonly Dictionary<(IElement Element, string PropertyName), List<IElement>> oppositeReferences = [];

        /// <summary>
        /// Backing field for <see cref="Roots"/>
        /// </summary>
        private readonly List<ModelNode> roots = [];

        /// <summary>
        /// Backing field for <see cref="Nodes"/>
        /// </summary>
        private readonly List<ModelNode> nodes = [];

        /// <summary>
        /// The stereotype applications by identifier, created when the first one is asked for
        /// </summary>
        private readonly Lazy<Dictionary<string, StereoTypeApplication>> stereoTypeApplications;

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelIndex"/> class.
        /// </summary>
        /// <param name="rootElements">
        /// The root elements of the model
        /// </param>
        /// <param name="elementComparerFacade">
        /// The <see cref="IElementComparerFacade"/> used to query the properties of the elements
        /// </param>
        public ModelIndex(IEnumerable<IElement> rootElements, IElementComparerFacade elementComparerFacade)
        {
            if (rootElements == null)
            {
                throw new ArgumentNullException(nameof(rootElements));
            }

            this.elementComparerFacade = elementComparerFacade ?? throw new ArgumentNullException(nameof(elementComparerFacade));

            this.stereoTypeApplications = new Lazy<Dictionary<string, StereoTypeApplication>>(this.CreateStereoTypeApplications);

            var distinctElements = new HashSet<IElement>(rootElements);

            // an element that is contained by another one is part of that one
            foreach (var element in distinctElements.Where(x => !IsContainedByAny(x, distinctElements)))
            {
                this.roots.Add(this.AddNode(element, null));
            }

            foreach (var node in this.nodes)
            {
                this.elementComparerFacade.Compare(node.Metaclass, node.Element, node.Element, new OppositeReferenceContext(node.Element, this.oppositeReferences));
            }
        }

        /// <summary>
        /// Gets the nodes of the root packages
        /// </summary>
        public IReadOnlyList<ModelNode> Roots => this.roots;

        /// <summary>
        /// Gets the nodes of all elements, an owner always comes before the elements that it contains
        /// </summary>
        public IReadOnlyList<ModelNode> Nodes => this.nodes;

        /// <summary>
        /// Tries to get the <see cref="ModelNode"/> of an element
        /// </summary>
        /// <param name="element">
        /// The <see cref="IXmiElement"/>, may be null
        /// </param>
        /// <param name="node">
        /// The <see cref="ModelNode"/> when the element is part of the model
        /// </param>
        /// <returns>
        /// true when the element is part of the model
        /// </returns>
        public bool TryGetNode(IXmiElement element, out ModelNode node)
        {
            node = null;

            return element != null && this.nodesByElement.TryGetValue(element, out node);
        }

        /// <summary>
        /// Queries the elements that refer to the <paramref name="element"/> through the opposite of a property
        /// </summary>
        /// <param name="element">
        /// The referenced <see cref="IElement"/>
        /// </param>
        /// <param name="propertyName">
        /// The name of the property of the <paramref name="element"/>, such as <c>memberEnd</c>
        /// </param>
        /// <returns>
        /// The referring elements
        /// </returns>
        public IReadOnlyList<IElement> QueryOppositeReferences(IElement element, string propertyName)
        {
            return this.oppositeReferences.TryGetValue((element, propertyName), out var references) ? references : [];
        }

        /// <summary>
        /// Tries to get the stereotype application with an identifier, of those that extend an element of the model
        /// </summary>
        /// <param name="identifier">
        /// The name of the document and the <c>xmi:id</c>, separated by a <c>#</c>
        /// </param>
        /// <param name="stereoTypeApplication">
        /// The <see cref="StereoTypeApplication"/> when there is one with the <paramref name="identifier"/>
        /// </param>
        /// <returns>
        /// true when the stereotype application is part of the model
        /// </returns>
        public bool TryGetStereoTypeApplication(string identifier, out StereoTypeApplication stereoTypeApplication)
        {
            return this.stereoTypeApplications.Value.TryGetValue(identifier, out stereoTypeApplication);
        }

        /// <summary>
        /// Queries whether an element is contained, directly or indirectly, by one of the other elements
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IElement"/>
        /// </param>
        /// <param name="elements">
        /// The elements
        /// </param>
        /// <returns>
        /// true when one of the <paramref name="elements"/> contains the <paramref name="element"/>
        /// </returns>
        private static bool IsContainedByAny(IElement element, HashSet<IElement> elements)
        {
            for (var owner = element.Possessor; owner != null; owner = owner.Possessor)
            {
                if (elements.Contains(owner))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Queries the lower and upper value of a multiplicity that are not a literal, such as an expression. The comparers
        /// compare the effective lower and upper bound, which does not include these
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IElement"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, empty for an element without multiplicity
        /// </returns>
        private static IEnumerable<CompositeProperty> QueryNonLiteralBounds(IElement element)
        {
            if (element is not IMultiplicityElement multiplicityElement)
            {
                yield break;
            }

            yield return new CompositeProperty("lowerValue", multiplicityElement.LowerValue.Where(x => x is not (ILiteralInteger or ILiteralUnlimitedNatural)), false, true);
            yield return new CompositeProperty("upperValue", multiplicityElement.UpperValue.Where(x => x is not (ILiteralInteger or ILiteralUnlimitedNatural)), false, true);
        }

        /// <summary>
        /// Creates the dictionary of the stereotype applications that extend the elements of the model
        /// </summary>
        /// <returns>
        /// The stereotype applications by identifier; the first one is kept when an identifier is used more than once
        /// </returns>
        private Dictionary<string, StereoTypeApplication> CreateStereoTypeApplications()
        {
            return this.nodes
                .SelectMany(x => x.Element.QueryStereoTypeApplications())
                .Where(x => !string.IsNullOrEmpty(x.XmiId))
                .GroupBy(x => $"{x.DocumentName}#{x.XmiId}")
                .ToDictionary(x => x.Key, x => x.First());
        }

        /// <summary>
        /// Adds the node of an element and, recursively, of the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The <see cref="IElement"/>
        /// </param>
        /// <param name="owner">
        /// The <see cref="ModelNode"/> of the element that contains it, null for a root package
        /// </param>
        /// <returns>
        /// The <see cref="ModelNode"/>
        /// </returns>
        private ModelNode AddNode(IElement element, ModelNode owner)
        {
            var compositeProperties = this.elementComparerFacade.QueryCompositeProperties(element)
                .Concat(QueryNonLiteralBounds(element))
                .Where(x => x.Elements.Count > 0)
                .ToList();

            var node = new ModelNode(element, owner, compositeProperties);

            this.nodes.Add(node);
            this.nodesByElement.Add(element, node);

            foreach (var compositeProperty in compositeProperties)
            {
                foreach (var containedElement in compositeProperty.Elements)
                {
                    if (!this.nodesByElement.TryGetValue(containedElement, out var child))
                    {
                        child = this.AddNode(containedElement, node);
                    }

                    if (ReferenceEquals(child.Owner, node))
                    {
                        child.AddContainingProperty(compositeProperty);
                    }
                }
            }

            return node;
        }

        /// <summary>
        /// The <see cref="ComparisonContext"/> that collects the references whose opposite is the property that is compared
        /// </summary>
        private sealed class OppositeReferenceContext : ComparisonContext
        {
            /// <summary>
            /// The referring element
            /// </summary>
            private readonly IElement element;

            /// <summary>
            /// The collected references
            /// </summary>
            private readonly Dictionary<(IElement Element, string PropertyName), List<IElement>> oppositeReferences;

            /// <summary>
            /// Initializes a new instance of the <see cref="OppositeReferenceContext"/> class.
            /// </summary>
            /// <param name="element">
            /// The referring element
            /// </param>
            /// <param name="oppositeReferences">
            /// The dictionary to which the references are added
            /// </param>
            public OppositeReferenceContext(IElement element, Dictionary<(IElement Element, string PropertyName), List<IElement>> oppositeReferences)
            {
                this.element = element;
                this.oppositeReferences = oppositeReferences;
            }

            /// <summary>
            /// Registers the values of a reference whose opposite is the property that is compared
            /// </summary>
            /// <param name="propertyName">The name of the property</param>
            /// <param name="oppositePropertyName">The name of the opposite, a property of the referenced elements</param>
            /// <param name="oldValues">The referenced elements</param>
            /// <param name="newValues">The same elements, since the element is compared with itself</param>
            public override void CompareOppositeReferences(string propertyName, string oppositePropertyName, IEnumerable<IElement> oldValues, IEnumerable<IElement> newValues)
            {
                foreach (var value in oldValues.Where(x => x != null))
                {
                    if (!this.oppositeReferences.TryGetValue((value, oppositePropertyName), out var references))
                    {
                        references = [];
                        this.oppositeReferences.Add((value, oppositePropertyName), references);
                    }

                    references.Add(this.element);
                }
            }
        }
    }
}
