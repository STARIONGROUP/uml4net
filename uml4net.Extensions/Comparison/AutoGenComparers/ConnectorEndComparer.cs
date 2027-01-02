// -------------------------------------------------------------------------------------------------
// <copyright file="ConnectorEndComparer.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ConnectorEndComparer"/> is to compare the properties of two instances of
    /// <see cref="IConnectorEnd"/>
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class ConnectorEndComparer : IElementComparer<IConnectorEnd>
    {
        /// <summary>
        /// Compares the properties of two instances of <see cref="IConnectorEnd"/>, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="IConnectorEnd"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IConnectorEnd"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        public void Compare(IConnectorEnd oldElement, IConnectorEnd newElement, IComparisonContext comparisonContext)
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

            comparisonContext.CompareValue("isOrdered", oldElement.IsOrdered, newElement.IsOrdered);
            comparisonContext.CompareValue("isUnique", oldElement.IsUnique, newElement.IsUnique);
            comparisonContext.CompareReference("partWithPort", oldElement.PartWithPort, newElement.PartWithPort);
            comparisonContext.CompareReference("role", oldElement.Role, newElement.Role);
            comparisonContext.CompareValue("lower", oldElement.Lower, newElement.Lower);
            comparisonContext.CompareValue("upper", oldElement.QueryEffectiveUpper(), newElement.QueryEffectiveUpper());

            if (comparisonContext.IncludeDerivedProperties)
            {
                comparisonContext.CompareReference("definingEnd", oldElement.DefiningEnd, newElement.DefiningEnd);
            }
        }

        /// <summary>
        /// Queries the composite properties of the <see cref="IConnectorEnd"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IConnectorEnd"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(IConnectorEnd element)
        {
            yield return new CompositeProperty("ownedComment", element.OwnedComment, false, false);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
