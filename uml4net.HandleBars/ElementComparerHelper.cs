// -------------------------------------------------------------------------------------------------
// <copyright file="ElementComparerHelper.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.HandleBars
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using HandlebarsDotNet;

    using uml4net.Classification;
    using uml4net.Extensions;
    using uml4net.StructuredClassifiers;

    /// <summary>
    /// A handlebars helper that supports the generation of the element comparers of the uml4net.Comparison library
    /// </summary>
    public static class ElementComparerHelper
    {
        /// <summary>
        /// The names of the derived properties that hold the effective multiplicity, they are always compared in place of
        /// the composite properties that hold the lower and upper value
        /// </summary>
        private static readonly string[] EffectiveMultiplicityPropertyNames = ["lower", "upper"];

        /// <summary>
        /// The identifiers of the composite properties that hold the lower and upper value of a multiplicity
        /// </summary>
        private static readonly string[] MultiplicityValuePropertyIdentifiers = ["MultiplicityElement-lowerValue", "MultiplicityElement-upperValue"];

        /// <summary>
        /// The identifiers of the derived properties that are not compared: <c>Namespace::importedMember</c> and
        /// <c>Classifier::inheritedMember</c> repeat the content of other packages and classifiers, whose own changes are
        /// reported, and can not be computed when packages import each other or when a generalization is cyclic
        /// </summary>
        private static readonly string[] RepeatedMemberPropertyIdentifiers = ["Namespace-importedMember", "Classifier-inheritedMember"];

        /// <summary>
        /// Registers the <see cref="ElementComparerHelper"/>
        /// </summary>
        /// <param name="handlebars">
        /// The <see cref="IHandlebars"/> context with which the helper needs to be registered
        /// </param>
        public static void RegisterElementComparerHelper(this IHandlebars handlebars)
        {
            // Queries the non-composite, non-derived properties that hold the content of an instance of the class
            handlebars.RegisterHelper("Class.QueryComparedProperties", (context, _) => QueryClass("Class.QueryComparedProperties", context).QueryComparedProperties());

            // Queries the composite, non-derived properties that hold the elements that an instance of the class contains
            handlebars.RegisterHelper("Class.QueryComparedCompositeProperties", (context, _) => QueryClass("Class.QueryComparedCompositeProperties", context).QueryComparedCompositeProperties());

            // Queries the derived properties that are compared on request
            handlebars.RegisterHelper("Class.QueryComparedDerivedProperties", (context, _) => QueryClass("Class.QueryComparedDerivedProperties", context).QueryComparedDerivedProperties());

            // Queries whether an instance of the class has a multiplicity
            handlebars.RegisterHelper("Class.QueryIsMultiplicityElement", (context, _) => QueryClass("Class.QueryIsMultiplicityElement", context).QueryHasMultiplicity());

            // Writes the statement that compares the value of a property of two elements
            handlebars.RegisterHelper("Property.WriteCompareForElementComparer", (writer, _, parameters) =>
            {
                var (property, @class) = QueryPropertyAndClass("Property.WriteCompareForElementComparer", parameters);

                writer.WriteSafeString(WriteCompareStatement(property, @class) + Environment.NewLine);
            });

            // Writes the statement that returns the elements that are contained through a composite property
            handlebars.RegisterHelper("Property.WriteCompositePropertyForElementComparer", (writer, _, parameters) =>
            {
                var (property, @class) = QueryPropertyAndClass("Property.WriteCompositePropertyForElementComparer", parameters);

                var arguments = $"\"{property.Name}\", element.{property.Name.CapitalizeFirstLetter()}, {FormatBool(property.IsOrdered)}, {FormatBool(!property.QueryIsEnumerable())}";

                writer.WriteSafeString($"yield return new CompositeProperty({arguments}{WriteSubsettedPropertyNames(property, @class)});" + Environment.NewLine);
            });
        }

        /// <summary>
        /// Queries the properties that hold the content of an instance of the <paramref name="class"/>, other than the
        /// elements that it contains: derived properties, owner ends and redefined properties are left out, since their
        /// value follows from the other properties
        /// </summary>
        /// <param name="class">
        /// The subject <see cref="IClass"/>
        /// </param>
        /// <returns>
        /// The properties, ordered by name
        /// </returns>
        internal static IReadOnlyList<IProperty> QueryComparedProperties(this IClass @class)
        {
            return QueryContentProperties(@class).Where(x => !x.IsComposite).ToList();
        }

        /// <summary>
        /// Queries the composite properties that hold the elements that an instance of the <paramref name="class"/> contains
        /// </summary>
        /// <param name="class">
        /// The subject <see cref="IClass"/>
        /// </param>
        /// <returns>
        /// The properties, ordered by name, without those that hold the lower and upper value of a multiplicity
        /// </returns>
        internal static IReadOnlyList<IProperty> QueryComparedCompositeProperties(this IClass @class)
        {
            return QueryContentProperties(@class)
                .Where(x => x.IsComposite && !MultiplicityValuePropertyIdentifiers.Contains(x.XmiId))
                .ToList();
        }

        /// <summary>
        /// Queries the derived properties of the <paramref name="class"/> that are compared on request. A derived union only
        /// collects the values of other properties, and a derived composite property only selects contained elements,
        /// those are left out, as are the derived properties whose opposite is compared: both hold the same links
        /// </summary>
        /// <param name="class">
        /// The subject <see cref="IClass"/>
        /// </param>
        /// <returns>
        /// The properties, ordered by name
        /// </returns>
        internal static IReadOnlyList<IProperty> QueryComparedDerivedProperties(this IClass @class)
        {
            var hasMultiplicity = @class.QueryHasMultiplicity();

            return QueryEffectiveProperties(@class)
                .Where(x => x.IsDerived && !x.IsDerivedUnion && !x.IsComposite && !RepeatedMemberPropertyIdentifiers.Contains(x.XmiId))
                .Where(x => x.Opposite == null || x.Opposite.IsDerived || x.Opposite.Owner is IAssociation)
                .Where(x => !hasMultiplicity || !EffectiveMultiplicityPropertyNames.Contains(x.Name))
                .ToList();
        }

        /// <summary>
        /// Queries whether an instance of the <paramref name="class"/> has a multiplicity
        /// </summary>
        /// <param name="class">
        /// The subject <see cref="IClass"/>
        /// </param>
        /// <returns>
        /// true when the class is a MultiplicityElement
        /// </returns>
        internal static bool QueryHasMultiplicity(this IClass @class)
        {
            return @class.QueryAllProperties().Any(x => MultiplicityValuePropertyIdentifiers.Contains(x.XmiId));
        }

        /// <summary>
        /// Queries the non-derived properties that hold the content of an instance of the <paramref name="class"/>
        /// </summary>
        /// <param name="class">
        /// The subject <see cref="IClass"/>
        /// </param>
        /// <returns>
        /// The properties, ordered by name
        /// </returns>
        private static IEnumerable<IProperty> QueryContentProperties(IClass @class)
        {
            return QueryEffectiveProperties(@class).Where(x => !x.IsDerived && !x.IsDerivedUnion && !x.IsReadOnly);
        }

        /// <summary>
        /// Queries the properties of the <paramref name="class"/> without owner ends and without properties that are
        /// redefined, those are read through the redefining property
        /// </summary>
        /// <param name="class">
        /// The subject <see cref="IClass"/>
        /// </param>
        /// <returns>
        /// The properties, ordered by name
        /// </returns>
        private static IEnumerable<IProperty> QueryEffectiveProperties(IClass @class)
        {
            var properties = @class.QueryAllProperties();
            var redefinedPropertyIdentifiers = new HashSet<string>(properties.SelectMany(x => x.RedefinedProperty).Select(x => x.XmiId));

            return properties
                .Where(x => !redefinedPropertyIdentifiers.Contains(x.XmiId))
                .Where(x => !x.QueryIsOwnerEnd())
                .OrderBy(x => x.Name, StringComparer.Ordinal);
        }

        /// <summary>
        /// Writes the statement that compares the value of the <paramref name="property"/> of two elements
        /// </summary>
        /// <param name="property">
        /// The <see cref="IProperty"/> whose value is compared
        /// </param>
        /// <param name="class">
        /// The <see cref="IClass"/> for which the comparer is generated
        /// </param>
        /// <returns>
        /// The C# statement
        /// </returns>
        private static string WriteCompareStatement(IProperty property, IClass @class)
        {
            var propertyName = property.Name.CapitalizeFirstLetter();
            var values = $"oldElement.{propertyName}, newElement.{propertyName}";

            if (!property.QueryIsReferenceType())
            {
                return property.QueryIsEnumerable()
                    ? $"comparisonContext.CompareValues(\"{property.Name}\", {values}, {FormatBool(property.IsOrdered)});"
                    : $"comparisonContext.CompareValue(\"{property.Name}\", {values});";
            }

            if (TryQueryComparedOpposite(property, out var opposite))
            {
                // the link is compared as the value of the other end, unless that is not part of the model
                return property.QueryIsEnumerable()
                    ? $"comparisonContext.CompareOppositeReferences(\"{property.Name}\", \"{opposite.Name}\", {values});"
                    : $"comparisonContext.CompareOppositeReference(\"{property.Name}\", \"{opposite.Name}\", {values});";
            }

            var subsettedPropertyNames = property.IsDerived ? string.Empty : WriteSubsettedPropertyNames(property, @class);

            return property.QueryIsEnumerable()
                ? $"comparisonContext.CompareReferences(\"{property.Name}\", {values}, {FormatBool(property.IsOrdered)}{subsettedPropertyNames});"
                : $"comparisonContext.CompareReference(\"{property.Name}\", {values}{subsettedPropertyNames});";
        }

        /// <summary>
        /// Tries to query the opposite of the <paramref name="property"/> as whose value the links of the association are
        /// compared. Both ends of a bidirectional association that is not a composition hold the same links, for example
        /// <c>Property::association</c> and <c>Association::memberEnd</c>, a link is compared as the value of one of them
        /// </summary>
        /// <param name="property">
        /// The subject <see cref="IProperty"/>
        /// </param>
        /// <param name="opposite">
        /// The opposite that is compared in place of the <paramref name="property"/>
        /// </param>
        /// <returns>
        /// true when the opposite is compared, false when the <paramref name="property"/> itself is compared
        /// </returns>
        internal static bool TryQueryComparedOpposite(IProperty property, out IProperty opposite)
        {
            opposite = property.Opposite;

            if (opposite == null || property.IsDerived || opposite.IsDerived || opposite.IsReadOnly || property.IsComposite || opposite.IsComposite || opposite.Owner is IAssociation)
            {
                return false;
            }

            // the end that says most is the one that is compared: an ordered end, then a mandatory one, then a single-valued one
            var comparison = opposite.IsOrdered.CompareTo(property.IsOrdered);

            if (comparison == 0)
            {
                comparison = (opposite.Lower > 0).CompareTo(property.Lower > 0);
            }

            if (comparison == 0)
            {
                comparison = property.QueryIsEnumerable().CompareTo(opposite.QueryIsEnumerable());
            }

            if (comparison == 0)
            {
                comparison = string.CompareOrdinal(property.XmiId, opposite.XmiId);
            }

            return comparison > 0;
        }

        /// <summary>
        /// Writes the names of the compared properties that the <paramref name="property"/> subsets, directly or indirectly,
        /// as additional arguments
        /// </summary>
        /// <param name="property">
        /// The subject <see cref="IProperty"/>
        /// </param>
        /// <param name="class">
        /// The <see cref="IClass"/> for which the comparer is generated
        /// </param>
        /// <returns>
        /// The arguments, each with a leading comma; empty when there are none
        /// </returns>
        private static string WriteSubsettedPropertyNames(IProperty property, IClass @class)
        {
            var subsettedPropertyNames = new SortedSet<string>(StringComparer.Ordinal);
            var visitedProperties = new HashSet<IProperty> { property };
            var queue = new Queue<IProperty>(visitedProperties);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                foreach (var general in current.SubsettedProperty.Concat(current.RedefinedProperty).Where(visitedProperties.Add))
                {
                    queue.Enqueue(general);

                    var effectiveProperty = general.QueryRedefinitionChainEnd(@class);

                    if (!ReferenceEquals(effectiveProperty, property) && effectiveProperty.Owner is not IAssociation && !effectiveProperty.IsDerived && !effectiveProperty.IsReadOnly && !effectiveProperty.QueryIsOwnerEnd())
                    {
                        subsettedPropertyNames.Add(effectiveProperty.Name);
                    }
                }
            }

            return string.Concat(subsettedPropertyNames.Select(x => $", \"{x}\""));
        }

        /// <summary>
        /// Formats a <see cref="bool"/> as a C# literal
        /// </summary>
        /// <param name="value">
        /// The value to format
        /// </param>
        /// <returns>
        /// <c>true</c> or <c>false</c>
        /// </returns>
        private static string FormatBool(bool value)
        {
            return value ? "true" : "false";
        }

        /// <summary>
        /// Queries the <see cref="IClass"/> that is the context of a helper
        /// </summary>
        /// <param name="helperName">
        /// The name of the helper, used in the message of the exception
        /// </param>
        /// <param name="context">
        /// The <see cref="Context"/> of the helper
        /// </param>
        /// <returns>
        /// The <see cref="IClass"/>
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when the context is not an <see cref="IClass"/>
        /// </exception>
        private static IClass QueryClass(string helperName, Context context)
        {
            return context.Value as IClass ?? throw new ArgumentException($"{{{{#{helperName}}}}} - supposed to be IClass");
        }

        /// <summary>
        /// Queries the <see cref="IProperty"/> and the <see cref="IClass"/> that are the arguments of a helper
        /// </summary>
        /// <param name="helperName">
        /// The name of the helper, used in the message of the exceptions
        /// </param>
        /// <param name="arguments">
        /// The <see cref="Arguments"/> of the helper
        /// </param>
        /// <returns>
        /// The <see cref="IProperty"/> and the <see cref="IClass"/>
        /// </returns>
        /// <exception cref="HandlebarsException">
        /// Thrown when the helper does not have exactly two arguments
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the arguments are not an <see cref="IProperty"/> and an <see cref="IClass"/>
        /// </exception>
        private static (IProperty Property, IClass Class) QueryPropertyAndClass(string helperName, Arguments arguments)
        {
            if (arguments.Length != 2)
            {
                throw new HandlebarsException($"{{{{#{helperName}}}}} helper must have exactly two arguments");
            }

            if (!(arguments[0] is IProperty property) || !(arguments[1] is IClass @class))
            {
                throw new ArgumentException($"{{{{#{helperName}}}}} - the parameters could not be converted to a IProperty and IClass");
            }

            return (property, @class);
        }
    }
}
