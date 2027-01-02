// -------------------------------------------------------------------------------------------------
// <copyright file="IUmlComparer.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison
{
    using System;
    using System.Collections.Generic;

    using uml4net.CommonStructure;
    using uml4net.Packages;

    /// <summary>
    /// The purpose of the <see cref="IUmlComparer"/> is to compare two UML models on their content
    /// </summary>
    public interface IUmlComparer : IDisposable
    {
        /// <summary>
        /// Compares two versions of a model that has one root package
        /// </summary>
        /// <param name="oldPackage">
        /// The root package of the old model
        /// </param>
        /// <param name="newPackage">
        /// The root package of the new model
        /// </param>
        /// <returns>
        /// The <see cref="ComparisonResult"/>
        /// </returns>
        ComparisonResult Compare(IPackage oldPackage, IPackage newPackage);

        /// <summary>
        /// Compares two versions of a model, which may have several root elements
        /// </summary>
        /// <param name="oldElements">
        /// The root elements of the old model
        /// </param>
        /// <param name="newElements">
        /// The root elements of the new model
        /// </param>
        /// <returns>
        /// The <see cref="ComparisonResult"/>
        /// </returns>
        ComparisonResult Compare(IEnumerable<IElement> oldElements, IEnumerable<IElement> newElements);
    }
}
