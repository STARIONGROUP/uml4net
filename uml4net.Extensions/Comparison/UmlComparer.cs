// -------------------------------------------------------------------------------------------------
// <copyright file="UmlComparer.cs" company="Starion Group S.A.">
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
    using System.Linq;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    using uml4net.CommonStructure;
    using uml4net.Extensions.Comparison.Comparers;
    using uml4net.Extensions.Comparison.Matching;
    using uml4net.Extensions.Comparison.Settings;
    using uml4net.Packages;

    /// <summary>
    /// The purpose of the <see cref="UmlComparer"/> is to compare two UML models on their content. The models are not
    /// modified
    /// </summary>
    public class UmlComparer : IUmlComparer
    {
        /// <summary>
        /// The name of the metaclass whose comparer is used when a root <c>Package</c> is matched with a root <c>Model</c>
        /// </summary>
        private const string PackageMetaclass = "Package";

        /// <summary>
        /// The (injected) <see cref="IElementMatcher"/> used to pair the elements of both models
        /// </summary>
        private readonly IElementMatcher elementMatcher;

        /// <summary>
        /// The (injected) <see cref="IElementComparerFacade"/> used to compare the properties of the elements
        /// </summary>
        private readonly IElementComparerFacade elementComparerFacade;

        /// <summary>
        /// The (injected) <see cref="IStereoTypeApplicationComparer"/> used to compare the applied stereotypes
        /// </summary>
        private readonly IStereoTypeApplicationComparer stereoTypeApplicationComparer;

        /// <summary>
        /// The (injected) <see cref="IUmlComparerSettings"/>
        /// </summary>
        private readonly IUmlComparerSettings settings;

        /// <summary>
        /// The (injected) <see cref="IUmlComparerScope"/>, disposed with this comparer
        /// </summary>
        private readonly IUmlComparerScope scope;

        /// <summary>
        /// The (injected) logger
        /// </summary>
        private readonly ILogger<UmlComparer> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="UmlComparer"/> class.
        /// </summary>
        /// <param name="elementMatcher">
        /// The (injected) <see cref="IElementMatcher"/> used to pair the elements of both models
        /// </param>
        /// <param name="elementComparerFacade">
        /// The (injected) <see cref="IElementComparerFacade"/> used to compare the properties of the elements
        /// </param>
        /// <param name="stereoTypeApplicationComparer">
        /// The (injected) <see cref="IStereoTypeApplicationComparer"/> used to compare the applied stereotypes
        /// </param>
        /// <param name="settings">
        /// The (injected) <see cref="IUmlComparerSettings"/>
        /// </param>
        /// <param name="scope">
        /// The (injected) <see cref="IUmlComparerScope"/>, disposed with this comparer
        /// </param>
        /// <param name="loggerFactory">
        /// The (injected) <see cref="ILoggerFactory"/> used to set up logging
        /// </param>
        public UmlComparer(IElementMatcher elementMatcher, IElementComparerFacade elementComparerFacade, IStereoTypeApplicationComparer stereoTypeApplicationComparer, IUmlComparerSettings settings, IUmlComparerScope scope = null, ILoggerFactory loggerFactory = null)
        {
            this.elementMatcher = elementMatcher ?? throw new ArgumentNullException(nameof(elementMatcher));
            this.elementComparerFacade = elementComparerFacade ?? throw new ArgumentNullException(nameof(elementComparerFacade));
            this.stereoTypeApplicationComparer = stereoTypeApplicationComparer ?? throw new ArgumentNullException(nameof(stereoTypeApplicationComparer));
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
            this.scope = scope;
            this.logger = loggerFactory == null ? NullLogger<UmlComparer>.Instance : loggerFactory.CreateLogger<UmlComparer>();
        }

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
        public ComparisonResult Compare(IPackage oldPackage, IPackage newPackage)
        {
            if (oldPackage == null)
            {
                throw new ArgumentNullException(nameof(oldPackage));
            }

            if (newPackage == null)
            {
                throw new ArgumentNullException(nameof(newPackage));
            }

            return this.Compare(new IElement[] { oldPackage }, new IElement[] { newPackage });
        }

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
        public ComparisonResult Compare(IEnumerable<IElement> oldElements, IEnumerable<IElement> newElements)
        {
            if (oldElements == null)
            {
                throw new ArgumentNullException(nameof(oldElements));
            }

            if (newElements == null)
            {
                throw new ArgumentNullException(nameof(newElements));
            }

            var oldModel = new ModelIndex(oldElements, this.elementComparerFacade);
            var newModel = new ModelIndex(newElements, this.elementComparerFacade);

            var matchingContext = this.elementMatcher.Match(oldModel, newModel);

            var comparisonScope = new ComparisonScope(this.settings, matchingContext, this.elementComparerFacade.Metaclasses);

            var changes = new List<ModelChange>();
            var undeterminedReferences = new List<UndeterminedReference>();
            var stereotypesComparedAsText = new SortedSet<string>(StringComparer.Ordinal);

            // the elements of which it is not known whether they were added or removed
            var undeterminedNodes = new HashSet<ModelNode>();

            foreach (var newNode in newModel.Nodes)
            {
                if (!matchingContext.TryGetMatchOfNew(newNode, out var match))
                {
                    if (undeterminedNodes.Contains(newNode) || undeterminedNodes.Contains(newNode.Owner))
                    {
                        undeterminedNodes.Add(newNode);
                    }
                    else if (comparisonScope.IsTopmost(newNode, x => !matchingContext.TryGetMatchOfNew(x, out _)))
                    {
                        changes.Add(new ModelChange { Kind = ModelChangeKind.Added, NewElement = newNode.Element, IsDocumentation = newNode.IsDocumentation });
                    }

                    continue;
                }

                var undeterminedContent = QueryUndeterminedContent(match, matchingContext).ToList();
                undeterminedNodes.UnionWith(undeterminedContent.Select(x => x.Node));

                if (comparisonScope.Contains(match.OldNode) || comparisonScope.Contains(newNode))
                {
                    this.CompareElements(match, matchingContext, changes, undeterminedReferences, stereotypesComparedAsText);
                }
                else
                {
                    // the owner is not compared, but it contains elements whose changes are reported
                    undeterminedReferences.AddRange(undeterminedContent.Where(x => ContainsAny(comparisonScope, x.Node)).Select(x => x.Reference));
                }

                changes.AddRange(QueryRemovedElements(match.OldNode.Children.Where(x => !undeterminedNodes.Contains(x)), matchingContext, comparisonScope));
            }

            changes.AddRange(QueryRemovedElements(oldModel.Roots, matchingContext, comparisonScope));

            this.logger.LogDebug("Compared {OldCount} elements with {NewCount} elements: {MatchCount} matches and {ChangeCount} changes",
                oldModel.Nodes.Count, newModel.Nodes.Count, matchingContext.Matches.Count, changes.Count);

            return new ComparisonResult
            {
                Changes = changes,
                Matches = matchingContext.Matches,
                UndeterminedReferences = undeterminedReferences,
                StereotypesComparedAsText = stereotypesComparedAsText.ToList()
            };
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        /// <param name="disposing">
        /// A value indicating whether this class is being disposed of
        /// </param>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.scope?.Dispose();
            }
        }

        /// <summary>
        /// Queries the contained elements that only one of two matched elements has, while the other one has a reference that
        /// is not resolved and that may be to that element
        /// </summary>
        /// <param name="match">
        /// The <see cref="ElementMatch"/> of the owners
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> that holds the matches
        /// </param>
        /// <returns>
        /// The elements, each with the reference that could not be compared
        /// </returns>
        private static IEnumerable<(ModelNode Node, UndeterminedReference Reference)> QueryUndeterminedContent(ElementMatch match, IMatchingContext matchingContext)
        {
            foreach (var oldNode in match.OldNode.Children.Where(x => !matchingContext.TryGetMatchOfOld(x, out _)))
            {
                foreach (var property in oldNode.ContainingProperties)
                {
                    var references = oldNode.QueryPossibleReferences(match.NewNode, property.Name);

                    if (references.Count > 0)
                    {
                        yield return (oldNode, CreateUndeterminedReference(match, property, [oldNode.Element], references));
                    }
                }
            }

            foreach (var newNode in match.NewNode.Children.Where(x => !matchingContext.TryGetMatchOfNew(x, out _)))
            {
                foreach (var property in newNode.ContainingProperties)
                {
                    var references = newNode.QueryPossibleReferences(match.OldNode, property.Name);

                    if (references.Count > 0)
                    {
                        yield return (newNode, CreateUndeterminedReference(match, property, references, [newNode.Element]));
                    }
                }
            }
        }

        /// <summary>
        /// Creates an <see cref="UndeterminedReference"/> of two matched elements
        /// </summary>
        /// <param name="match">The <see cref="ElementMatch"/></param>
        /// <param name="property">The <see cref="CompositeProperty"/></param>
        /// <param name="oldValues">The values in the old model, at least one</param>
        /// <param name="newValues">The values in the new model, at least one</param>
        /// <returns>
        /// The <see cref="UndeterminedReference"/>
        /// </returns>
        private static UndeterminedReference CreateUndeterminedReference(ElementMatch match, CompositeProperty property, IReadOnlyList<object> oldValues, IReadOnlyList<object> newValues)
        {
            return new UndeterminedReference
            {
                OldElement = match.OldElement,
                NewElement = match.NewElement,
                PropertyName = property.Name,
                OldValue = property.IsSingleValued ? oldValues[0] : oldValues,
                NewValue = property.IsSingleValued ? newValues[0] : newValues
            };
        }

        /// <summary>
        /// Queries whether the changes of an element, or of an element that it contains, are reported
        /// </summary>
        /// <param name="comparisonScope">
        /// The <see cref="ComparisonScope"/>
        /// </param>
        /// <param name="node">
        /// The <see cref="ModelNode"/> of the element
        /// </param>
        /// <returns>
        /// true when there is such an element
        /// </returns>
        private static bool ContainsAny(ComparisonScope comparisonScope, ModelNode node)
        {
            return comparisonScope.Contains(node) || node.Children.Any(x => ContainsAny(comparisonScope, x));
        }

        /// <summary>
        /// Queries the changes for the elements that were removed, one for an element and all that it contains
        /// </summary>
        /// <param name="oldNodes">
        /// The elements of the old model, those that are matched are skipped
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> that holds the matches
        /// </param>
        /// <param name="comparisonScope">
        /// The <see cref="ComparisonScope"/>
        /// </param>
        /// <returns>
        /// The changes
        /// </returns>
        private static IEnumerable<ModelChange> QueryRemovedElements(IEnumerable<ModelNode> oldNodes, IMatchingContext matchingContext, ComparisonScope comparisonScope)
        {
            foreach (var oldNode in oldNodes.Where(x => !matchingContext.TryGetMatchOfOld(x, out _)))
            {
                if (comparisonScope.Contains(oldNode))
                {
                    yield return new ModelChange { Kind = ModelChangeKind.Removed, OldElement = oldNode.Element, IsDocumentation = oldNode.IsDocumentation };
                    continue;
                }

                foreach (var change in QueryRemovedElements(oldNode.Children, matchingContext, comparisonScope))
                {
                    yield return change;
                }
            }
        }

        /// <summary>
        /// Compares two elements that are matched
        /// </summary>
        /// <param name="match">
        /// The <see cref="ElementMatch"/>
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> that holds the matches
        /// </param>
        /// <param name="changes">
        /// The list to which the changes are added
        /// </param>
        /// <param name="undeterminedReferences">
        /// The list to which the references that could not be compared are added
        /// </param>
        /// <param name="stereotypesComparedAsText">
        /// The set to which the names of the stereotypes that are compared as text are added
        /// </param>
        private void CompareElements(ElementMatch match, IMatchingContext matchingContext, List<ModelChange> changes, List<UndeterminedReference> undeterminedReferences, ISet<string> stereotypesComparedAsText)
        {
            var oldNode = match.OldNode;
            var newNode = match.NewNode;

            if (oldNode.Metaclass != newNode.Metaclass)
            {
                changes.Add(CreateChange(ModelChangeKind.Changed, match, "metaclass", oldNode.Metaclass, newNode.Metaclass));
            }

            if (HaveDifferentOwners(oldNode, newNode, matchingContext))
            {
                changes.Add(CreateChange(ModelChangeKind.Moved, match, "owner", oldNode.Owner?.Element, newNode.Owner?.Element));
            }

            var propertyComparisonContext = new PropertyComparisonContext(match, matchingContext, this.settings.IncludeDerivedProperties);

            this.elementComparerFacade.Compare(oldNode.Metaclass == newNode.Metaclass ? newNode.Metaclass : PackageMetaclass, oldNode.Element, newNode.Element, propertyComparisonContext);
            propertyComparisonContext.Complete();

            changes.AddRange(propertyComparisonContext.Changes);
            undeterminedReferences.AddRange(propertyComparisonContext.UndeterminedReferences);

            if (this.settings.IncludeStereotypes)
            {
                changes.AddRange(this.stereoTypeApplicationComparer.Compare(match, matchingContext, stereotypesComparedAsText));
            }
        }

        /// <summary>
        /// Queries whether the owners of two matched elements are not each other's counterpart
        /// </summary>
        /// <param name="oldNode">
        /// The <see cref="ModelNode"/> in the old model
        /// </param>
        /// <param name="newNode">
        /// The <see cref="ModelNode"/> in the new model
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> that holds the matches
        /// </param>
        /// <returns>
        /// true when the element was moved
        /// </returns>
        private static bool HaveDifferentOwners(ModelNode oldNode, ModelNode newNode, IMatchingContext matchingContext)
        {
            if (oldNode.Owner == null || newNode.Owner == null)
            {
                return oldNode.Owner != null || newNode.Owner != null;
            }

            return !matchingContext.TryGetMatchOfOld(oldNode.Owner, out var ownerMatch) || !ReferenceEquals(ownerMatch.NewNode, newNode.Owner);
        }

        /// <summary>
        /// Creates a <see cref="ModelChange"/> of two matched elements
        /// </summary>
        /// <param name="kind">The kind of change</param>
        /// <param name="match">The <see cref="ElementMatch"/></param>
        /// <param name="propertyName">The name of the property</param>
        /// <param name="oldValue">The value in the old model</param>
        /// <param name="newValue">The value in the new model</param>
        /// <returns>
        /// The <see cref="ModelChange"/>
        /// </returns>
        private static ModelChange CreateChange(ModelChangeKind kind, ElementMatch match, string propertyName, object oldValue, object newValue)
        {
            return new ModelChange
            {
                Kind = kind,
                OldElement = match.OldElement,
                NewElement = match.NewElement,
                Match = match,
                PropertyName = propertyName,
                OldValue = oldValue,
                NewValue = newValue,
                IsDocumentation = match.NewNode.IsDocumentation
            };
        }
    }
}
