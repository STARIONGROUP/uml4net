// -------------------------------------------------------------------------------------------------
// <copyright file="RemoveStructuralFeatureValueActionComparer.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="RemoveStructuralFeatureValueActionComparer"/> is to compare the properties of two instances of
    /// <see cref="IRemoveStructuralFeatureValueAction"/>
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class RemoveStructuralFeatureValueActionComparer : IElementComparer<IRemoveStructuralFeatureValueAction>
    {
        /// <summary>
        /// Compares the properties of two instances of <see cref="IRemoveStructuralFeatureValueAction"/>, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="IRemoveStructuralFeatureValueAction"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IRemoveStructuralFeatureValueAction"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        public void Compare(IRemoveStructuralFeatureValueAction oldElement, IRemoveStructuralFeatureValueAction newElement, IComparisonContext comparisonContext)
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
            comparisonContext.CompareOppositeReferences("incoming", "target", oldElement.Incoming, newElement.Incoming);
            comparisonContext.CompareValue("isLeaf", oldElement.IsLeaf, newElement.IsLeaf);
            comparisonContext.CompareValue("isLocallyReentrant", oldElement.IsLocallyReentrant, newElement.IsLocallyReentrant);
            comparisonContext.CompareValue("isRemoveDuplicates", oldElement.IsRemoveDuplicates, newElement.IsRemoveDuplicates);
            comparisonContext.CompareValue("name", oldElement.Name, newElement.Name);
            comparisonContext.CompareOppositeReferences("outgoing", "source", oldElement.Outgoing, newElement.Outgoing);
            comparisonContext.CompareReferences("redefinedNode", oldElement.RedefinedNode, newElement.RedefinedNode, false);
            comparisonContext.CompareReference("structuralFeature", oldElement.StructuralFeature, newElement.StructuralFeature);
            comparisonContext.CompareValue("visibility", oldElement.Visibility, newElement.Visibility);

            if (comparisonContext.IncludeDerivedProperties)
            {
                comparisonContext.CompareReference("context", oldElement.Context, newElement.Context);
                comparisonContext.CompareValue("qualifiedName", oldElement.QualifiedName, newElement.QualifiedName);
            }
        }

        /// <summary>
        /// Queries the composite properties of the <see cref="IRemoveStructuralFeatureValueAction"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IRemoveStructuralFeatureValueAction"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(IRemoveStructuralFeatureValueAction element)
        {
            yield return new CompositeProperty("handler", element.Handler, false, false);
            yield return new CompositeProperty("localPostcondition", element.LocalPostcondition, false, false);
            yield return new CompositeProperty("localPrecondition", element.LocalPrecondition, false, false);
            yield return new CompositeProperty("nameExpression", element.NameExpression, false, true);
            yield return new CompositeProperty("object", element.Object, false, true);
            yield return new CompositeProperty("ownedComment", element.OwnedComment, false, false);
            yield return new CompositeProperty("removeAt", element.RemoveAt, false, true);
            yield return new CompositeProperty("result", element.Result, false, true);
            yield return new CompositeProperty("value", element.Value, false, true);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
