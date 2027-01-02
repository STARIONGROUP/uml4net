// -------------------------------------------------------------------------------------------------
// <copyright file="MultiplicityElementExtensions.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Comparison.Comparers
{
    using System.Globalization;

    using uml4net.CommonStructure;
    using uml4net.Extensions;

    /// <summary>
    /// Extension methods for <see cref="IMultiplicityElement"/>
    /// </summary>
    internal static class MultiplicityElementExtensions
    {
        /// <summary>
        /// Queries the effective upper bound, for which the <c>-1</c> that some tools write for an unlimited upper bound is
        /// the same as <c>*</c>
        /// </summary>
        /// <param name="multiplicityElement">
        /// The subject <see cref="IMultiplicityElement"/>
        /// </param>
        /// <returns>
        /// The number, or <c>*</c> when the upper bound is unlimited
        /// </returns>
        internal static string QueryEffectiveUpper(this IMultiplicityElement multiplicityElement)
        {
            var upperValue = multiplicityElement.QueryUpperValue();

            return upperValue == int.MaxValue ? "*" : upperValue.ToString(CultureInfo.InvariantCulture);
        }
    }
}
