// -------------------------------------------------------------------------------------------------
// <copyright file="ActivityPartitionComparer.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ActivityPartitionComparer"/> is to compare the properties of two instances of
    /// <see cref="IActivityPartition"/>
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class ActivityPartitionComparer : IElementComparer<IActivityPartition>
    {
        /// <summary>
        /// Compares the properties of two instances of <see cref="IActivityPartition"/>, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="IActivityPartition"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IActivityPartition"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        public void Compare(IActivityPartition oldElement, IActivityPartition newElement, IComparisonContext comparisonContext)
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

            comparisonContext.CompareOppositeReferences("edge", "inPartition", oldElement.Edge, newElement.Edge);
            comparisonContext.CompareValue("isDimension", oldElement.IsDimension, newElement.IsDimension);
            comparisonContext.CompareValue("isExternal", oldElement.IsExternal, newElement.IsExternal);
            comparisonContext.CompareValue("name", oldElement.Name, newElement.Name);
            comparisonContext.CompareOppositeReferences("node", "inPartition", oldElement.Node, newElement.Node);
            comparisonContext.CompareReference("represents", oldElement.Represents, newElement.Represents);
            comparisonContext.CompareValue("visibility", oldElement.Visibility, newElement.Visibility);

            if (comparisonContext.IncludeDerivedProperties)
            {
                comparisonContext.CompareValue("qualifiedName", oldElement.QualifiedName, newElement.QualifiedName);
            }
        }

        /// <summary>
        /// Queries the composite properties of the <see cref="IActivityPartition"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IActivityPartition"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(IActivityPartition element)
        {
            yield return new CompositeProperty("nameExpression", element.NameExpression, false, true);
            yield return new CompositeProperty("ownedComment", element.OwnedComment, false, false);
            yield return new CompositeProperty("subpartition", element.Subpartition, false, false);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
