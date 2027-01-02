// -------------------------------------------------------------------------------------------------
// <copyright file="IComparisonContext.cs" company="Starion Group S.A.">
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
    /// The <see cref="IComparisonContext"/> receives the values of the properties of two elements from an
    /// <see cref="IElementComparer{TElement}"/> and compares them
    /// </summary>
    public interface IComparisonContext
    {
        /// <summary>
        /// Gets a value indicating whether derived properties are compared as well
        /// </summary>
        bool IncludeDerivedProperties { get; }

        /// <summary>
        /// Compares the value of a single-valued property that is typed by a data type
        /// </summary>
        /// <typeparam name="TValue">The type of the value</typeparam>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oldValue">The value in the old model</param>
        /// <param name="newValue">The value in the new model</param>
        void CompareValue<TValue>(string propertyName, TValue oldValue, TValue newValue);

        /// <summary>
        /// Compares the values of a multivalued property that is typed by a data type
        /// </summary>
        /// <typeparam name="TValue">The type of the values</typeparam>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oldValues">The values in the old model</param>
        /// <param name="newValues">The values in the new model</param>
        /// <param name="isOrdered">A value indicating whether the order of the values is part of the content</param>
        void CompareValues<TValue>(string propertyName, IEnumerable<TValue> oldValues, IEnumerable<TValue> newValues, bool isOrdered);

        /// <summary>
        /// Compares a single-valued reference to an element
        /// </summary>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oldValue">The referenced element in the old model, null when there is none</param>
        /// <param name="newValue">The referenced element in the new model, null when there is none</param>
        /// <param name="subsettedPropertyNames">The names of the other compared properties that the property subsets</param>
        void CompareReference(string propertyName, IElement oldValue, IElement newValue, params string[] subsettedPropertyNames);

        /// <summary>
        /// Compares a multivalued reference to elements
        /// </summary>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oldValues">The referenced elements in the old model</param>
        /// <param name="newValues">The referenced elements in the new model</param>
        /// <param name="isOrdered">A value indicating whether the order of the references is part of the content</param>
        /// <param name="subsettedPropertyNames">The names of the other compared properties that the property subsets</param>
        void CompareReferences(string propertyName, IEnumerable<IElement> oldValues, IEnumerable<IElement> newValues, bool isOrdered, params string[] subsettedPropertyNames);

        /// <summary>
        /// Compares a reference whose opposite is the property that is compared, such as <c>Property::association</c>, the
        /// opposite of <c>Association::memberEnd</c>. What the opposite can not tell is compared: a reference to an element that
        /// is not part of the model, or that could not be resolved
        /// </summary>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oppositePropertyName">The name of the opposite, a property of the referenced element</param>
        /// <param name="oldValue">The referenced element in the old model, null when there is none</param>
        /// <param name="newValue">The referenced element in the new model, null when there is none</param>
        void CompareOppositeReference(string propertyName, string oppositePropertyName, IElement oldValue, IElement newValue);

        /// <summary>
        /// Compares references whose opposite is the property that is compared, such as <c>Vertex::outgoing</c>, the opposite of
        /// <c>Transition::source</c>. What the opposite can not tell is compared: a reference to an element that is not part of
        /// the model, or that could not be resolved
        /// </summary>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oppositePropertyName">The name of the opposite, a property of the referenced elements</param>
        /// <param name="oldValues">The referenced elements in the old model</param>
        /// <param name="newValues">The referenced elements in the new model</param>
        void CompareOppositeReferences(string propertyName, string oppositePropertyName, IEnumerable<IElement> oldValues, IEnumerable<IElement> newValues);
    }
}
