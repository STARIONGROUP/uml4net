// -------------------------------------------------------------------------------------------------
// <copyright file="ComparisonContext.cs" company="Starion Group S.A.">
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
    /// The abstract super class of the <see cref="IComparisonContext"/> implementations, which ignores everything that a
    /// sub class does not override
    /// </summary>
    public abstract class ComparisonContext : IComparisonContext
    {
        /// <summary>
        /// Gets a value indicating whether derived properties are compared as well
        /// </summary>
        public virtual bool IncludeDerivedProperties => false;

        /// <summary>
        /// Compares the value of a single-valued property that is typed by a data type
        /// </summary>
        /// <typeparam name="TValue">The type of the value</typeparam>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oldValue">The value in the old model</param>
        /// <param name="newValue">The value in the new model</param>
        public virtual void CompareValue<TValue>(string propertyName, TValue oldValue, TValue newValue)
        {
        }

        /// <summary>
        /// Compares the values of a multivalued property that is typed by a data type
        /// </summary>
        /// <typeparam name="TValue">The type of the values</typeparam>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oldValues">The values in the old model</param>
        /// <param name="newValues">The values in the new model</param>
        /// <param name="isOrdered">A value indicating whether the order of the values is part of the content</param>
        public virtual void CompareValues<TValue>(string propertyName, IEnumerable<TValue> oldValues, IEnumerable<TValue> newValues, bool isOrdered)
        {
        }

        /// <summary>
        /// Compares a single-valued reference to an element
        /// </summary>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oldValue">The referenced element in the old model, null when there is none</param>
        /// <param name="newValue">The referenced element in the new model, null when there is none</param>
        /// <param name="subsettedPropertyNames">The names of the other compared properties that the property subsets</param>
        public virtual void CompareReference(string propertyName, IElement oldValue, IElement newValue, params string[] subsettedPropertyNames)
        {
        }

        /// <summary>
        /// Compares a multivalued reference to elements
        /// </summary>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oldValues">The referenced elements in the old model</param>
        /// <param name="newValues">The referenced elements in the new model</param>
        /// <param name="isOrdered">A value indicating whether the order of the references is part of the content</param>
        /// <param name="subsettedPropertyNames">The names of the other compared properties that the property subsets</param>
        public virtual void CompareReferences(string propertyName, IEnumerable<IElement> oldValues, IEnumerable<IElement> newValues, bool isOrdered, params string[] subsettedPropertyNames)
        {
        }

        /// <summary>
        /// Compares a reference whose opposite is the property that is compared
        /// </summary>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oppositePropertyName">The name of the opposite, a property of the referenced element</param>
        /// <param name="oldValue">The referenced element in the old model, null when there is none</param>
        /// <param name="newValue">The referenced element in the new model, null when there is none</param>
        public virtual void CompareOppositeReference(string propertyName, string oppositePropertyName, IElement oldValue, IElement newValue)
        {
            this.CompareOppositeReferences(propertyName, oppositePropertyName, oldValue == null ? [] : [oldValue], newValue == null ? [] : [newValue]);
        }

        /// <summary>
        /// Compares references whose opposite is the property that is compared
        /// </summary>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oppositePropertyName">The name of the opposite, a property of the referenced elements</param>
        /// <param name="oldValues">The referenced elements in the old model</param>
        /// <param name="newValues">The referenced elements in the new model</param>
        public virtual void CompareOppositeReferences(string propertyName, string oppositePropertyName, IEnumerable<IElement> oldValues, IEnumerable<IElement> newValues)
        {
        }
    }
}
