// -------------------------------------------------------------------------------------------------
// <copyright file="MatchingContext.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Matching
{
    using System;
    using System.Collections.Generic;

    using uml4net.CommonStructure;
    using uml4net.Packages;

    /// <summary>
    /// The purpose of the <see cref="MatchingContext"/> is to record which element of the old model corresponds to which
    /// element of the new model
    /// </summary>
    public class MatchingContext : IMatchingContext
    {
        /// <summary>
        /// Backing field for <see cref="Matches"/>
        /// </summary>
        private readonly List<ElementMatch> matches = [];

        /// <summary>
        /// The matches by node of the old model, each with its position in the <see cref="matches"/>
        /// </summary>
        private readonly Dictionary<ModelNode, int> matchesByOldNode = [];

        /// <summary>
        /// The matches by node of the new model, each with its position in the <see cref="matches"/>
        /// </summary>
        private readonly Dictionary<ModelNode, int> matchesByNewNode = [];

        /// <summary>
        /// The qualified names of the elements that were queried
        /// </summary>
        private readonly Dictionary<IElement, string> qualifiedNames = [];

        /// <summary>
        /// Initializes a new instance of the <see cref="MatchingContext"/> class.
        /// </summary>
        /// <param name="oldModel">
        /// The old model
        /// </param>
        /// <param name="newModel">
        /// The new model
        /// </param>
        public MatchingContext(IModelIndex oldModel, IModelIndex newModel)
        {
            this.OldModel = oldModel ?? throw new ArgumentNullException(nameof(oldModel));
            this.NewModel = newModel ?? throw new ArgumentNullException(nameof(newModel));
        }

        /// <summary>
        /// Gets the old model
        /// </summary>
        public IModelIndex OldModel { get; }

        /// <summary>
        /// Gets the new model
        /// </summary>
        public IModelIndex NewModel { get; }

        /// <summary>
        /// Gets the matches, in the order in which they were made
        /// </summary>
        public IReadOnlyList<ElementMatch> Matches => this.matches;

        /// <summary>
        /// Tries to match two elements. An element is matched once, and both elements need to have the same metaclass; a
        /// root <c>Package</c> and a root <c>Model</c> can be matched as well
        /// </summary>
        /// <param name="oldNode">
        /// The <see cref="ModelNode"/> in the old model
        /// </param>
        /// <param name="newNode">
        /// The <see cref="ModelNode"/> in the new model
        /// </param>
        /// <param name="strategy">
        /// The <see cref="IMatchingStrategy"/> that makes the match
        /// </param>
        /// <returns>
        /// true when the elements are matched
        /// </returns>
        public bool TryMatch(ModelNode oldNode, ModelNode newNode, IMatchingStrategy strategy)
        {
            if (oldNode == null)
            {
                throw new ArgumentNullException(nameof(oldNode));
            }

            if (newNode == null)
            {
                throw new ArgumentNullException(nameof(newNode));
            }

            if (strategy == null)
            {
                throw new ArgumentNullException(nameof(strategy));
            }

            if (this.matchesByOldNode.ContainsKey(oldNode) || this.matchesByNewNode.ContainsKey(newNode))
            {
                return false;
            }

            if (oldNode.Metaclass != newNode.Metaclass && !(IsPackageOrModelRoot(oldNode) && IsPackageOrModelRoot(newNode)))
            {
                return false;
            }

            this.matchesByOldNode.Add(oldNode, this.matches.Count);
            this.matchesByNewNode.Add(newNode, this.matches.Count);
            this.matches.Add(new ElementMatch(oldNode, newNode, strategy.Name, strategy.IsLikely));

            return true;
        }

        /// <summary>
        /// Tries to get the <see cref="ElementMatch"/> of an element of the old model
        /// </summary>
        /// <param name="oldNode">
        /// The <see cref="ModelNode"/>, may be null
        /// </param>
        /// <param name="match">
        /// The <see cref="ElementMatch"/> when the element is matched
        /// </param>
        /// <returns>
        /// true when the element is matched
        /// </returns>
        public bool TryGetMatchOfOld(ModelNode oldNode, out ElementMatch match)
        {
            match = oldNode != null && this.matchesByOldNode.TryGetValue(oldNode, out var position) ? this.matches[position] : null;

            return match != null;
        }

        /// <summary>
        /// Tries to get the <see cref="ElementMatch"/> of an element of the new model
        /// </summary>
        /// <param name="newNode">
        /// The <see cref="ModelNode"/>, may be null
        /// </param>
        /// <param name="match">
        /// The <see cref="ElementMatch"/> when the element is matched
        /// </param>
        /// <returns>
        /// true when the element is matched
        /// </returns>
        public bool TryGetMatchOfNew(ModelNode newNode, out ElementMatch match)
        {
            match = newNode != null && this.matchesByNewNode.TryGetValue(newNode, out var position) ? this.matches[position] : null;

            return match != null;
        }

        /// <summary>
        /// Queries whether an element that the old model refers to and one that the new model refers to are the same:
        /// two elements of the models are when they are matched, elements of other documents when they have the same
        /// metaclass and qualified name
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="IElement"/> that the old model refers to
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IElement"/> that the new model refers to
        /// </param>
        /// <returns>
        /// true when the elements are the same
        /// </returns>
        public bool AreEquivalent(IElement oldElement, IElement newElement)
        {
            if (oldElement == null || newElement == null)
            {
                return oldElement == null && newElement == null;
            }

            var isInOldModel = this.OldModel.TryGetNode(oldElement, out var oldNode);
            var isInNewModel = this.NewModel.TryGetNode(newElement, out var newNode);

            if (isInOldModel && isInNewModel)
            {
                return this.TryGetMatchOfOld(oldNode, out var match) && ReferenceEquals(match.NewNode, newNode);
            }

            return oldElement.GetType() == newElement.GetType() && this.QueryQualifiedName(oldElement) == this.QueryQualifiedName(newElement);
        }

        /// <summary>
        /// Queries a text that identifies an element in both models: the same text is returned for both elements of a match
        /// </summary>
        /// <param name="model">
        /// The <see cref="IModelIndex"/> of the model that refers to the element
        /// </param>
        /// <param name="element">
        /// The <see cref="IElement"/>, may be null
        /// </param>
        /// <returns>
        /// The text, empty for null
        /// </returns>
        public string QueryIdentity(IModelIndex model, IElement element)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            if (element == null)
            {
                return string.Empty;
            }

            if (model.TryGetNode(element, out var node))
            {
                var matchesByNode = ReferenceEquals(model, this.OldModel) ? this.matchesByOldNode : this.matchesByNewNode;

                if (matchesByNode.TryGetValue(node, out var position))
                {
                    return $"#{position}";
                }

                if (node.Owner != null)
                {
                    return $"{this.QueryIdentity(model, node.Owner.Element)}::{(node.IsNamed ? node.Name : string.Empty)}<{node.Metaclass}>";
                }
            }

            return $"{element.GetType().Name} {this.QueryQualifiedName(element)}";
        }

        /// <summary>
        /// Queries whether the node is a root that is a <c>Package</c> or a <c>Model</c>. OMG published the KerML and SysML
        /// metamodels with a root package first and with a root model later
        /// </summary>
        /// <param name="node">
        /// The subject <see cref="ModelNode"/>
        /// </param>
        /// <returns>
        /// true for a root <c>Package</c> or <c>Model</c>
        /// </returns>
        private static bool IsPackageOrModelRoot(ModelNode node)
        {
            return node.Owner == null && node.Element is IPackage and not IProfile;
        }

        /// <summary>
        /// Queries the qualified name of an element, in which the metaclass takes the place of a name that is missing
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IElement"/>
        /// </param>
        /// <returns>
        /// The qualified name
        /// </returns>
        private string QueryQualifiedName(IElement element)
        {
            if (!this.qualifiedNames.TryGetValue(element, out var qualifiedName))
            {
                var name = (element as INamedElement)?.Name;

                qualifiedName = string.IsNullOrEmpty(name) ? $"<{element.GetType().Name}>" : name;

                if (element.Possessor != null)
                {
                    qualifiedName = $"{this.QueryQualifiedName(element.Possessor)}::{qualifiedName}";
                }

                this.qualifiedNames.Add(element, qualifiedName);
            }

            return qualifiedName;
        }
    }
}
