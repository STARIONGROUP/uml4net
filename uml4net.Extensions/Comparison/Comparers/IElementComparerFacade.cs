// -------------------------------------------------------------------------------------------------
// <copyright file="IElementComparerFacade.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="IElementComparerFacade"/> is to compare two <see cref="IElement"/>s using the
    /// appropriate <see cref="IElementComparer{TElement}"/> based on the name of the metaclass
    /// </summary>
    public interface IElementComparerFacade
    {
        /// <summary>
        /// Gets the names of the metaclasses that are supported
        /// </summary>
        IReadOnlyCollection<string> Metaclasses { get; }

        /// <summary>
        /// Compares the properties of two <see cref="IElement"/>s, other than the elements that they contain
        /// </summary>
        /// <param name="metaclass">
        /// The name of the metaclass whose properties are compared, both elements are an instance of it
        /// </param>
        /// <param name="oldElement">
        /// The <see cref="IElement"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IElement"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        void Compare(string metaclass, IElement oldElement, IElement newElement, IComparisonContext comparisonContext);

        /// <summary>
        /// Queries the composite properties of the <see cref="IElement"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IElement"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        IEnumerable<CompositeProperty> QueryCompositeProperties(IElement element);
    }
}
