// -------------------------------------------------------------------------------------------------
// <copyright file="IUmlComparerScope.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison
{
    using System;

    /// <summary>
    /// Represents a scope for managing the lifecycle of services used during the comparison of two models.
    /// </summary>
    public interface IUmlComparerScope : IDisposable;
}
