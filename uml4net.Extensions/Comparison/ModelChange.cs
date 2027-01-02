// -------------------------------------------------------------------------------------------------
// <copyright file="ModelChange.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison
{
    using uml4net.CommonStructure;
    using uml4net.Extensions.Comparison.Matching;
    using uml4net.Profiling;

    /// <summary>
    /// A difference between two models
    /// </summary>
    public class ModelChange
    {
        /// <summary>
        /// Gets or sets the kind of change
        /// </summary>
        public ModelChangeKind Kind { get; set; }

        /// <summary>
        /// Gets or sets the changed element in the old model, null when it was added
        /// </summary>
        public IElement OldElement { get; set; }

        /// <summary>
        /// Gets or sets the changed element in the new model, null when it was removed
        /// </summary>
        public IElement NewElement { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="ElementMatch"/> that paired the <see cref="OldElement"/> and the
        /// <see cref="NewElement"/>, null when the element was added or removed
        /// </summary>
        public ElementMatch Match { get; set; }

        /// <summary>
        /// Gets or sets the name of the property that changed, or the name of the tagged value when
        /// <see cref="StereotypeName"/> is set; null when a whole element or stereotype application was added or removed
        /// </summary>
        public string PropertyName { get; set; }

        /// <summary>
        /// Gets or sets the value in the old model: a value or an <see cref="IElement"/>, or a list of them for a multivalued
        /// property. A reference that could not be resolved is represented by its <c>href</c>. A tagged value can also refer to
        /// another <see cref="StereoTypeApplication"/>
        /// </summary>
        public object OldValue { get; set; }

        /// <summary>
        /// Gets or sets the value in the new model, see <see cref="OldValue"/>
        /// </summary>
        public object NewValue { get; set; }

        /// <summary>
        /// Gets or sets the name of the stereotype, such as <c>StandardProfile::Trace</c>, when the change is one of a
        /// stereotype application or of a tagged value; null otherwise
        /// </summary>
        public string StereotypeName { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="StereoTypeApplication"/> in the old model, when the change is one of a stereotype
        /// application or of a tagged value
        /// </summary>
        public StereoTypeApplication OldStereoTypeApplication { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="StereoTypeApplication"/> in the new model, when the change is one of a stereotype
        /// application or of a tagged value
        /// </summary>
        public StereoTypeApplication NewStereoTypeApplication { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the change is one of documentation: of an owned comment
        /// </summary>
        public bool IsDocumentation { get; set; }

        /// <summary>
        /// Gets the changed element: the <see cref="NewElement"/>, or the <see cref="OldElement"/> when it was removed
        /// </summary>
        public IElement Element => this.NewElement ?? this.OldElement;
    }
}
