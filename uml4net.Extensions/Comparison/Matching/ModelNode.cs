// -------------------------------------------------------------------------------------------------
// <copyright file="ModelNode.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Matching
{
    using System.Collections.Generic;
    using System.Linq;

    using uml4net.CommonStructure;
    using uml4net.Extensions.Comparison.Comparers;

    /// <summary>
    /// An <see cref="IElement"/> and its position in the containment tree of a model
    /// </summary>
    public class ModelNode
    {
        /// <summary>
        /// Backing field for <see cref="Children"/>
        /// </summary>
        private readonly List<ModelNode> children = [];

        /// <summary>
        /// Backing field for <see cref="ContainingProperties"/>
        /// </summary>
        private readonly List<CompositeProperty> containingProperties = [];

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelNode"/> class.
        /// </summary>
        /// <param name="element">
        /// The <see cref="IElement"/>
        /// </param>
        /// <param name="owner">
        /// The <see cref="ModelNode"/> of the element that contains it, null for a root package
        /// </param>
        /// <param name="compositeProperties">
        /// The composite properties of the element that hold at least one element
        /// </param>
        internal ModelNode(IElement element, ModelNode owner, IReadOnlyList<CompositeProperty> compositeProperties)
        {
            this.Element = element;
            this.Owner = owner;
            this.CompositeProperties = compositeProperties;
            this.Metaclass = element.GetType().Name;
            this.Name = (element as INamedElement)?.Name;

            owner?.children.Add(this);
        }

        /// <summary>
        /// Gets the <see cref="IElement"/>
        /// </summary>
        public IElement Element { get; }

        /// <summary>
        /// Gets the <see cref="ModelNode"/> of the element that contains this one, null for a root package
        /// </summary>
        public ModelNode Owner { get; }

        /// <summary>
        /// Gets the name of the metaclass, such as <c>Class</c>
        /// </summary>
        public string Metaclass { get; }

        /// <summary>
        /// Gets the name of the element, null or empty when it has none
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets a value indicating whether the element has a name
        /// </summary>
        public bool IsNamed => !string.IsNullOrEmpty(this.Name);

        /// <summary>
        /// Gets the nodes of the elements that are contained by this one; an element that is in several composite
        /// properties is included once
        /// </summary>
        public IReadOnlyList<ModelNode> Children => this.children;

        /// <summary>
        /// Gets the composite properties of the element that hold at least one element
        /// </summary>
        public IReadOnlyList<CompositeProperty> CompositeProperties { get; }

        /// <summary>
        /// Gets the composite properties of the <see cref="Owner"/> that hold this element
        /// </summary>
        public IReadOnlyList<CompositeProperty> ContainingProperties => this.containingProperties;

        /// <summary>
        /// Gets a value indicating whether the element is documentation: an owned comment, or an element in one
        /// </summary>
        public bool IsDocumentation => this.Element is IComment || (this.Owner != null && this.Owner.IsDocumentation);

        /// <summary>
        /// Gets a value that identifies the role of the element in its <see cref="Owner"/>: the names of the composite
        /// properties that hold it
        /// </summary>
        public string Role => string.Join(",", this.containingProperties.Select(x => x.Name));

        /// <summary>
        /// Registers a composite property of the <see cref="Owner"/> that holds this element
        /// </summary>
        /// <param name="compositeProperty">
        /// The <see cref="CompositeProperty"/>
        /// </param>
        internal void AddContainingProperty(CompositeProperty compositeProperty)
        {
            this.containingProperties.Add(compositeProperty);
        }
    }
}
