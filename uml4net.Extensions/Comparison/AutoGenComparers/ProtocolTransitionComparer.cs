// -------------------------------------------------------------------------------------------------
// <copyright file="ProtocolTransitionComparer.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ProtocolTransitionComparer"/> is to compare the properties of two instances of
    /// <see cref="IProtocolTransition"/>
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class ProtocolTransitionComparer : IElementComparer<IProtocolTransition>
    {
        /// <summary>
        /// Compares the properties of two instances of <see cref="IProtocolTransition"/>, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="IProtocolTransition"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IProtocolTransition"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        public void Compare(IProtocolTransition oldElement, IProtocolTransition newElement, IComparisonContext comparisonContext)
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
            comparisonContext.CompareValue("kind", oldElement.Kind, newElement.Kind);
            comparisonContext.CompareValue("name", oldElement.Name, newElement.Name);
            comparisonContext.CompareReference("redefinedTransition", oldElement.RedefinedTransition, newElement.RedefinedTransition);
            comparisonContext.CompareReference("source", oldElement.Source, newElement.Source);
            comparisonContext.CompareReference("target", oldElement.Target, newElement.Target);
            comparisonContext.CompareValue("visibility", oldElement.Visibility, newElement.Visibility);

            if (comparisonContext.IncludeDerivedProperties)
            {
                comparisonContext.CompareValue("qualifiedName", oldElement.QualifiedName, newElement.QualifiedName);
                comparisonContext.CompareReference("redefinitionContext", oldElement.RedefinitionContext, newElement.RedefinitionContext);
                comparisonContext.CompareReferences("referred", oldElement.Referred, newElement.Referred, false);
            }
        }

        /// <summary>
        /// Queries the composite properties of the <see cref="IProtocolTransition"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IProtocolTransition"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(IProtocolTransition element)
        {
            yield return new CompositeProperty("effect", element.Effect, false, true);
            yield return new CompositeProperty("elementImport", element.ElementImport, false, false);
            yield return new CompositeProperty("guard", element.Guard, false, true, "ownedRule");
            yield return new CompositeProperty("nameExpression", element.NameExpression, false, true);
            yield return new CompositeProperty("ownedComment", element.OwnedComment, false, false);
            yield return new CompositeProperty("ownedRule", element.OwnedRule, false, false);
            yield return new CompositeProperty("packageImport", element.PackageImport, false, false);
            yield return new CompositeProperty("postCondition", element.PostCondition, false, true, "ownedRule");
            yield return new CompositeProperty("preCondition", element.PreCondition, false, true, "guard", "ownedRule");
            yield return new CompositeProperty("trigger", element.Trigger, false, false);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
