// -------------------------------------------------------------------------------------------------
// <copyright file="IModelIndex.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Matching
{
    using System.Collections.Generic;

    using uml4net.CommonStructure;
    using uml4net.Profiling;

    /// <summary>
    /// The purpose of the <see cref="IModelIndex"/> is to provide access to all the elements of a model that is compared
    /// </summary>
    public interface IModelIndex
    {
        /// <summary>
        /// Gets the nodes of the root packages
        /// </summary>
        IReadOnlyList<ModelNode> Roots { get; }

        /// <summary>
        /// Gets the nodes of all elements, an owner always comes before the elements that it contains
        /// </summary>
        IReadOnlyList<ModelNode> Nodes { get; }

        /// <summary>
        /// Tries to get the <see cref="ModelNode"/> of an element
        /// </summary>
        /// <param name="element">
        /// The <see cref="IXmiElement"/>, may be null
        /// </param>
        /// <param name="node">
        /// The <see cref="ModelNode"/> when the element is part of the model
        /// </param>
        /// <returns>
        /// true when the element is part of the model
        /// </returns>
        bool TryGetNode(IXmiElement element, out ModelNode node);

        /// <summary>
        /// Queries the elements that refer to the <paramref name="element"/> through the opposite of a property. The links
        /// of a bidirectional association may be present at one of its ends only, depending on how the model was made
        /// </summary>
        /// <param name="element">
        /// The referenced <see cref="IElement"/>
        /// </param>
        /// <param name="propertyName">
        /// The name of the property of the <paramref name="element"/>, such as <c>memberEnd</c>
        /// </param>
        /// <returns>
        /// The referring elements
        /// </returns>
        IReadOnlyList<IElement> QueryOppositeReferences(IElement element, string propertyName);

        /// <summary>
        /// Tries to get the stereotype application with an identifier, of those that extend an element of the model
        /// </summary>
        /// <param name="identifier">
        /// The name of the document and the <c>xmi:id</c>, separated by a <c>#</c>
        /// </param>
        /// <param name="stereoTypeApplication">
        /// The <see cref="StereoTypeApplication"/> when there is one with the <paramref name="identifier"/>
        /// </param>
        /// <returns>
        /// true when the stereotype application is part of the model
        /// </returns>
        bool TryGetStereoTypeApplication(string identifier, out StereoTypeApplication stereoTypeApplication);
    }
}
