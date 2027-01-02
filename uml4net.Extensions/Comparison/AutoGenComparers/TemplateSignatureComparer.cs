// -------------------------------------------------------------------------------------------------
// <copyright file="TemplateSignatureComparer.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="TemplateSignatureComparer"/> is to compare the properties of two instances of
    /// <see cref="ITemplateSignature"/>
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class TemplateSignatureComparer : IElementComparer<ITemplateSignature>
    {
        /// <summary>
        /// Compares the properties of two instances of <see cref="ITemplateSignature"/>, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="ITemplateSignature"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="ITemplateSignature"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        public void Compare(ITemplateSignature oldElement, ITemplateSignature newElement, IComparisonContext comparisonContext)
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

            comparisonContext.CompareReferences("parameter", oldElement.Parameter, newElement.Parameter, true);

        }

        /// <summary>
        /// Queries the composite properties of the <see cref="ITemplateSignature"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="ITemplateSignature"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(ITemplateSignature element)
        {
            yield return new CompositeProperty("ownedComment", element.OwnedComment, false, false);
            yield return new CompositeProperty("ownedParameter", element.OwnedParameter, true, false, "parameter");
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
