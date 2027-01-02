// -------------------------------------------------------------------------------------------------
// <copyright file="RootPackageMatchingStrategy.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Matching
{
    using System;
    using System.Linq;

    using uml4net.Packages;

    /// <summary>
    /// The <see cref="IMatchingStrategy"/> that matches the root packages: on the name of their document and their own
    /// name, on their <c>xmi:id</c> and name, on their name, on their <c>xmi:id</c>, and when one
    /// root package is left in both models those are matched as well. Other root elements are left to the other strategies
    /// </summary>
    public class RootPackageMatchingStrategy : IMatchingStrategy
    {
        /// <summary>
        /// Gets the name of the strategy, which is recorded with every match that it makes
        /// </summary>
        public string Name => "root package";

        /// <summary>
        /// Gets a value indicating whether the matches of the strategy are guesses
        /// </summary>
        public bool IsLikely => false;

        /// <summary>
        /// Matches the root packages that are not matched yet
        /// </summary>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> in which the matches are recorded
        /// </param>
        public void Match(IMatchingContext matchingContext)
        {
            if (matchingContext == null)
            {
                throw new ArgumentNullException(nameof(matchingContext));
            }

            this.Match(matchingContext, (oldRoot, newRoot) => oldRoot.Element.DocumentName == newRoot.Element.DocumentName && oldRoot.Name == newRoot.Name);
            this.Match(matchingContext, (oldRoot, newRoot) => HasSameIdentifier(oldRoot, newRoot) && oldRoot.Name == newRoot.Name);
            this.Match(matchingContext, (oldRoot, newRoot) => oldRoot.IsNamed && oldRoot.Name == newRoot.Name);
            this.Match(matchingContext, HasSameIdentifier);

            var oldRoots = matchingContext.OldModel.Roots.Where(x => x.Element is IPackage && !matchingContext.TryGetMatchOfOld(x, out _)).ToList();
            var newRoots = matchingContext.NewModel.Roots.Where(x => x.Element is IPackage && !matchingContext.TryGetMatchOfNew(x, out _)).ToList();

            // the first root package is that of the model itself, others are of the documents that it refers to: a library that
            // is no longer used is not the same as one that is used instead
            if (oldRoots.Count == 1 && newRoots.Count == 1 && IsFirstRootPackage(oldRoots[0], matchingContext.OldModel) && IsFirstRootPackage(newRoots[0], matchingContext.NewModel))
            {
                matchingContext.TryMatch(oldRoots[0], newRoots[0], this);
            }
        }

        /// <summary>
        /// Queries whether a root package is the first one of its model
        /// </summary>
        /// <param name="root">
        /// The <see cref="ModelNode"/> of the root package
        /// </param>
        /// <param name="model">
        /// The <see cref="IModelIndex"/> of the model
        /// </param>
        /// <returns>
        /// true when it is the first one
        /// </returns>
        private static bool IsFirstRootPackage(ModelNode root, IModelIndex model)
        {
            return ReferenceEquals(root, model.Roots.First(x => x.Element is IPackage));
        }

        /// <summary>
        /// Queries whether two root packages have the same <c>xmi:id</c>
        /// </summary>
        /// <param name="oldRoot">
        /// The root package in the old model
        /// </param>
        /// <param name="newRoot">
        /// The root package in the new model
        /// </param>
        /// <returns>
        /// true when both have the same <c>xmi:id</c>
        /// </returns>
        private static bool HasSameIdentifier(ModelNode oldRoot, ModelNode newRoot)
        {
            return !string.IsNullOrEmpty(oldRoot.Element.XmiId) && oldRoot.Element.XmiId == newRoot.Element.XmiId;
        }

        /// <summary>
        /// Matches each root package with the first one that satisfies the condition
        /// </summary>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> in which the matches are recorded
        /// </param>
        /// <param name="condition">
        /// The condition
        /// </param>
        private void Match(IMatchingContext matchingContext, Func<ModelNode, ModelNode, bool> condition)
        {
            foreach (var oldRoot in matchingContext.OldModel.Roots.Where(x => x.Element is IPackage && !matchingContext.TryGetMatchOfOld(x, out _)))
            {
                var newRoot = matchingContext.NewModel.Roots.FirstOrDefault(x => x.Element is IPackage && !matchingContext.TryGetMatchOfNew(x, out _) && condition(oldRoot, x));

                if (newRoot != null)
                {
                    matchingContext.TryMatch(oldRoot, newRoot, this);
                }
            }
        }
    }
}
