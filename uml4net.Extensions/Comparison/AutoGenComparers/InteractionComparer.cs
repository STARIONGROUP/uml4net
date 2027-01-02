// -------------------------------------------------------------------------------------------------
// <copyright file="InteractionComparer.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="InteractionComparer"/> is to compare the properties of two instances of
    /// <see cref="IInteraction"/>
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class InteractionComparer : IElementComparer<IInteraction>
    {
        /// <summary>
        /// Compares the properties of two instances of <see cref="IInteraction"/>, other than the elements that they contain
        /// </summary>
        /// <param name="oldElement">
        /// The <see cref="IInteraction"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IInteraction"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        public void Compare(IInteraction oldElement, IInteraction newElement, IComparisonContext comparisonContext)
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

            comparisonContext.CompareReference("classifierBehavior", oldElement.ClassifierBehavior, newElement.ClassifierBehavior, "ownedBehavior");
            comparisonContext.CompareReferences("covered", oldElement.Covered, newElement.Covered, false);
            comparisonContext.CompareValue("isAbstract", oldElement.IsAbstract, newElement.IsAbstract);
            comparisonContext.CompareValue("isActive", oldElement.IsActive, newElement.IsActive);
            comparisonContext.CompareValue("isFinalSpecialization", oldElement.IsFinalSpecialization, newElement.IsFinalSpecialization);
            comparisonContext.CompareValue("isLeaf", oldElement.IsLeaf, newElement.IsLeaf);
            comparisonContext.CompareValue("isReentrant", oldElement.IsReentrant, newElement.IsReentrant);
            comparisonContext.CompareValue("name", oldElement.Name, newElement.Name);
            comparisonContext.CompareOppositeReferences("powertypeExtent", "powertype", oldElement.PowertypeExtent, newElement.PowertypeExtent);
            comparisonContext.CompareReferences("redefinedBehavior", oldElement.RedefinedBehavior, newElement.RedefinedBehavior, false, "redefinedClassifier");
            comparisonContext.CompareReferences("redefinedClassifier", oldElement.RedefinedClassifier, newElement.RedefinedClassifier, false);
            comparisonContext.CompareReference("representation", oldElement.Representation, newElement.Representation, "collaborationUse");
            comparisonContext.CompareReference("specification", oldElement.Specification, newElement.Specification);
            comparisonContext.CompareOppositeReference("templateParameter", "parameteredElement", oldElement.TemplateParameter, newElement.TemplateParameter);
            comparisonContext.CompareReferences("useCases", oldElement.UseCases, newElement.UseCases, false);
            comparisonContext.CompareValue("visibility", oldElement.Visibility, newElement.Visibility);

            if (comparisonContext.IncludeDerivedProperties)
            {
                comparisonContext.CompareReference("context", oldElement.Context, newElement.Context);
                comparisonContext.CompareReferences("extension", oldElement.Extension, newElement.Extension, false);
                comparisonContext.CompareReferences("part", oldElement.Part, newElement.Part, false);
                comparisonContext.CompareValue("qualifiedName", oldElement.QualifiedName, newElement.QualifiedName);
                comparisonContext.CompareReferences("superClass", oldElement.SuperClass, newElement.SuperClass, false);
            }
        }

        /// <summary>
        /// Queries the composite properties of the <see cref="IInteraction"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IInteraction"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(IInteraction element)
        {
            yield return new CompositeProperty("action", element.Action, false, false);
            yield return new CompositeProperty("collaborationUse", element.CollaborationUse, false, false);
            yield return new CompositeProperty("elementImport", element.ElementImport, false, false);
            yield return new CompositeProperty("formalGate", element.FormalGate, false, false);
            yield return new CompositeProperty("fragment", element.Fragment, true, false);
            yield return new CompositeProperty("generalOrdering", element.GeneralOrdering, false, false);
            yield return new CompositeProperty("generalization", element.Generalization, false, false);
            yield return new CompositeProperty("interfaceRealization", element.InterfaceRealization, false, false);
            yield return new CompositeProperty("lifeline", element.Lifeline, false, false);
            yield return new CompositeProperty("message", element.Message, false, false);
            yield return new CompositeProperty("nameExpression", element.NameExpression, false, true);
            yield return new CompositeProperty("nestedClassifier", element.NestedClassifier, true, false);
            yield return new CompositeProperty("ownedAttribute", element.OwnedAttribute, true, false);
            yield return new CompositeProperty("ownedBehavior", element.OwnedBehavior, false, false);
            yield return new CompositeProperty("ownedComment", element.OwnedComment, false, false);
            yield return new CompositeProperty("ownedConnector", element.OwnedConnector, false, false);
            yield return new CompositeProperty("ownedOperation", element.OwnedOperation, true, false);
            yield return new CompositeProperty("ownedParameter", element.OwnedParameter, true, false);
            yield return new CompositeProperty("ownedParameterSet", element.OwnedParameterSet, false, false);
            yield return new CompositeProperty("ownedReception", element.OwnedReception, false, false);
            yield return new CompositeProperty("ownedRule", element.OwnedRule, false, false);
            yield return new CompositeProperty("ownedTemplateSignature", element.OwnedTemplateSignature, false, true);
            yield return new CompositeProperty("ownedUseCase", element.OwnedUseCase, false, false);
            yield return new CompositeProperty("packageImport", element.PackageImport, false, false);
            yield return new CompositeProperty("postcondition", element.Postcondition, false, false, "ownedRule");
            yield return new CompositeProperty("precondition", element.Precondition, false, false, "ownedRule");
            yield return new CompositeProperty("substitution", element.Substitution, false, false);
            yield return new CompositeProperty("templateBinding", element.TemplateBinding, false, false);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
