// -------------------------------------------------------------------------------------------------
// <copyright file="ModelChangeKind.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison
{
    /// <summary>
    /// The kinds of <see cref="ModelChange"/>
    /// </summary>
    public enum ModelChangeKind
    {
        /// <summary>
        /// The element, stereotype application or tagged value exists only in the new model
        /// </summary>
        Added,

        /// <summary>
        /// The element, stereotype application or tagged value exists only in the old model
        /// </summary>
        Removed,

        /// <summary>
        /// The same element has another name
        /// </summary>
        Renamed,

        /// <summary>
        /// The same element has another owner
        /// </summary>
        Moved,

        /// <summary>
        /// A property has another value
        /// </summary>
        Changed,

        /// <summary>
        /// An ordered property holds the same values in another order
        /// </summary>
        Reordered
    }
}
