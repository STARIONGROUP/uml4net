// -------------------------------------------------------------------------------------------------
// <copyright file="UnresolvedReferenceExtensions.cs" company="Starion Group S.A.">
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
    using System.Linq;

    /// <summary>
    /// Extension methods for <see cref="IXmiElement"/> to query the references that could not be resolved when the model
    /// was read
    /// </summary>
    internal static class UnresolvedReferenceExtensions
    {
        /// <summary>
        /// Queries the identifiers of the unresolved references of all properties of an element
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IXmiElement"/>
        /// </param>
        /// <returns>
        /// The identifiers, such as the value of an <c>href</c>, in the order of the names of the properties
        /// </returns>
        internal static IReadOnlyList<string> QueryUnresolvedReferences(this IXmiElement element)
        {
            if (element == null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            return element.SingleValueReferencePropertyIdentifiers.Keys
                .Concat(element.MultiValueReferencePropertyIdentifiers.Keys)
                .Concat(element.CompositeReferencePropertyIdentifiers.Keys)
                .Concat(element.UnresolvedReferences.Select(x => x.PropertyName))
                .Distinct()
                .OrderBy(x => x, StringComparer.Ordinal)
                .SelectMany(element.QueryUnresolvedReferences)
                .ToList();
        }

        /// <summary>
        /// Queries the identifiers of the unresolved references of a property of an element
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IXmiElement"/>
        /// </param>
        /// <param name="propertyName">
        /// The name of the property
        /// </param>
        /// <returns>
        /// The identifiers, such as the value of an <c>href</c>
        /// </returns>
        internal static IReadOnlyList<string> QueryUnresolvedReferences(this IXmiElement element, string propertyName)
        {
            if (element == null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            // the identifiers of resolved references are kept after reading, the unresolved ones are those that are not in the cache
            var identifiers = new List<string>();

            if (element.SingleValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var singleIdentifier))
            {
                identifiers.Add(singleIdentifier);
            }

            if (element.MultiValueReferencePropertyIdentifiers.TryGetValue(propertyName, out var multipleIdentifiers))
            {
                identifiers.AddRange(multipleIdentifiers);
            }

            var unresolvedIdentifiers = identifiers.Where(x => !IsResolved(element, x)).ToList();

            if (element.CompositeReferencePropertyIdentifiers.TryGetValue(propertyName, out var compositeReferences))
            {
                unresolvedIdentifiers.AddRange(compositeReferences.Select(x => x.Identifier));
            }

            unresolvedIdentifiers.AddRange(element.UnresolvedReferences.Where(x => x.PropertyName == propertyName).Select(x => x.Identifier));

            return unresolvedIdentifiers.Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
        }

        /// <summary>
        /// Queries the unresolved references in a composite property that may refer to an element that only one of the models
        /// has. It is not known whether such an element was added or removed: it may be in a document that was not found
        /// </summary>
        /// <param name="node">
        /// The <see cref="ModelNode"/> of the contained element, which has no match
        /// </param>
        /// <param name="otherOwner">
        /// The <see cref="ModelNode"/> that its owner is matched with
        /// </param>
        /// <param name="propertyName">
        /// The name of the composite property that holds the element
        /// </param>
        /// <returns>
        /// The identifiers of the references that only the <paramref name="otherOwner"/> has, when the element was read from
        /// another document than its owner; otherwise those that end with the <c>xmi:id</c> of the element
        /// </returns>
        internal static IReadOnlyList<string> QueryPossibleReferences(this ModelNode node, ModelNode otherOwner, string propertyName)
        {
            var owner = node.Owner.Element;

            return otherOwner.Element.QueryUnresolvedReferences(propertyName)
                .Except(owner.QueryUnresolvedReferences(propertyName))
                .Where(x => node.Element.DocumentName != owner.DocumentName
                            || (!string.IsNullOrEmpty(node.Element.XmiId) && x.EndsWith($"#{node.Element.XmiId}", StringComparison.Ordinal)))
                .ToList();
        }

        /// <summary>
        /// Queries whether the element that an identifier refers to was read
        /// </summary>
        /// <param name="element">
        /// The referring <see cref="IXmiElement"/>
        /// </param>
        /// <param name="identifier">
        /// The identifier: that of an element in the same document, or one that includes the name of another document
        /// </param>
        /// <returns>
        /// true when the element is in the cache and the reference was resolved
        /// </returns>
        private static bool IsResolved(IXmiElement element, string identifier)
        {
            if (element.Cache == null || string.IsNullOrEmpty(identifier))
            {
                return false;
            }

            // when a document uses the same identifier twice, the reader resolves the references of one of both elements only
            if (!string.IsNullOrEmpty(element.XmiId)
                && element.Cache.TryGetValue($"{element.DocumentName}#{element.XmiId}", out var cachedElement)
                && !ReferenceEquals(cachedElement, element))
            {
                return false;
            }

            var key = identifier.IndexOf('#') > 0 ? identifier : $"{element.DocumentName}#{identifier.TrimStart('#')}";

            return element.Cache.TryGetValue(key, out _);
        }
    }
}
