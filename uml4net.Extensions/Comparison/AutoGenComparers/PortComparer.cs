// -------------------------------------------------------------------------------------------------
// <copyright file="PortComparer.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="PortComparer"/> is to compare the properties of two instances of
    /// <see cref="IPort"/>
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class PortComparer : IElementComparer<IPort>
    {
        /// <summary>
        /// Compares the properties of two instances of <see cref="IPort"/>, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="IPort"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IPort"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        public void Compare(IPort oldElement, IPort newElement, IComparisonContext comparisonContext)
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

            comparisonContext.CompareValue("aggregation", oldElement.Aggregation, newElement.Aggregation);
            comparisonContext.CompareOppositeReference("association", "memberEnd", oldElement.Association, newElement.Association);
            comparisonContext.CompareValue("isBehavior", oldElement.IsBehavior, newElement.IsBehavior);
            comparisonContext.CompareValue("isConjugated", oldElement.IsConjugated, newElement.IsConjugated);
            comparisonContext.CompareValue("isDerived", oldElement.IsDerived, newElement.IsDerived);
            comparisonContext.CompareValue("isDerivedUnion", oldElement.IsDerivedUnion, newElement.IsDerivedUnion);
            comparisonContext.CompareValue("isID", oldElement.IsID, newElement.IsID);
            comparisonContext.CompareValue("isLeaf", oldElement.IsLeaf, newElement.IsLeaf);
            comparisonContext.CompareValue("isOrdered", oldElement.IsOrdered, newElement.IsOrdered);
            comparisonContext.CompareValue("isReadOnly", oldElement.IsReadOnly, newElement.IsReadOnly);
            comparisonContext.CompareValue("isService", oldElement.IsService, newElement.IsService);
            comparisonContext.CompareValue("isStatic", oldElement.IsStatic, newElement.IsStatic);
            comparisonContext.CompareValue("isUnique", oldElement.IsUnique, newElement.IsUnique);
            comparisonContext.CompareValue("name", oldElement.Name, newElement.Name);
            comparisonContext.CompareReference("protocol", oldElement.Protocol, newElement.Protocol);
            comparisonContext.CompareReferences("redefinedPort", oldElement.RedefinedPort, newElement.RedefinedPort, false, "redefinedProperty");
            comparisonContext.CompareReferences("redefinedProperty", oldElement.RedefinedProperty, newElement.RedefinedProperty, false);
            comparisonContext.CompareReferences("subsettedProperty", oldElement.SubsettedProperty, newElement.SubsettedProperty, false);
            comparisonContext.CompareOppositeReference("templateParameter", "parameteredElement", oldElement.TemplateParameter, newElement.TemplateParameter);
            comparisonContext.CompareReference("type", oldElement.Type, newElement.Type);
            comparisonContext.CompareValue("visibility", oldElement.Visibility, newElement.Visibility);
            comparisonContext.CompareValue("lower", oldElement.Lower, newElement.Lower);
            comparisonContext.CompareValue("upper", oldElement.QueryEffectiveUpper(), newElement.QueryEffectiveUpper());

            if (comparisonContext.IncludeDerivedProperties)
            {
                comparisonContext.CompareReferences("deployedElement", oldElement.DeployedElement, newElement.DeployedElement, false);
                comparisonContext.CompareValue("isComposite", oldElement.IsComposite, newElement.IsComposite);
                comparisonContext.CompareReference("opposite", oldElement.Opposite, newElement.Opposite);
                comparisonContext.CompareReferences("provided", oldElement.Provided, newElement.Provided, false);
                comparisonContext.CompareValue("qualifiedName", oldElement.QualifiedName, newElement.QualifiedName);
                comparisonContext.CompareReferences("required", oldElement.Required, newElement.Required, false);
            }
        }

        /// <summary>
        /// Queries the composite properties of the <see cref="IPort"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IPort"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(IPort element)
        {
            yield return new CompositeProperty("defaultValue", element.DefaultValue, false, true);
            yield return new CompositeProperty("deployment", element.Deployment, false, false);
            yield return new CompositeProperty("nameExpression", element.NameExpression, false, true);
            yield return new CompositeProperty("ownedComment", element.OwnedComment, false, false);
            yield return new CompositeProperty("qualifier", element.Qualifier, true, false);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
