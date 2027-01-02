// -------------------------------------------------------------------------------------------------
// <copyright file="IElementComparer.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Comparers
{
    using System.Collections.Generic;

    using uml4net.CommonStructure;

    /// <summary>
    /// The interface definition of a comparer of the instances of one metaclass
    /// </summary>
    /// <typeparam name="TElement">The type of the elements that are compared</typeparam>
    public interface IElementComparer<in TElement> where TElement : IElement
    {
        /// <summary>
        /// Compares the properties of two elements, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The element in the old model
        /// </param>
        /// <param name="newElement">
        /// The element in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        void Compare(TElement oldElement, TElement newElement, IComparisonContext comparisonContext);

        /// <summary>
        /// Queries the composite properties of the element, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject element
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        IEnumerable<CompositeProperty> QueryCompositeProperties(TElement element);
    }
}
