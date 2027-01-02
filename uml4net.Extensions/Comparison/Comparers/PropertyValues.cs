// -------------------------------------------------------------------------------------------------
// <copyright file="PropertyValues.cs" company="Starion Group S.A.">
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
    /// The values of a reference or composite property of two matched elements
    /// </summary>
    internal sealed class PropertyValues
    {
        /// <summary>
        /// Gets or sets the name of the property
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the property holds the elements that are contained
        /// </summary>
        public bool IsComposite { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the references to elements of the model are compared as the value of the
        /// opposite property
        /// </summary>
        public bool IsComparedByOpposite { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the property holds at most one value
        /// </summary>
        public bool IsSingleValued { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the order of the values is part of the content
        /// </summary>
        public bool IsOrdered { get; set; }

        /// <summary>
        /// Gets or sets the names of the other properties whose value includes that of this property
        /// </summary>
        public IReadOnlyList<string> SubsettedPropertyNames { get; set; } = [];

        /// <summary>
        /// Gets or sets the values in the old model as the property holds them
        /// </summary>
        public List<IElement> OldElements { get; set; } = [];

        /// <summary>
        /// Gets or sets the values in the new model as the property holds them
        /// </summary>
        public List<IElement> NewElements { get; set; } = [];

        /// <summary>
        /// Gets or sets the references in the old model that could not be resolved
        /// </summary>
        public List<string> OldUnresolvedReferences { get; set; } = [];

        /// <summary>
        /// Gets or sets the references in the new model that could not be resolved
        /// </summary>
        public List<string> NewUnresolvedReferences { get; set; } = [];

        /// <summary>
        /// Gets or sets all values in the old model, including those that the property holds by way of the properties that
        /// subset it and of the opposite
        /// </summary>
        public List<IElement> AllOldElements { get; set; } = [];

        /// <summary>
        /// Gets or sets all values in the new model, including those that the property holds by way of the properties that
        /// subset it and of the opposite
        /// </summary>
        public List<IElement> AllNewElements { get; set; } = [];

        /// <summary>
        /// Gets or sets the values that only the old model has
        /// </summary>
        public List<IElement> RemovedElements { get; set; } = [];

        /// <summary>
        /// Gets or sets the values that only the new model has
        /// </summary>
        public List<IElement> AddedElements { get; set; } = [];

        /// <summary>
        /// Gets or sets the unresolved references that only the old model has
        /// </summary>
        public List<string> RemovedReferences { get; set; } = [];

        /// <summary>
        /// Gets or sets the unresolved references that only the new model has
        /// </summary>
        public List<string> AddedReferences { get; set; } = [];

        /// <summary>
        /// Queries the value in the old model that is reported
        /// </summary>
        /// <returns>
        /// The one value, or a list of values when the property is multivalued
        /// </returns>
        public object QueryOldValue()
        {
            return this.QueryValue(this.AllOldElements, this.OldUnresolvedReferences);
        }

        /// <summary>
        /// Queries the value in the new model that is reported
        /// </summary>
        /// <returns>
        /// The one value, or a list of values when the property is multivalued
        /// </returns>
        public object QueryNewValue()
        {
            return this.QueryValue(this.AllNewElements, this.NewUnresolvedReferences);
        }

        /// <summary>
        /// Queries the value that is reported
        /// </summary>
        /// <param name="elements">
        /// The elements
        /// </param>
        /// <param name="unresolvedReferences">
        /// The references that could not be resolved
        /// </param>
        /// <returns>
        /// The one value, or a list of values when the property is multivalued
        /// </returns>
        private object QueryValue(List<IElement> elements, List<string> unresolvedReferences)
        {
            var values = elements.Cast<object>().Concat(unresolvedReferences).ToList();

            return this.IsSingleValued && values.Count <= 1 ? values.FirstOrDefault() : values;
        }
    }
}
