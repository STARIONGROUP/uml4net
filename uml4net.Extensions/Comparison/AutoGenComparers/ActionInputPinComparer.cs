// -------------------------------------------------------------------------------------------------
// <copyright file="ActionInputPinComparer.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ActionInputPinComparer"/> is to compare the properties of two instances of
    /// <see cref="IActionInputPin"/>
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class ActionInputPinComparer : IElementComparer<IActionInputPin>
    {
        /// <summary>
        /// Compares the properties of two instances of <see cref="IActionInputPin"/>, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="IActionInputPin"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IActionInputPin"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        public void Compare(IActionInputPin oldElement, IActionInputPin newElement, IComparisonContext comparisonContext)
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

            comparisonContext.CompareReferences("inInterruptibleRegion", oldElement.InInterruptibleRegion, newElement.InInterruptibleRegion, false);
            comparisonContext.CompareReferences("inPartition", oldElement.InPartition, newElement.InPartition, false);
            comparisonContext.CompareReferences("inState", oldElement.InState, newElement.InState, false);
            comparisonContext.CompareOppositeReferences("incoming", "target", oldElement.Incoming, newElement.Incoming);
            comparisonContext.CompareValue("isControl", oldElement.IsControl, newElement.IsControl);
            comparisonContext.CompareValue("isControlType", oldElement.IsControlType, newElement.IsControlType);
            comparisonContext.CompareValue("isLeaf", oldElement.IsLeaf, newElement.IsLeaf);
            comparisonContext.CompareValue("isOrdered", oldElement.IsOrdered, newElement.IsOrdered);
            comparisonContext.CompareValue("isUnique", oldElement.IsUnique, newElement.IsUnique);
            comparisonContext.CompareValue("name", oldElement.Name, newElement.Name);
            comparisonContext.CompareValue("ordering", oldElement.Ordering, newElement.Ordering);
            comparisonContext.CompareOppositeReferences("outgoing", "source", oldElement.Outgoing, newElement.Outgoing);
            comparisonContext.CompareReferences("redefinedNode", oldElement.RedefinedNode, newElement.RedefinedNode, false);
            comparisonContext.CompareReference("selection", oldElement.Selection, newElement.Selection);
            comparisonContext.CompareReference("type", oldElement.Type, newElement.Type);
            comparisonContext.CompareValue("visibility", oldElement.Visibility, newElement.Visibility);
            comparisonContext.CompareValue("lower", oldElement.Lower, newElement.Lower);
            comparisonContext.CompareValue("upper", oldElement.QueryEffectiveUpper(), newElement.QueryEffectiveUpper());

            if (comparisonContext.IncludeDerivedProperties)
            {
                comparisonContext.CompareValue("qualifiedName", oldElement.QualifiedName, newElement.QualifiedName);
            }
        }

        /// <summary>
        /// Queries the composite properties of the <see cref="IActionInputPin"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IActionInputPin"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(IActionInputPin element)
        {
            yield return new CompositeProperty("fromAction", element.FromAction, false, true);
            yield return new CompositeProperty("nameExpression", element.NameExpression, false, true);
            yield return new CompositeProperty("ownedComment", element.OwnedComment, false, false);
            yield return new CompositeProperty("upperBound", element.UpperBound, false, true);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
