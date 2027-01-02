// -------------------------------------------------------------------------------------------------
// <copyright file="OperationComparer.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="OperationComparer"/> is to compare the properties of two instances of
    /// <see cref="IOperation"/>
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class OperationComparer : IElementComparer<IOperation>
    {
        /// <summary>
        /// Compares the properties of two instances of <see cref="IOperation"/>, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="IOperation"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IOperation"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        public void Compare(IOperation oldElement, IOperation newElement, IComparisonContext comparisonContext)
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

            comparisonContext.CompareValue("concurrency", oldElement.Concurrency, newElement.Concurrency);
            comparisonContext.CompareValue("isAbstract", oldElement.IsAbstract, newElement.IsAbstract);
            comparisonContext.CompareValue("isLeaf", oldElement.IsLeaf, newElement.IsLeaf);
            comparisonContext.CompareValue("isQuery", oldElement.IsQuery, newElement.IsQuery);
            comparisonContext.CompareValue("isStatic", oldElement.IsStatic, newElement.IsStatic);
            comparisonContext.CompareOppositeReferences("method", "specification", oldElement.Method, newElement.Method);
            comparisonContext.CompareValue("name", oldElement.Name, newElement.Name);
            comparisonContext.CompareReferences("raisedException", oldElement.RaisedException, newElement.RaisedException, false);
            comparisonContext.CompareReferences("redefinedOperation", oldElement.RedefinedOperation, newElement.RedefinedOperation, false);
            comparisonContext.CompareOppositeReference("templateParameter", "parameteredElement", oldElement.TemplateParameter, newElement.TemplateParameter);
            comparisonContext.CompareValue("visibility", oldElement.Visibility, newElement.Visibility);

            if (comparisonContext.IncludeDerivedProperties)
            {
                comparisonContext.CompareValue("isOrdered", oldElement.IsOrdered, newElement.IsOrdered);
                comparisonContext.CompareValue("isUnique", oldElement.IsUnique, newElement.IsUnique);
                comparisonContext.CompareValue("lower", oldElement.Lower, newElement.Lower);
                comparisonContext.CompareValue("qualifiedName", oldElement.QualifiedName, newElement.QualifiedName);
                comparisonContext.CompareReference("type", oldElement.Type, newElement.Type);
                comparisonContext.CompareValue("upper", oldElement.Upper, newElement.Upper);
            }
        }

        /// <summary>
        /// Queries the composite properties of the <see cref="IOperation"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IOperation"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(IOperation element)
        {
            yield return new CompositeProperty("bodyCondition", element.BodyCondition, false, true, "ownedRule");
            yield return new CompositeProperty("elementImport", element.ElementImport, false, false);
            yield return new CompositeProperty("nameExpression", element.NameExpression, false, true);
            yield return new CompositeProperty("ownedComment", element.OwnedComment, false, false);
            yield return new CompositeProperty("ownedParameter", element.OwnedParameter, true, false);
            yield return new CompositeProperty("ownedParameterSet", element.OwnedParameterSet, false, false);
            yield return new CompositeProperty("ownedRule", element.OwnedRule, false, false);
            yield return new CompositeProperty("ownedTemplateSignature", element.OwnedTemplateSignature, false, true);
            yield return new CompositeProperty("packageImport", element.PackageImport, false, false);
            yield return new CompositeProperty("postcondition", element.Postcondition, false, false, "ownedRule");
            yield return new CompositeProperty("precondition", element.Precondition, false, false, "ownedRule");
            yield return new CompositeProperty("templateBinding", element.TemplateBinding, false, false);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
