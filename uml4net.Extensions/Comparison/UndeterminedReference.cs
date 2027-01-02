// -------------------------------------------------------------------------------------------------
// <copyright file="UndeterminedReference.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison
{
    using uml4net.CommonStructure;

    /// <summary>
    /// A reference that could not be compared, because it could not be resolved in at least one of the models: whether it
    /// refers to the same element in both is not known. It is not counted as a change
    /// </summary>
    public class UndeterminedReference
    {
        /// <summary>
        /// Gets or sets the referring element in the old model
        /// </summary>
        public IElement OldElement { get; set; }

        /// <summary>
        /// Gets or sets the referring element in the new model
        /// </summary>
        public IElement NewElement { get; set; }

        /// <summary>
        /// Gets or sets the name of the reference property
        /// </summary>
        public string PropertyName { get; set; }

        /// <summary>
        /// Gets or sets the value in the old model: an <see cref="IElement"/>, or the <c>href</c> of a reference that could
        /// not be resolved, or a list of them for a multivalued property
        /// </summary>
        public object OldValue { get; set; }

        /// <summary>
        /// Gets or sets the value in the new model, see <see cref="OldValue"/>
        /// </summary>
        public object NewValue { get; set; }
    }
}
