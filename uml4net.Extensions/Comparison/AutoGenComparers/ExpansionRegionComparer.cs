// -------------------------------------------------------------------------------------------------
// <copyright file="ExpansionRegionComparer.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ExpansionRegionComparer"/> is to compare the properties of two instances of
    /// <see cref="IExpansionRegion"/>
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class ExpansionRegionComparer : IElementComparer<IExpansionRegion>
    {
        /// <summary>
        /// Compares the properties of two instances of <see cref="IExpansionRegion"/>, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="IExpansionRegion"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IExpansionRegion"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        public void Compare(IExpansionRegion oldElement, IExpansionRegion newElement, IComparisonContext comparisonContext)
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
            comparisonContext.CompareReferences("inputElement", oldElement.InputElement, newElement.InputElement, false);
            comparisonContext.CompareValue("isLeaf", oldElement.IsLeaf, newElement.IsLeaf);
            comparisonContext.CompareValue("isLocallyReentrant", oldElement.IsLocallyReentrant, newElement.IsLocallyReentrant);
            comparisonContext.CompareValue("mode", oldElement.Mode, newElement.Mode);
            comparisonContext.CompareValue("mustIsolate", oldElement.MustIsolate, newElement.MustIsolate);
            comparisonContext.CompareValue("name", oldElement.Name, newElement.Name);
            comparisonContext.CompareOppositeReferences("outgoing", "source", oldElement.Outgoing, newElement.Outgoing);
            comparisonContext.CompareOppositeReferences("outputElement", "regionAsOutput", oldElement.OutputElement, newElement.OutputElement);
            comparisonContext.CompareReferences("redefinedNode", oldElement.RedefinedNode, newElement.RedefinedNode, false);
            comparisonContext.CompareValue("visibility", oldElement.Visibility, newElement.Visibility);

            if (comparisonContext.IncludeDerivedProperties)
            {
                comparisonContext.CompareReference("context", oldElement.Context, newElement.Context);
                comparisonContext.CompareValue("qualifiedName", oldElement.QualifiedName, newElement.QualifiedName);
            }
        }

        /// <summary>
        /// Queries the composite properties of the <see cref="IExpansionRegion"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IExpansionRegion"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(IExpansionRegion element)
        {
            yield return new CompositeProperty("edge", element.Edge, false, false);
            yield return new CompositeProperty("elementImport", element.ElementImport, false, false);
            yield return new CompositeProperty("handler", element.Handler, false, false);
            yield return new CompositeProperty("localPostcondition", element.LocalPostcondition, false, false);
            yield return new CompositeProperty("localPrecondition", element.LocalPrecondition, false, false);
            yield return new CompositeProperty("nameExpression", element.NameExpression, false, true);
            yield return new CompositeProperty("node", element.Node, false, false);
            yield return new CompositeProperty("ownedComment", element.OwnedComment, false, false);
            yield return new CompositeProperty("ownedRule", element.OwnedRule, false, false);
            yield return new CompositeProperty("packageImport", element.PackageImport, false, false);
            yield return new CompositeProperty("structuredNodeInput", element.StructuredNodeInput, false, false);
            yield return new CompositeProperty("structuredNodeOutput", element.StructuredNodeOutput, false, false);
            yield return new CompositeProperty("variable", element.Variable, false, false);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
