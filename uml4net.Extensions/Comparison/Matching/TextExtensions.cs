// -------------------------------------------------------------------------------------------------
// <copyright file="TextExtensions.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Matching
{
    /// <summary>
    /// Extension methods for <see cref="string"/>
    /// </summary>
    internal static class TextExtensions
    {
        /// <summary>
        /// Queries the content of a text, on which it is compared: a text that is missing is equal to one that is empty, and
        /// the kind of line ending is left out, since reading and writing XML may replace one by the other
        /// </summary>
        /// <param name="text">
        /// The text, may be null
        /// </param>
        /// <returns>
        /// The content
        /// </returns>
        internal static string QueryContent(this string text)
        {
            return string.IsNullOrEmpty(text) ? string.Empty : text.Replace("\r\n", "\n").Replace('\r', '\n');
        }
    }
}
