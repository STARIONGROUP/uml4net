// -------------------------------------------------------------------------------------------------
// <copyright file="StereoTypeApplicationComparer.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Comparers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using uml4net.CommonStructure;
    using uml4net.Extensions.Comparison.Matching;
    using uml4net.Packages;
    using uml4net.Profiling;

    /// <summary>
    /// The purpose of the <see cref="StereoTypeApplicationComparer"/> is to compare the stereotypes that are applied to two
    /// matched elements, and their tagged values. A <see cref="StereoTypeApplication"/> is not a UML element, so there is no
    /// generated comparer for it
    /// </summary>
    public class StereoTypeApplicationComparer : IStereoTypeApplicationComparer
    {
        /// <summary>
        /// Compares the stereotype applications of two matched elements
        /// </summary>
        /// <param name="match">
        /// The <see cref="ElementMatch"/> of the elements that are extended
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> used to compare the elements that the tagged values refer to
        /// </param>
        /// <param name="stereotypesComparedAsText">
        /// The names of the stereotypes whose tagged values are compared as text are added to this set
        /// </param>
        /// <returns>
        /// The changes, which are reported on the elements that are extended
        /// </returns>
        public IReadOnlyList<ModelChange> Compare(ElementMatch match, IMatchingContext matchingContext, ISet<string> stereotypesComparedAsText)
        {
            if (match == null)
            {
                throw new ArgumentNullException(nameof(match));
            }

            if (matchingContext == null)
            {
                throw new ArgumentNullException(nameof(matchingContext));
            }

            if (stereotypesComparedAsText == null)
            {
                throw new ArgumentNullException(nameof(stereotypesComparedAsText));
            }

            var changes = new List<ModelChange>();

            var oldApplications = match.OldElement.QueryStereoTypeApplications().ToList();
            var newApplications = match.NewElement.QueryStereoTypeApplications().ToList();

            foreach (var (oldApplication, newApplication) in PairApplications(oldApplications, newApplications))
            {
                if (oldApplication.Stereotype == null || newApplication.Stereotype == null)
                {
                    stereotypesComparedAsText.Add(QueryName(newApplication));
                }

                changes.AddRange(CompareTaggedValues(match, oldApplication, newApplication, matchingContext));
            }

            changes.AddRange(oldApplications.Select(x => CreateChange(ModelChangeKind.Removed, match, x, null)));
            changes.AddRange(newApplications.Select(x => CreateChange(ModelChangeKind.Added, match, null, x)));

            return changes;
        }

        /// <summary>
        /// Pairs the applications of the same stereotype. When an element has the same stereotype more than once, the
        /// applications are paired on their <c>xmi:id</c>, and then on their order
        /// </summary>
        /// <param name="oldApplications">
        /// The applications in the old model, those that are paired are removed from the list
        /// </param>
        /// <param name="newApplications">
        /// The applications in the new model, those that are paired are removed from the list
        /// </param>
        /// <returns>
        /// The pairs
        /// </returns>
        private static List<(StereoTypeApplication Old, StereoTypeApplication New)> PairApplications(List<StereoTypeApplication> oldApplications, List<StereoTypeApplication> newApplications)
        {
            var pairs = new List<(StereoTypeApplication Old, StereoTypeApplication New)>();

            void Pair(Func<StereoTypeApplication, StereoTypeApplication, bool> condition)
            {
                foreach (var oldApplication in oldApplications.ToList())
                {
                    var newApplication = newApplications.Find(x => condition(oldApplication, x));

                    if (newApplication != null)
                    {
                        oldApplications.Remove(oldApplication);
                        newApplications.Remove(newApplication);
                        pairs.Add((oldApplication, newApplication));
                    }
                }
            }

            Pair((x, y) => !string.IsNullOrEmpty(x.XmiId) && x.XmiId == y.XmiId && QueryName(x) == QueryName(y));
            Pair((x, y) => QueryName(x) == QueryName(y));

            // without its profile a stereotype is known by the prefix of its XML namespace only, which is not content
            Pair((x, y) => (x.Stereotype == null || y.Stereotype == null) && x.StereoTypeName == y.StereoTypeName);

            return pairs;
        }

        /// <summary>
        /// Compares the tagged values of two applications of the same stereotype
        /// </summary>
        /// <param name="match">
        /// The <see cref="ElementMatch"/> of the elements that are extended
        /// </param>
        /// <param name="oldApplication">
        /// The <see cref="StereoTypeApplication"/> in the old model
        /// </param>
        /// <param name="newApplication">
        /// The <see cref="StereoTypeApplication"/> in the new model
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> used to compare the elements that the tagged values refer to
        /// </param>
        /// <returns>
        /// The changes
        /// </returns>
        private static IEnumerable<ModelChange> CompareTaggedValues(ElementMatch match, StereoTypeApplication oldApplication, StereoTypeApplication newApplication, IMatchingContext matchingContext)
        {
            var oldTaggedValues = oldApplication.TaggedValues.ToLookup(x => x.Property?.Name ?? x.Name);
            var newTaggedValues = newApplication.TaggedValues.ToLookup(x => x.Property?.Name ?? x.Name);

            foreach (var name in oldTaggedValues.Select(x => x.Key).Union(newTaggedValues.Select(x => x.Key)).OrderBy(x => x, StringComparer.Ordinal))
            {
                var change = CreateChange(ModelChangeKind.Changed, match, oldApplication, newApplication);
                change.PropertyName = name;

                // the typed values are compared when both models have them, otherwise the text as it was read
                var isTyped = oldTaggedValues[name].Concat(newTaggedValues[name]).All(HasAllValues);
                var oldValues = QueryValues(oldTaggedValues[name], isTyped, match.OldElement, matchingContext.OldModel);
                var newValues = QueryValues(newTaggedValues[name], isTyped, match.NewElement, matchingContext.NewModel);

                if (oldValues.Count == 0 && newValues.Count == 0)
                {
                    continue;
                }

                change.OldValue = QueryValue(oldValues);
                change.NewValue = QueryValue(newValues);

                if (oldValues.Count == 0)
                {
                    change.Kind = ModelChangeKind.Added;
                }
                else if (newValues.Count == 0)
                {
                    change.Kind = ModelChangeKind.Removed;
                }
                else if (HaveSameValues(oldValues, newValues, matchingContext))
                {
                    var isOrdered = newTaggedValues[name].Any(x => x.Property is { IsOrdered: true });

                    if (!isOrdered || oldValues.Zip(newValues, (x, y) => AreEqual(x, y, matchingContext)).All(x => x))
                    {
                        continue;
                    }

                    change.Kind = ModelChangeKind.Reordered;
                }

                yield return change;
            }
        }

        /// <summary>
        /// Queries whether the text of a tagged value was converted to typed values completely, which needs the profile and
        /// the elements that are referred to
        /// </summary>
        /// <param name="taggedValue">
        /// The <see cref="TaggedValue"/>
        /// </param>
        /// <returns>
        /// true when the typed values can be compared
        /// </returns>
        private static bool HasAllValues(TaggedValue taggedValue)
        {
            var numberOfValues = taggedValue.IsReference
                ? taggedValue.RawValues.Sum(x => x.Split([' '], StringSplitOptions.RemoveEmptyEntries).Length)
                : taggedValue.RawValues.Count;

            return taggedValue.Values.Count > 0 && taggedValue.Values.Count >= numberOfValues;
        }

        /// <summary>
        /// Queries the values of a property of a stereotype application
        /// </summary>
        /// <param name="taggedValues">
        /// The <see cref="TaggedValue"/>s of the property
        /// </param>
        /// <param name="isTyped">
        /// A value indicating whether the typed values are queried, otherwise it is the text as it was read
        /// </param>
        /// <param name="extendedElement">
        /// The <see cref="IElement"/> that is extended, used to resolve identifiers
        /// </param>
        /// <param name="model">
        /// The <see cref="IModelIndex"/> of the model of the element, used to resolve identifiers
        /// </param>
        /// <returns>
        /// The values
        /// </returns>
        private static List<object> QueryValues(IEnumerable<TaggedValue> taggedValues, bool isTyped, IElement extendedElement, IModelIndex model)
        {
            return taggedValues
                .SelectMany(x => isTyped || x.RawValues.Count == 0 ? x.Values : x.RawValues.SelectMany(y => QueryReferredObjects(y, extendedElement, model)))
                .ToList();
        }

        /// <summary>
        /// Queries the elements and the other stereotype applications that the text of a tagged value refers to. Without the
        /// profile it is not known that the text holds a reference, a reference to an application has no typed value, and the same reference has another text when the identifiers of a model were generated again
        /// </summary>
        /// <param name="rawValue">
        /// The text as it was read
        /// </param>
        /// <param name="extendedElement">
        /// The <see cref="IElement"/> that is extended, used to resolve identifiers
        /// </param>
        /// <param name="model">
        /// The <see cref="IModelIndex"/> of the model of the element, used to resolve identifiers
        /// </param>
        /// <returns>
        /// The elements and applications when the text consists of their identifiers only, otherwise the text itself
        /// </returns>
        private static IEnumerable<object> QueryReferredObjects(string rawValue, IElement extendedElement, IModelIndex model)
        {
            var referredObjects = new List<object>();

            foreach (var text in (rawValue ?? string.Empty).Split([' '], StringSplitOptions.RemoveEmptyEntries))
            {
                var identifier = text.IndexOf('#') > 0 ? text : $"{extendedElement.DocumentName}#{text}";

                if (extendedElement.Cache != null && extendedElement.Cache.TryGetValue(identifier, out var element) && element is IElement)
                {
                    referredObjects.Add(element);
                }
                else if (model.TryGetStereoTypeApplication(identifier, out var stereoTypeApplication))
                {
                    referredObjects.Add(stereoTypeApplication);
                }
                else
                {
                    return [rawValue];
                }
            }

            return referredObjects.Count > 0 ? referredObjects : [rawValue];
        }

        /// <summary>
        /// Queries the value that is reported: null, the one value or the list of values
        /// </summary>
        /// <param name="values">
        /// The values
        /// </param>
        /// <returns>
        /// The value
        /// </returns>
        private static object QueryValue(List<object> values)
        {
            return values.Count > 1 ? values : values.FirstOrDefault();
        }

        /// <summary>
        /// Queries whether two lists hold the same values, in any order
        /// </summary>
        /// <param name="oldValues">
        /// The values in the old model
        /// </param>
        /// <param name="newValues">
        /// The values in the new model
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> used to compare elements
        /// </param>
        /// <returns>
        /// true when the values are the same
        /// </returns>
        private static bool HaveSameValues(List<object> oldValues, List<object> newValues, IMatchingContext matchingContext)
        {
            var remainingValues = newValues.ToList();

            foreach (var oldValue in oldValues)
            {
                var index = remainingValues.FindIndex(x => AreEqual(oldValue, x, matchingContext));

                if (index < 0)
                {
                    return false;
                }

                remainingValues.RemoveAt(index);
            }

            return remainingValues.Count == 0;
        }

        /// <summary>
        /// Queries whether two values are equal; a reference to an element or to a stereotype application follows the matches
        /// </summary>
        /// <param name="oldValue">
        /// The value in the old model
        /// </param>
        /// <param name="newValue">
        /// The value in the new model
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> used to compare elements
        /// </param>
        /// <returns>
        /// true when the values are equal
        /// </returns>
        private static bool AreEqual(object oldValue, object newValue, IMatchingContext matchingContext)
        {
            return (oldValue, newValue) switch
            {
                (IElement oldElement, IElement newElement) => matchingContext.AreEquivalent(oldElement, newElement),
                (StereoTypeApplication oldApplication, StereoTypeApplication newApplication) => AreEquivalent(oldApplication, newApplication, matchingContext),
                (string oldText, string newText) => oldText.QueryContent() == newText.QueryContent(),
                _ => Equals(oldValue, newValue)
            };
        }

        /// <summary>
        /// Queries whether two stereotype applications are the same: they are when the elements that they extend are, and when
        /// they are compared with each other
        /// </summary>
        /// <param name="oldApplication">
        /// The <see cref="StereoTypeApplication"/> in the old model
        /// </param>
        /// <param name="newApplication">
        /// The <see cref="StereoTypeApplication"/> in the new model
        /// </param>
        /// <param name="matchingContext">
        /// The <see cref="IMatchingContext"/> used to compare the extended elements
        /// </param>
        /// <returns>
        /// true when the applications are the same
        /// </returns>
        private static bool AreEquivalent(StereoTypeApplication oldApplication, StereoTypeApplication newApplication, IMatchingContext matchingContext)
        {
            return matchingContext.AreEquivalent(oldApplication.ExtendedElement as IElement, newApplication.ExtendedElement as IElement)
                   && PairApplications(oldApplication.ExtendedElement.QueryStereoTypeApplications().ToList(), newApplication.ExtendedElement.QueryStereoTypeApplications().ToList())
                       .Contains((oldApplication, newApplication));
        }

        /// <summary>
        /// Queries the name of the stereotype of an application, which includes that of its profile
        /// </summary>
        /// <param name="application">
        /// The <see cref="StereoTypeApplication"/>
        /// </param>
        /// <returns>
        /// The name, such as <c>StandardProfile::Trace</c>
        /// </returns>
        private static string QueryName(StereoTypeApplication application)
        {
            if (application.Stereotype == null)
            {
                return $"{application.ProfileName}::{application.StereoTypeName}";
            }

            var owner = application.Stereotype.Possessor;

            while (owner != null && owner is not IProfile)
            {
                owner = owner.Possessor;
            }

            return $"{(owner as IProfile)?.Name ?? application.ProfileName}::{application.Stereotype.Name}";
        }

        /// <summary>
        /// Creates a <see cref="ModelChange"/> of a stereotype application
        /// </summary>
        /// <param name="kind">
        /// The kind of change
        /// </param>
        /// <param name="match">
        /// The <see cref="ElementMatch"/> of the elements that are extended
        /// </param>
        /// <param name="oldApplication">
        /// The <see cref="StereoTypeApplication"/> in the old model, null when it was added
        /// </param>
        /// <param name="newApplication">
        /// The <see cref="StereoTypeApplication"/> in the new model, null when it was removed
        /// </param>
        /// <returns>
        /// The <see cref="ModelChange"/>
        /// </returns>
        private static ModelChange CreateChange(ModelChangeKind kind, ElementMatch match, StereoTypeApplication oldApplication, StereoTypeApplication newApplication)
        {
            return new ModelChange
            {
                Kind = kind,
                OldElement = match.OldElement,
                NewElement = match.NewElement,
                Match = match,
                StereotypeName = QueryName(newApplication ?? oldApplication),
                OldStereoTypeApplication = oldApplication,
                NewStereoTypeApplication = newApplication,
                IsDocumentation = match.NewNode.IsDocumentation
            };
        }
    }
}
