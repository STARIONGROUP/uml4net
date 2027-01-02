// -------------------------------------------------------------------------------------------------
// <copyright file="InvalidComparisonSettingsException.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Settings
{
    using System;

    /// <summary>
    /// The exception that is thrown when the <see cref="IUmlComparerSettings"/> restrict the comparison to a package or a
    /// metaclass that does not exist
    /// </summary>
    public class InvalidComparisonSettingsException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidComparisonSettingsException"/> class.
        /// </summary>
        /// <param name="message">
        /// The message that names the value that is not valid
        /// </param>
        public InvalidComparisonSettingsException(string message)
            : base(message)
        {
        }
    }
}
