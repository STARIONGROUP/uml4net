// -------------------------------------------------------------------------------------------------
// <copyright file="TimeEventComparer.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Comparers
{
    using System;
    using System.CodeDom.Compiler;
    using System.Collections.Generic;

    using uml4net;
    using uml4net.Actions;
    using uml4net.Activities;
    using uml4net.Classification;
    using uml4net.CommonBehavior;
    using uml4net.CommonStructure;
    using uml4net.Deployments;
    using uml4net.InformationFlows;
    using uml4net.Interactions;
    using uml4net.Packages;
    using uml4net.SimpleClassifiers;
    using uml4net.StateMachines;
    using uml4net.StructuredClassifiers;
    using uml4net.UseCases;
    using uml4net.Values;

    /// <summary>
    /// The purpose of the <see cref="TimeEventComparer"/> is to compare the properties of two instances of
    /// <see cref="ITimeEvent"/>
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class TimeEventComparer : IElementComparer<ITimeEvent>
    {
        /// <summary>
        /// Compares the properties of two instances of <see cref="ITimeEvent"/>, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="ITimeEvent"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="ITimeEvent"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        public void Compare(ITimeEvent oldElement, ITimeEvent newElement, IComparisonContext comparisonContext)
        {
            if (oldElement == null)
            {
                throw new ArgumentNullException(nameof(oldElement));
            }

            if (newElement == null)
            {
                throw new ArgumentNullException(nameof(newElement));
            }

            if (comparisonContext == null)
            {
                throw new ArgumentNullException(nameof(comparisonContext));
            }

            comparisonContext.CompareValue("isRelative", oldElement.IsRelative, newElement.IsRelative);
            comparisonContext.CompareValue("name", oldElement.Name, newElement.Name);
            comparisonContext.CompareOppositeReference("templateParameter", "parameteredElement", oldElement.TemplateParameter, newElement.TemplateParameter);
            comparisonContext.CompareValue("visibility", oldElement.Visibility, newElement.Visibility);

            if (comparisonContext.IncludeDerivedProperties)
            {
                comparisonContext.CompareValue("qualifiedName", oldElement.QualifiedName, newElement.QualifiedName);
            }
        }

        /// <summary>
        /// Queries the composite properties of the <see cref="ITimeEvent"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="ITimeEvent"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(ITimeEvent element)
        {
            yield return new CompositeProperty("nameExpression", element.NameExpression, false, true);
            yield return new CompositeProperty("ownedComment", element.OwnedComment, false, false);
            yield return new CompositeProperty("when", element.When, false, true);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
