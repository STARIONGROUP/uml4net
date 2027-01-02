// -------------------------------------------------------------------------------------------------
// <copyright file="ClassifierTemplateParameterComparer.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ClassifierTemplateParameterComparer"/> is to compare the properties of two instances of
    /// <see cref="IClassifierTemplateParameter"/>
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class ClassifierTemplateParameterComparer : IElementComparer<IClassifierTemplateParameter>
    {
        /// <summary>
        /// Compares the properties of two instances of <see cref="IClassifierTemplateParameter"/>, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="IClassifierTemplateParameter"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IClassifierTemplateParameter"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        public void Compare(IClassifierTemplateParameter oldElement, IClassifierTemplateParameter newElement, IComparisonContext comparisonContext)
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

            comparisonContext.CompareValue("allowSubstitutable", oldElement.AllowSubstitutable, newElement.AllowSubstitutable);
            comparisonContext.CompareReferences("constrainingClassifier", oldElement.ConstrainingClassifier, newElement.ConstrainingClassifier, false);
            comparisonContext.CompareReference("default", oldElement.Default, newElement.Default);
            comparisonContext.CompareReference("parameteredElement", oldElement.ParameteredElement, newElement.ParameteredElement);

        }

        /// <summary>
        /// Queries the composite properties of the <see cref="IClassifierTemplateParameter"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IClassifierTemplateParameter"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(IClassifierTemplateParameter element)
        {
            yield return new CompositeProperty("ownedComment", element.OwnedComment, false, false);
            yield return new CompositeProperty("ownedDefault", element.OwnedDefault, false, true, "default");
            yield return new CompositeProperty("ownedParameteredElement", element.OwnedParameteredElement, false, true, "parameteredElement");
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
