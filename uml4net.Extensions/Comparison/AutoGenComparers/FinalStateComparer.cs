// -------------------------------------------------------------------------------------------------
// <copyright file="FinalStateComparer.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="FinalStateComparer"/> is to compare the properties of two instances of
    /// <see cref="IFinalState"/>
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class FinalStateComparer : IElementComparer<IFinalState>
    {
        /// <summary>
        /// Compares the properties of two instances of <see cref="IFinalState"/>, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="IFinalState"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IFinalState"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        public void Compare(IFinalState oldElement, IFinalState newElement, IComparisonContext comparisonContext)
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

            comparisonContext.CompareValue("isLeaf", oldElement.IsLeaf, newElement.IsLeaf);
            comparisonContext.CompareValue("name", oldElement.Name, newElement.Name);
            comparisonContext.CompareReference("redefinedVertex", oldElement.RedefinedVertex, newElement.RedefinedVertex);
            comparisonContext.CompareReference("submachine", oldElement.Submachine, newElement.Submachine);
            comparisonContext.CompareValue("visibility", oldElement.Visibility, newElement.Visibility);

            if (comparisonContext.IncludeDerivedProperties)
            {
                comparisonContext.CompareValue("isComposite", oldElement.IsComposite, newElement.IsComposite);
                comparisonContext.CompareValue("isOrthogonal", oldElement.IsOrthogonal, newElement.IsOrthogonal);
                comparisonContext.CompareValue("isSimple", oldElement.IsSimple, newElement.IsSimple);
                comparisonContext.CompareValue("isSubmachineState", oldElement.IsSubmachineState, newElement.IsSubmachineState);
                comparisonContext.CompareValue("qualifiedName", oldElement.QualifiedName, newElement.QualifiedName);
                comparisonContext.CompareReference("redefinitionContext", oldElement.RedefinitionContext, newElement.RedefinitionContext);
            }
        }

        /// <summary>
        /// Queries the composite properties of the <see cref="IFinalState"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IFinalState"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(IFinalState element)
        {
            yield return new CompositeProperty("connection", element.Connection, false, false);
            yield return new CompositeProperty("connectionPoint", element.ConnectionPoint, false, false);
            yield return new CompositeProperty("deferrableTrigger", element.DeferrableTrigger, false, false);
            yield return new CompositeProperty("doActivity", element.DoActivity, false, true);
            yield return new CompositeProperty("elementImport", element.ElementImport, false, false);
            yield return new CompositeProperty("entry", element.Entry, false, true);
            yield return new CompositeProperty("exit", element.Exit, false, true);
            yield return new CompositeProperty("nameExpression", element.NameExpression, false, true);
            yield return new CompositeProperty("ownedComment", element.OwnedComment, false, false);
            yield return new CompositeProperty("ownedRule", element.OwnedRule, false, false);
            yield return new CompositeProperty("packageImport", element.PackageImport, false, false);
            yield return new CompositeProperty("region", element.Region, false, false);
            yield return new CompositeProperty("stateInvariant", element.StateInvariant, false, true, "ownedRule");
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
