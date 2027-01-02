// -------------------------------------------------------------------------------------------------
// <copyright file="CompositeProperty.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Comparers
{
    using System.Collections.Generic;
    using System.Linq;

    using uml4net.CommonStructure;

    /// <summary>
    /// The value of a composite property of an <see cref="IElement"/>: the elements that it contains through that property
    /// </summary>
    public class CompositeProperty
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CompositeProperty"/> class.
        /// </summary>
        /// <param name="name">
        /// The name of the property, such as <c>ownedAttribute</c>
        /// </param>
        /// <param name="elements">
        /// The contained elements
        /// </param>
        /// <param name="isOrdered">
        /// A value indicating whether the order of the elements is part of the content
        /// </param>
        /// <param name="isSingleValued">
        /// A value indicating whether the property holds at most one element
        /// </param>
        /// <param name="subsettedPropertyNames">
        /// The names of the other properties of the same element that the property subsets; their value includes the
        /// <paramref name="elements"/>
        /// </param>
        public CompositeProperty(string name, IEnumerable<IElement> elements, bool isOrdered, bool isSingleValued, params string[] subsettedPropertyNames)
        {
            this.Name = name;
            this.Elements = elements.ToList();
            this.IsOrdered = isOrdered;
            this.IsSingleValued = isSingleValued;
            this.SubsettedPropertyNames = subsettedPropertyNames;
        }

        /// <summary>
        /// Gets the name of the property, such as <c>ownedAttribute</c>
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the contained elements
        /// </summary>
        public IReadOnlyList<IElement> Elements { get; }

        /// <summary>
        /// Gets a value indicating whether the order of the <see cref="Elements"/> is part of the content
        /// </summary>
        public bool IsOrdered { get; }

        /// <summary>
        /// Gets a value indicating whether the property holds at most one element
        /// </summary>
        public bool IsSingleValued { get; }

        /// <summary>
        /// Gets the names of the other properties of the same element that the property subsets
        /// </summary>
        public IReadOnlyList<string> SubsettedPropertyNames { get; }
    }
}
