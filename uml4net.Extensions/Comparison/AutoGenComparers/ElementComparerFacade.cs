// -------------------------------------------------------------------------------------------------
// <copyright file="ElementComparerFacade.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ElementComparerFacade"/> is to compare two <see cref="IElement"/>s using the
    /// appropriate <see cref="IElementComparer{TElement}"/> based on the name of the metaclass
    /// </summary>
    [GeneratedCode("uml4net", "latest")]
    public class ElementComparerFacade : IElementComparerFacade
    {
        /// <summary>
        /// A dictionary that contains delegates to compare two <see cref="IElement"/>s based on the name of the metaclass
        /// </summary>
        private readonly Dictionary<string, Action<IElement, IElement, IComparisonContext>> comparerCache;

        /// <summary>
        /// A dictionary that contains delegates to query the composite properties of an <see cref="IElement"/> based on
        /// the name of the metaclass
        /// </summary>
        private readonly Dictionary<string, Func<IElement, IEnumerable<CompositeProperty>>> compositePropertiesCache;

        /// <summary>
        /// Initializes a new instance of the <see cref="ElementComparerFacade"/> class.
        /// </summary>
        public ElementComparerFacade()
        {
            this.comparerCache = new Dictionary<string, Action<IElement, IElement, IComparisonContext>>
            {
                ["Activity"] = (oldElement, newElement, comparisonContext) =>
                {
                    var activityComparer = new ActivityComparer();
                    activityComparer.Compare((IActivity)oldElement, (IActivity)newElement, comparisonContext);
                },
                ["ActivityFinalNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var activityFinalNodeComparer = new ActivityFinalNodeComparer();
                    activityFinalNodeComparer.Compare((IActivityFinalNode)oldElement, (IActivityFinalNode)newElement, comparisonContext);
                },
                ["ActivityParameterNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var activityParameterNodeComparer = new ActivityParameterNodeComparer();
                    activityParameterNodeComparer.Compare((IActivityParameterNode)oldElement, (IActivityParameterNode)newElement, comparisonContext);
                },
                ["ActivityPartition"] = (oldElement, newElement, comparisonContext) =>
                {
                    var activityPartitionComparer = new ActivityPartitionComparer();
                    activityPartitionComparer.Compare((IActivityPartition)oldElement, (IActivityPartition)newElement, comparisonContext);
                },
                ["CentralBufferNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var centralBufferNodeComparer = new CentralBufferNodeComparer();
                    centralBufferNodeComparer.Compare((ICentralBufferNode)oldElement, (ICentralBufferNode)newElement, comparisonContext);
                },
                ["ControlFlow"] = (oldElement, newElement, comparisonContext) =>
                {
                    var controlFlowComparer = new ControlFlowComparer();
                    controlFlowComparer.Compare((IControlFlow)oldElement, (IControlFlow)newElement, comparisonContext);
                },
                ["DataStoreNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var dataStoreNodeComparer = new DataStoreNodeComparer();
                    dataStoreNodeComparer.Compare((IDataStoreNode)oldElement, (IDataStoreNode)newElement, comparisonContext);
                },
                ["DecisionNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var decisionNodeComparer = new DecisionNodeComparer();
                    decisionNodeComparer.Compare((IDecisionNode)oldElement, (IDecisionNode)newElement, comparisonContext);
                },
                ["ExceptionHandler"] = (oldElement, newElement, comparisonContext) =>
                {
                    var exceptionHandlerComparer = new ExceptionHandlerComparer();
                    exceptionHandlerComparer.Compare((IExceptionHandler)oldElement, (IExceptionHandler)newElement, comparisonContext);
                },
                ["FlowFinalNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var flowFinalNodeComparer = new FlowFinalNodeComparer();
                    flowFinalNodeComparer.Compare((IFlowFinalNode)oldElement, (IFlowFinalNode)newElement, comparisonContext);
                },
                ["ForkNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var forkNodeComparer = new ForkNodeComparer();
                    forkNodeComparer.Compare((IForkNode)oldElement, (IForkNode)newElement, comparisonContext);
                },
                ["InitialNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var initialNodeComparer = new InitialNodeComparer();
                    initialNodeComparer.Compare((IInitialNode)oldElement, (IInitialNode)newElement, comparisonContext);
                },
                ["InterruptibleActivityRegion"] = (oldElement, newElement, comparisonContext) =>
                {
                    var interruptibleActivityRegionComparer = new InterruptibleActivityRegionComparer();
                    interruptibleActivityRegionComparer.Compare((IInterruptibleActivityRegion)oldElement, (IInterruptibleActivityRegion)newElement, comparisonContext);
                },
                ["JoinNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var joinNodeComparer = new JoinNodeComparer();
                    joinNodeComparer.Compare((IJoinNode)oldElement, (IJoinNode)newElement, comparisonContext);
                },
                ["MergeNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var mergeNodeComparer = new MergeNodeComparer();
                    mergeNodeComparer.Compare((IMergeNode)oldElement, (IMergeNode)newElement, comparisonContext);
                },
                ["ObjectFlow"] = (oldElement, newElement, comparisonContext) =>
                {
                    var objectFlowComparer = new ObjectFlowComparer();
                    objectFlowComparer.Compare((IObjectFlow)oldElement, (IObjectFlow)newElement, comparisonContext);
                },
                ["Variable"] = (oldElement, newElement, comparisonContext) =>
                {
                    var variableComparer = new VariableComparer();
                    variableComparer.Compare((IVariable)oldElement, (IVariable)newElement, comparisonContext);
                },
                ["Duration"] = (oldElement, newElement, comparisonContext) =>
                {
                    var durationComparer = new DurationComparer();
                    durationComparer.Compare((IDuration)oldElement, (IDuration)newElement, comparisonContext);
                },
                ["DurationConstraint"] = (oldElement, newElement, comparisonContext) =>
                {
                    var durationConstraintComparer = new DurationConstraintComparer();
                    durationConstraintComparer.Compare((IDurationConstraint)oldElement, (IDurationConstraint)newElement, comparisonContext);
                },
                ["DurationInterval"] = (oldElement, newElement, comparisonContext) =>
                {
                    var durationIntervalComparer = new DurationIntervalComparer();
                    durationIntervalComparer.Compare((IDurationInterval)oldElement, (IDurationInterval)newElement, comparisonContext);
                },
                ["DurationObservation"] = (oldElement, newElement, comparisonContext) =>
                {
                    var durationObservationComparer = new DurationObservationComparer();
                    durationObservationComparer.Compare((IDurationObservation)oldElement, (IDurationObservation)newElement, comparisonContext);
                },
                ["Expression"] = (oldElement, newElement, comparisonContext) =>
                {
                    var expressionComparer = new ExpressionComparer();
                    expressionComparer.Compare((IExpression)oldElement, (IExpression)newElement, comparisonContext);
                },
                ["Interval"] = (oldElement, newElement, comparisonContext) =>
                {
                    var intervalComparer = new IntervalComparer();
                    intervalComparer.Compare((IInterval)oldElement, (IInterval)newElement, comparisonContext);
                },
                ["IntervalConstraint"] = (oldElement, newElement, comparisonContext) =>
                {
                    var intervalConstraintComparer = new IntervalConstraintComparer();
                    intervalConstraintComparer.Compare((IIntervalConstraint)oldElement, (IIntervalConstraint)newElement, comparisonContext);
                },
                ["LiteralBoolean"] = (oldElement, newElement, comparisonContext) =>
                {
                    var literalBooleanComparer = new LiteralBooleanComparer();
                    literalBooleanComparer.Compare((ILiteralBoolean)oldElement, (ILiteralBoolean)newElement, comparisonContext);
                },
                ["LiteralInteger"] = (oldElement, newElement, comparisonContext) =>
                {
                    var literalIntegerComparer = new LiteralIntegerComparer();
                    literalIntegerComparer.Compare((ILiteralInteger)oldElement, (ILiteralInteger)newElement, comparisonContext);
                },
                ["LiteralNull"] = (oldElement, newElement, comparisonContext) =>
                {
                    var literalNullComparer = new LiteralNullComparer();
                    literalNullComparer.Compare((ILiteralNull)oldElement, (ILiteralNull)newElement, comparisonContext);
                },
                ["LiteralReal"] = (oldElement, newElement, comparisonContext) =>
                {
                    var literalRealComparer = new LiteralRealComparer();
                    literalRealComparer.Compare((ILiteralReal)oldElement, (ILiteralReal)newElement, comparisonContext);
                },
                ["LiteralString"] = (oldElement, newElement, comparisonContext) =>
                {
                    var literalStringComparer = new LiteralStringComparer();
                    literalStringComparer.Compare((ILiteralString)oldElement, (ILiteralString)newElement, comparisonContext);
                },
                ["LiteralUnlimitedNatural"] = (oldElement, newElement, comparisonContext) =>
                {
                    var literalUnlimitedNaturalComparer = new LiteralUnlimitedNaturalComparer();
                    literalUnlimitedNaturalComparer.Compare((ILiteralUnlimitedNatural)oldElement, (ILiteralUnlimitedNatural)newElement, comparisonContext);
                },
                ["OpaqueExpression"] = (oldElement, newElement, comparisonContext) =>
                {
                    var opaqueExpressionComparer = new OpaqueExpressionComparer();
                    opaqueExpressionComparer.Compare((IOpaqueExpression)oldElement, (IOpaqueExpression)newElement, comparisonContext);
                },
                ["StringExpression"] = (oldElement, newElement, comparisonContext) =>
                {
                    var stringExpressionComparer = new StringExpressionComparer();
                    stringExpressionComparer.Compare((IStringExpression)oldElement, (IStringExpression)newElement, comparisonContext);
                },
                ["TimeConstraint"] = (oldElement, newElement, comparisonContext) =>
                {
                    var timeConstraintComparer = new TimeConstraintComparer();
                    timeConstraintComparer.Compare((ITimeConstraint)oldElement, (ITimeConstraint)newElement, comparisonContext);
                },
                ["TimeExpression"] = (oldElement, newElement, comparisonContext) =>
                {
                    var timeExpressionComparer = new TimeExpressionComparer();
                    timeExpressionComparer.Compare((ITimeExpression)oldElement, (ITimeExpression)newElement, comparisonContext);
                },
                ["TimeInterval"] = (oldElement, newElement, comparisonContext) =>
                {
                    var timeIntervalComparer = new TimeIntervalComparer();
                    timeIntervalComparer.Compare((ITimeInterval)oldElement, (ITimeInterval)newElement, comparisonContext);
                },
                ["TimeObservation"] = (oldElement, newElement, comparisonContext) =>
                {
                    var timeObservationComparer = new TimeObservationComparer();
                    timeObservationComparer.Compare((ITimeObservation)oldElement, (ITimeObservation)newElement, comparisonContext);
                },
                ["Actor"] = (oldElement, newElement, comparisonContext) =>
                {
                    var actorComparer = new ActorComparer();
                    actorComparer.Compare((IActor)oldElement, (IActor)newElement, comparisonContext);
                },
                ["Extend"] = (oldElement, newElement, comparisonContext) =>
                {
                    var extendComparer = new ExtendComparer();
                    extendComparer.Compare((IExtend)oldElement, (IExtend)newElement, comparisonContext);
                },
                ["ExtensionPoint"] = (oldElement, newElement, comparisonContext) =>
                {
                    var extensionPointComparer = new ExtensionPointComparer();
                    extensionPointComparer.Compare((IExtensionPoint)oldElement, (IExtensionPoint)newElement, comparisonContext);
                },
                ["Include"] = (oldElement, newElement, comparisonContext) =>
                {
                    var includeComparer = new IncludeComparer();
                    includeComparer.Compare((IInclude)oldElement, (IInclude)newElement, comparisonContext);
                },
                ["UseCase"] = (oldElement, newElement, comparisonContext) =>
                {
                    var useCaseComparer = new UseCaseComparer();
                    useCaseComparer.Compare((IUseCase)oldElement, (IUseCase)newElement, comparisonContext);
                },
                ["Association"] = (oldElement, newElement, comparisonContext) =>
                {
                    var associationComparer = new AssociationComparer();
                    associationComparer.Compare((IAssociation)oldElement, (IAssociation)newElement, comparisonContext);
                },
                ["AssociationClass"] = (oldElement, newElement, comparisonContext) =>
                {
                    var associationClassComparer = new AssociationClassComparer();
                    associationClassComparer.Compare((IAssociationClass)oldElement, (IAssociationClass)newElement, comparisonContext);
                },
                ["Class"] = (oldElement, newElement, comparisonContext) =>
                {
                    var classComparer = new ClassComparer();
                    classComparer.Compare((IClass)oldElement, (IClass)newElement, comparisonContext);
                },
                ["Collaboration"] = (oldElement, newElement, comparisonContext) =>
                {
                    var collaborationComparer = new CollaborationComparer();
                    collaborationComparer.Compare((ICollaboration)oldElement, (ICollaboration)newElement, comparisonContext);
                },
                ["CollaborationUse"] = (oldElement, newElement, comparisonContext) =>
                {
                    var collaborationUseComparer = new CollaborationUseComparer();
                    collaborationUseComparer.Compare((ICollaborationUse)oldElement, (ICollaborationUse)newElement, comparisonContext);
                },
                ["Component"] = (oldElement, newElement, comparisonContext) =>
                {
                    var componentComparer = new ComponentComparer();
                    componentComparer.Compare((IComponent)oldElement, (IComponent)newElement, comparisonContext);
                },
                ["ComponentRealization"] = (oldElement, newElement, comparisonContext) =>
                {
                    var componentRealizationComparer = new ComponentRealizationComparer();
                    componentRealizationComparer.Compare((IComponentRealization)oldElement, (IComponentRealization)newElement, comparisonContext);
                },
                ["ConnectableElementTemplateParameter"] = (oldElement, newElement, comparisonContext) =>
                {
                    var connectableElementTemplateParameterComparer = new ConnectableElementTemplateParameterComparer();
                    connectableElementTemplateParameterComparer.Compare((IConnectableElementTemplateParameter)oldElement, (IConnectableElementTemplateParameter)newElement, comparisonContext);
                },
                ["Connector"] = (oldElement, newElement, comparisonContext) =>
                {
                    var connectorComparer = new ConnectorComparer();
                    connectorComparer.Compare((IConnector)oldElement, (IConnector)newElement, comparisonContext);
                },
                ["ConnectorEnd"] = (oldElement, newElement, comparisonContext) =>
                {
                    var connectorEndComparer = new ConnectorEndComparer();
                    connectorEndComparer.Compare((IConnectorEnd)oldElement, (IConnectorEnd)newElement, comparisonContext);
                },
                ["Port"] = (oldElement, newElement, comparisonContext) =>
                {
                    var portComparer = new PortComparer();
                    portComparer.Compare((IPort)oldElement, (IPort)newElement, comparisonContext);
                },
                ["ConnectionPointReference"] = (oldElement, newElement, comparisonContext) =>
                {
                    var connectionPointReferenceComparer = new ConnectionPointReferenceComparer();
                    connectionPointReferenceComparer.Compare((IConnectionPointReference)oldElement, (IConnectionPointReference)newElement, comparisonContext);
                },
                ["FinalState"] = (oldElement, newElement, comparisonContext) =>
                {
                    var finalStateComparer = new FinalStateComparer();
                    finalStateComparer.Compare((IFinalState)oldElement, (IFinalState)newElement, comparisonContext);
                },
                ["ProtocolConformance"] = (oldElement, newElement, comparisonContext) =>
                {
                    var protocolConformanceComparer = new ProtocolConformanceComparer();
                    protocolConformanceComparer.Compare((IProtocolConformance)oldElement, (IProtocolConformance)newElement, comparisonContext);
                },
                ["ProtocolStateMachine"] = (oldElement, newElement, comparisonContext) =>
                {
                    var protocolStateMachineComparer = new ProtocolStateMachineComparer();
                    protocolStateMachineComparer.Compare((IProtocolStateMachine)oldElement, (IProtocolStateMachine)newElement, comparisonContext);
                },
                ["ProtocolTransition"] = (oldElement, newElement, comparisonContext) =>
                {
                    var protocolTransitionComparer = new ProtocolTransitionComparer();
                    protocolTransitionComparer.Compare((IProtocolTransition)oldElement, (IProtocolTransition)newElement, comparisonContext);
                },
                ["Pseudostate"] = (oldElement, newElement, comparisonContext) =>
                {
                    var pseudostateComparer = new PseudostateComparer();
                    pseudostateComparer.Compare((IPseudostate)oldElement, (IPseudostate)newElement, comparisonContext);
                },
                ["Region"] = (oldElement, newElement, comparisonContext) =>
                {
                    var regionComparer = new RegionComparer();
                    regionComparer.Compare((IRegion)oldElement, (IRegion)newElement, comparisonContext);
                },
                ["State"] = (oldElement, newElement, comparisonContext) =>
                {
                    var stateComparer = new StateComparer();
                    stateComparer.Compare((IState)oldElement, (IState)newElement, comparisonContext);
                },
                ["StateMachine"] = (oldElement, newElement, comparisonContext) =>
                {
                    var stateMachineComparer = new StateMachineComparer();
                    stateMachineComparer.Compare((IStateMachine)oldElement, (IStateMachine)newElement, comparisonContext);
                },
                ["Transition"] = (oldElement, newElement, comparisonContext) =>
                {
                    var transitionComparer = new TransitionComparer();
                    transitionComparer.Compare((ITransition)oldElement, (ITransition)newElement, comparisonContext);
                },
                ["DataType"] = (oldElement, newElement, comparisonContext) =>
                {
                    var dataTypeComparer = new DataTypeComparer();
                    dataTypeComparer.Compare((IDataType)oldElement, (IDataType)newElement, comparisonContext);
                },
                ["Enumeration"] = (oldElement, newElement, comparisonContext) =>
                {
                    var enumerationComparer = new EnumerationComparer();
                    enumerationComparer.Compare((IEnumeration)oldElement, (IEnumeration)newElement, comparisonContext);
                },
                ["EnumerationLiteral"] = (oldElement, newElement, comparisonContext) =>
                {
                    var enumerationLiteralComparer = new EnumerationLiteralComparer();
                    enumerationLiteralComparer.Compare((IEnumerationLiteral)oldElement, (IEnumerationLiteral)newElement, comparisonContext);
                },
                ["Interface"] = (oldElement, newElement, comparisonContext) =>
                {
                    var interfaceComparer = new InterfaceComparer();
                    interfaceComparer.Compare((IInterface)oldElement, (IInterface)newElement, comparisonContext);
                },
                ["InterfaceRealization"] = (oldElement, newElement, comparisonContext) =>
                {
                    var interfaceRealizationComparer = new InterfaceRealizationComparer();
                    interfaceRealizationComparer.Compare((IInterfaceRealization)oldElement, (IInterfaceRealization)newElement, comparisonContext);
                },
                ["PrimitiveType"] = (oldElement, newElement, comparisonContext) =>
                {
                    var primitiveTypeComparer = new PrimitiveTypeComparer();
                    primitiveTypeComparer.Compare((IPrimitiveType)oldElement, (IPrimitiveType)newElement, comparisonContext);
                },
                ["Reception"] = (oldElement, newElement, comparisonContext) =>
                {
                    var receptionComparer = new ReceptionComparer();
                    receptionComparer.Compare((IReception)oldElement, (IReception)newElement, comparisonContext);
                },
                ["Signal"] = (oldElement, newElement, comparisonContext) =>
                {
                    var signalComparer = new SignalComparer();
                    signalComparer.Compare((ISignal)oldElement, (ISignal)newElement, comparisonContext);
                },
                ["Extension"] = (oldElement, newElement, comparisonContext) =>
                {
                    var extensionComparer = new ExtensionComparer();
                    extensionComparer.Compare((IExtension)oldElement, (IExtension)newElement, comparisonContext);
                },
                ["ExtensionEnd"] = (oldElement, newElement, comparisonContext) =>
                {
                    var extensionEndComparer = new ExtensionEndComparer();
                    extensionEndComparer.Compare((IExtensionEnd)oldElement, (IExtensionEnd)newElement, comparisonContext);
                },
                ["Image"] = (oldElement, newElement, comparisonContext) =>
                {
                    var imageComparer = new ImageComparer();
                    imageComparer.Compare((IImage)oldElement, (IImage)newElement, comparisonContext);
                },
                ["Model"] = (oldElement, newElement, comparisonContext) =>
                {
                    var modelComparer = new ModelComparer();
                    modelComparer.Compare((IModel)oldElement, (IModel)newElement, comparisonContext);
                },
                ["Package"] = (oldElement, newElement, comparisonContext) =>
                {
                    var packageComparer = new PackageComparer();
                    packageComparer.Compare((IPackage)oldElement, (IPackage)newElement, comparisonContext);
                },
                ["PackageMerge"] = (oldElement, newElement, comparisonContext) =>
                {
                    var packageMergeComparer = new PackageMergeComparer();
                    packageMergeComparer.Compare((IPackageMerge)oldElement, (IPackageMerge)newElement, comparisonContext);
                },
                ["Profile"] = (oldElement, newElement, comparisonContext) =>
                {
                    var profileComparer = new ProfileComparer();
                    profileComparer.Compare((IProfile)oldElement, (IProfile)newElement, comparisonContext);
                },
                ["ProfileApplication"] = (oldElement, newElement, comparisonContext) =>
                {
                    var profileApplicationComparer = new ProfileApplicationComparer();
                    profileApplicationComparer.Compare((IProfileApplication)oldElement, (IProfileApplication)newElement, comparisonContext);
                },
                ["Stereotype"] = (oldElement, newElement, comparisonContext) =>
                {
                    var stereotypeComparer = new StereotypeComparer();
                    stereotypeComparer.Compare((IStereotype)oldElement, (IStereotype)newElement, comparisonContext);
                },
                ["ActionExecutionSpecification"] = (oldElement, newElement, comparisonContext) =>
                {
                    var actionExecutionSpecificationComparer = new ActionExecutionSpecificationComparer();
                    actionExecutionSpecificationComparer.Compare((IActionExecutionSpecification)oldElement, (IActionExecutionSpecification)newElement, comparisonContext);
                },
                ["BehaviorExecutionSpecification"] = (oldElement, newElement, comparisonContext) =>
                {
                    var behaviorExecutionSpecificationComparer = new BehaviorExecutionSpecificationComparer();
                    behaviorExecutionSpecificationComparer.Compare((IBehaviorExecutionSpecification)oldElement, (IBehaviorExecutionSpecification)newElement, comparisonContext);
                },
                ["CombinedFragment"] = (oldElement, newElement, comparisonContext) =>
                {
                    var combinedFragmentComparer = new CombinedFragmentComparer();
                    combinedFragmentComparer.Compare((ICombinedFragment)oldElement, (ICombinedFragment)newElement, comparisonContext);
                },
                ["ConsiderIgnoreFragment"] = (oldElement, newElement, comparisonContext) =>
                {
                    var considerIgnoreFragmentComparer = new ConsiderIgnoreFragmentComparer();
                    considerIgnoreFragmentComparer.Compare((IConsiderIgnoreFragment)oldElement, (IConsiderIgnoreFragment)newElement, comparisonContext);
                },
                ["Continuation"] = (oldElement, newElement, comparisonContext) =>
                {
                    var continuationComparer = new ContinuationComparer();
                    continuationComparer.Compare((IContinuation)oldElement, (IContinuation)newElement, comparisonContext);
                },
                ["DestructionOccurrenceSpecification"] = (oldElement, newElement, comparisonContext) =>
                {
                    var destructionOccurrenceSpecificationComparer = new DestructionOccurrenceSpecificationComparer();
                    destructionOccurrenceSpecificationComparer.Compare((IDestructionOccurrenceSpecification)oldElement, (IDestructionOccurrenceSpecification)newElement, comparisonContext);
                },
                ["ExecutionOccurrenceSpecification"] = (oldElement, newElement, comparisonContext) =>
                {
                    var executionOccurrenceSpecificationComparer = new ExecutionOccurrenceSpecificationComparer();
                    executionOccurrenceSpecificationComparer.Compare((IExecutionOccurrenceSpecification)oldElement, (IExecutionOccurrenceSpecification)newElement, comparisonContext);
                },
                ["Gate"] = (oldElement, newElement, comparisonContext) =>
                {
                    var gateComparer = new GateComparer();
                    gateComparer.Compare((IGate)oldElement, (IGate)newElement, comparisonContext);
                },
                ["GeneralOrdering"] = (oldElement, newElement, comparisonContext) =>
                {
                    var generalOrderingComparer = new GeneralOrderingComparer();
                    generalOrderingComparer.Compare((IGeneralOrdering)oldElement, (IGeneralOrdering)newElement, comparisonContext);
                },
                ["Interaction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var interactionComparer = new InteractionComparer();
                    interactionComparer.Compare((IInteraction)oldElement, (IInteraction)newElement, comparisonContext);
                },
                ["InteractionConstraint"] = (oldElement, newElement, comparisonContext) =>
                {
                    var interactionConstraintComparer = new InteractionConstraintComparer();
                    interactionConstraintComparer.Compare((IInteractionConstraint)oldElement, (IInteractionConstraint)newElement, comparisonContext);
                },
                ["InteractionOperand"] = (oldElement, newElement, comparisonContext) =>
                {
                    var interactionOperandComparer = new InteractionOperandComparer();
                    interactionOperandComparer.Compare((IInteractionOperand)oldElement, (IInteractionOperand)newElement, comparisonContext);
                },
                ["InteractionUse"] = (oldElement, newElement, comparisonContext) =>
                {
                    var interactionUseComparer = new InteractionUseComparer();
                    interactionUseComparer.Compare((IInteractionUse)oldElement, (IInteractionUse)newElement, comparisonContext);
                },
                ["Lifeline"] = (oldElement, newElement, comparisonContext) =>
                {
                    var lifelineComparer = new LifelineComparer();
                    lifelineComparer.Compare((ILifeline)oldElement, (ILifeline)newElement, comparisonContext);
                },
                ["Message"] = (oldElement, newElement, comparisonContext) =>
                {
                    var messageComparer = new MessageComparer();
                    messageComparer.Compare((IMessage)oldElement, (IMessage)newElement, comparisonContext);
                },
                ["MessageOccurrenceSpecification"] = (oldElement, newElement, comparisonContext) =>
                {
                    var messageOccurrenceSpecificationComparer = new MessageOccurrenceSpecificationComparer();
                    messageOccurrenceSpecificationComparer.Compare((IMessageOccurrenceSpecification)oldElement, (IMessageOccurrenceSpecification)newElement, comparisonContext);
                },
                ["OccurrenceSpecification"] = (oldElement, newElement, comparisonContext) =>
                {
                    var occurrenceSpecificationComparer = new OccurrenceSpecificationComparer();
                    occurrenceSpecificationComparer.Compare((IOccurrenceSpecification)oldElement, (IOccurrenceSpecification)newElement, comparisonContext);
                },
                ["PartDecomposition"] = (oldElement, newElement, comparisonContext) =>
                {
                    var partDecompositionComparer = new PartDecompositionComparer();
                    partDecompositionComparer.Compare((IPartDecomposition)oldElement, (IPartDecomposition)newElement, comparisonContext);
                },
                ["StateInvariant"] = (oldElement, newElement, comparisonContext) =>
                {
                    var stateInvariantComparer = new StateInvariantComparer();
                    stateInvariantComparer.Compare((IStateInvariant)oldElement, (IStateInvariant)newElement, comparisonContext);
                },
                ["InformationFlow"] = (oldElement, newElement, comparisonContext) =>
                {
                    var informationFlowComparer = new InformationFlowComparer();
                    informationFlowComparer.Compare((IInformationFlow)oldElement, (IInformationFlow)newElement, comparisonContext);
                },
                ["InformationItem"] = (oldElement, newElement, comparisonContext) =>
                {
                    var informationItemComparer = new InformationItemComparer();
                    informationItemComparer.Compare((IInformationItem)oldElement, (IInformationItem)newElement, comparisonContext);
                },
                ["Artifact"] = (oldElement, newElement, comparisonContext) =>
                {
                    var artifactComparer = new ArtifactComparer();
                    artifactComparer.Compare((IArtifact)oldElement, (IArtifact)newElement, comparisonContext);
                },
                ["CommunicationPath"] = (oldElement, newElement, comparisonContext) =>
                {
                    var communicationPathComparer = new CommunicationPathComparer();
                    communicationPathComparer.Compare((ICommunicationPath)oldElement, (ICommunicationPath)newElement, comparisonContext);
                },
                ["Deployment"] = (oldElement, newElement, comparisonContext) =>
                {
                    var deploymentComparer = new DeploymentComparer();
                    deploymentComparer.Compare((IDeployment)oldElement, (IDeployment)newElement, comparisonContext);
                },
                ["DeploymentSpecification"] = (oldElement, newElement, comparisonContext) =>
                {
                    var deploymentSpecificationComparer = new DeploymentSpecificationComparer();
                    deploymentSpecificationComparer.Compare((IDeploymentSpecification)oldElement, (IDeploymentSpecification)newElement, comparisonContext);
                },
                ["Device"] = (oldElement, newElement, comparisonContext) =>
                {
                    var deviceComparer = new DeviceComparer();
                    deviceComparer.Compare((IDevice)oldElement, (IDevice)newElement, comparisonContext);
                },
                ["ExecutionEnvironment"] = (oldElement, newElement, comparisonContext) =>
                {
                    var executionEnvironmentComparer = new ExecutionEnvironmentComparer();
                    executionEnvironmentComparer.Compare((IExecutionEnvironment)oldElement, (IExecutionEnvironment)newElement, comparisonContext);
                },
                ["Manifestation"] = (oldElement, newElement, comparisonContext) =>
                {
                    var manifestationComparer = new ManifestationComparer();
                    manifestationComparer.Compare((IManifestation)oldElement, (IManifestation)newElement, comparisonContext);
                },
                ["Node"] = (oldElement, newElement, comparisonContext) =>
                {
                    var nodeComparer = new NodeComparer();
                    nodeComparer.Compare((INode)oldElement, (INode)newElement, comparisonContext);
                },
                ["Abstraction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var abstractionComparer = new AbstractionComparer();
                    abstractionComparer.Compare((IAbstraction)oldElement, (IAbstraction)newElement, comparisonContext);
                },
                ["Comment"] = (oldElement, newElement, comparisonContext) =>
                {
                    var commentComparer = new CommentComparer();
                    commentComparer.Compare((IComment)oldElement, (IComment)newElement, comparisonContext);
                },
                ["Constraint"] = (oldElement, newElement, comparisonContext) =>
                {
                    var constraintComparer = new ConstraintComparer();
                    constraintComparer.Compare((IConstraint)oldElement, (IConstraint)newElement, comparisonContext);
                },
                ["Dependency"] = (oldElement, newElement, comparisonContext) =>
                {
                    var dependencyComparer = new DependencyComparer();
                    dependencyComparer.Compare((IDependency)oldElement, (IDependency)newElement, comparisonContext);
                },
                ["ElementImport"] = (oldElement, newElement, comparisonContext) =>
                {
                    var elementImportComparer = new ElementImportComparer();
                    elementImportComparer.Compare((IElementImport)oldElement, (IElementImport)newElement, comparisonContext);
                },
                ["PackageImport"] = (oldElement, newElement, comparisonContext) =>
                {
                    var packageImportComparer = new PackageImportComparer();
                    packageImportComparer.Compare((IPackageImport)oldElement, (IPackageImport)newElement, comparisonContext);
                },
                ["Realization"] = (oldElement, newElement, comparisonContext) =>
                {
                    var realizationComparer = new RealizationComparer();
                    realizationComparer.Compare((IRealization)oldElement, (IRealization)newElement, comparisonContext);
                },
                ["TemplateBinding"] = (oldElement, newElement, comparisonContext) =>
                {
                    var templateBindingComparer = new TemplateBindingComparer();
                    templateBindingComparer.Compare((ITemplateBinding)oldElement, (ITemplateBinding)newElement, comparisonContext);
                },
                ["TemplateParameter"] = (oldElement, newElement, comparisonContext) =>
                {
                    var templateParameterComparer = new TemplateParameterComparer();
                    templateParameterComparer.Compare((ITemplateParameter)oldElement, (ITemplateParameter)newElement, comparisonContext);
                },
                ["TemplateParameterSubstitution"] = (oldElement, newElement, comparisonContext) =>
                {
                    var templateParameterSubstitutionComparer = new TemplateParameterSubstitutionComparer();
                    templateParameterSubstitutionComparer.Compare((ITemplateParameterSubstitution)oldElement, (ITemplateParameterSubstitution)newElement, comparisonContext);
                },
                ["TemplateSignature"] = (oldElement, newElement, comparisonContext) =>
                {
                    var templateSignatureComparer = new TemplateSignatureComparer();
                    templateSignatureComparer.Compare((ITemplateSignature)oldElement, (ITemplateSignature)newElement, comparisonContext);
                },
                ["Usage"] = (oldElement, newElement, comparisonContext) =>
                {
                    var usageComparer = new UsageComparer();
                    usageComparer.Compare((IUsage)oldElement, (IUsage)newElement, comparisonContext);
                },
                ["AnyReceiveEvent"] = (oldElement, newElement, comparisonContext) =>
                {
                    var anyReceiveEventComparer = new AnyReceiveEventComparer();
                    anyReceiveEventComparer.Compare((IAnyReceiveEvent)oldElement, (IAnyReceiveEvent)newElement, comparisonContext);
                },
                ["CallEvent"] = (oldElement, newElement, comparisonContext) =>
                {
                    var callEventComparer = new CallEventComparer();
                    callEventComparer.Compare((ICallEvent)oldElement, (ICallEvent)newElement, comparisonContext);
                },
                ["ChangeEvent"] = (oldElement, newElement, comparisonContext) =>
                {
                    var changeEventComparer = new ChangeEventComparer();
                    changeEventComparer.Compare((IChangeEvent)oldElement, (IChangeEvent)newElement, comparisonContext);
                },
                ["FunctionBehavior"] = (oldElement, newElement, comparisonContext) =>
                {
                    var functionBehaviorComparer = new FunctionBehaviorComparer();
                    functionBehaviorComparer.Compare((IFunctionBehavior)oldElement, (IFunctionBehavior)newElement, comparisonContext);
                },
                ["OpaqueBehavior"] = (oldElement, newElement, comparisonContext) =>
                {
                    var opaqueBehaviorComparer = new OpaqueBehaviorComparer();
                    opaqueBehaviorComparer.Compare((IOpaqueBehavior)oldElement, (IOpaqueBehavior)newElement, comparisonContext);
                },
                ["SignalEvent"] = (oldElement, newElement, comparisonContext) =>
                {
                    var signalEventComparer = new SignalEventComparer();
                    signalEventComparer.Compare((ISignalEvent)oldElement, (ISignalEvent)newElement, comparisonContext);
                },
                ["TimeEvent"] = (oldElement, newElement, comparisonContext) =>
                {
                    var timeEventComparer = new TimeEventComparer();
                    timeEventComparer.Compare((ITimeEvent)oldElement, (ITimeEvent)newElement, comparisonContext);
                },
                ["Trigger"] = (oldElement, newElement, comparisonContext) =>
                {
                    var triggerComparer = new TriggerComparer();
                    triggerComparer.Compare((ITrigger)oldElement, (ITrigger)newElement, comparisonContext);
                },
                ["Substitution"] = (oldElement, newElement, comparisonContext) =>
                {
                    var substitutionComparer = new SubstitutionComparer();
                    substitutionComparer.Compare((ISubstitution)oldElement, (ISubstitution)newElement, comparisonContext);
                },
                ["ClassifierTemplateParameter"] = (oldElement, newElement, comparisonContext) =>
                {
                    var classifierTemplateParameterComparer = new ClassifierTemplateParameterComparer();
                    classifierTemplateParameterComparer.Compare((IClassifierTemplateParameter)oldElement, (IClassifierTemplateParameter)newElement, comparisonContext);
                },
                ["Generalization"] = (oldElement, newElement, comparisonContext) =>
                {
                    var generalizationComparer = new GeneralizationComparer();
                    generalizationComparer.Compare((IGeneralization)oldElement, (IGeneralization)newElement, comparisonContext);
                },
                ["GeneralizationSet"] = (oldElement, newElement, comparisonContext) =>
                {
                    var generalizationSetComparer = new GeneralizationSetComparer();
                    generalizationSetComparer.Compare((IGeneralizationSet)oldElement, (IGeneralizationSet)newElement, comparisonContext);
                },
                ["InstanceSpecification"] = (oldElement, newElement, comparisonContext) =>
                {
                    var instanceSpecificationComparer = new InstanceSpecificationComparer();
                    instanceSpecificationComparer.Compare((IInstanceSpecification)oldElement, (IInstanceSpecification)newElement, comparisonContext);
                },
                ["InstanceValue"] = (oldElement, newElement, comparisonContext) =>
                {
                    var instanceValueComparer = new InstanceValueComparer();
                    instanceValueComparer.Compare((IInstanceValue)oldElement, (IInstanceValue)newElement, comparisonContext);
                },
                ["Operation"] = (oldElement, newElement, comparisonContext) =>
                {
                    var operationComparer = new OperationComparer();
                    operationComparer.Compare((IOperation)oldElement, (IOperation)newElement, comparisonContext);
                },
                ["OperationTemplateParameter"] = (oldElement, newElement, comparisonContext) =>
                {
                    var operationTemplateParameterComparer = new OperationTemplateParameterComparer();
                    operationTemplateParameterComparer.Compare((IOperationTemplateParameter)oldElement, (IOperationTemplateParameter)newElement, comparisonContext);
                },
                ["Parameter"] = (oldElement, newElement, comparisonContext) =>
                {
                    var parameterComparer = new ParameterComparer();
                    parameterComparer.Compare((IParameter)oldElement, (IParameter)newElement, comparisonContext);
                },
                ["ParameterSet"] = (oldElement, newElement, comparisonContext) =>
                {
                    var parameterSetComparer = new ParameterSetComparer();
                    parameterSetComparer.Compare((IParameterSet)oldElement, (IParameterSet)newElement, comparisonContext);
                },
                ["Property"] = (oldElement, newElement, comparisonContext) =>
                {
                    var propertyComparer = new PropertyComparer();
                    propertyComparer.Compare((IProperty)oldElement, (IProperty)newElement, comparisonContext);
                },
                ["RedefinableTemplateSignature"] = (oldElement, newElement, comparisonContext) =>
                {
                    var redefinableTemplateSignatureComparer = new RedefinableTemplateSignatureComparer();
                    redefinableTemplateSignatureComparer.Compare((IRedefinableTemplateSignature)oldElement, (IRedefinableTemplateSignature)newElement, comparisonContext);
                },
                ["Slot"] = (oldElement, newElement, comparisonContext) =>
                {
                    var slotComparer = new SlotComparer();
                    slotComparer.Compare((ISlot)oldElement, (ISlot)newElement, comparisonContext);
                },
                ["ValueSpecificationAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var valueSpecificationActionComparer = new ValueSpecificationActionComparer();
                    valueSpecificationActionComparer.Compare((IValueSpecificationAction)oldElement, (IValueSpecificationAction)newElement, comparisonContext);
                },
                ["AcceptCallAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var acceptCallActionComparer = new AcceptCallActionComparer();
                    acceptCallActionComparer.Compare((IAcceptCallAction)oldElement, (IAcceptCallAction)newElement, comparisonContext);
                },
                ["AcceptEventAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var acceptEventActionComparer = new AcceptEventActionComparer();
                    acceptEventActionComparer.Compare((IAcceptEventAction)oldElement, (IAcceptEventAction)newElement, comparisonContext);
                },
                ["ActionInputPin"] = (oldElement, newElement, comparisonContext) =>
                {
                    var actionInputPinComparer = new ActionInputPinComparer();
                    actionInputPinComparer.Compare((IActionInputPin)oldElement, (IActionInputPin)newElement, comparisonContext);
                },
                ["AddStructuralFeatureValueAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var addStructuralFeatureValueActionComparer = new AddStructuralFeatureValueActionComparer();
                    addStructuralFeatureValueActionComparer.Compare((IAddStructuralFeatureValueAction)oldElement, (IAddStructuralFeatureValueAction)newElement, comparisonContext);
                },
                ["AddVariableValueAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var addVariableValueActionComparer = new AddVariableValueActionComparer();
                    addVariableValueActionComparer.Compare((IAddVariableValueAction)oldElement, (IAddVariableValueAction)newElement, comparisonContext);
                },
                ["BroadcastSignalAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var broadcastSignalActionComparer = new BroadcastSignalActionComparer();
                    broadcastSignalActionComparer.Compare((IBroadcastSignalAction)oldElement, (IBroadcastSignalAction)newElement, comparisonContext);
                },
                ["CallBehaviorAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var callBehaviorActionComparer = new CallBehaviorActionComparer();
                    callBehaviorActionComparer.Compare((ICallBehaviorAction)oldElement, (ICallBehaviorAction)newElement, comparisonContext);
                },
                ["CallOperationAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var callOperationActionComparer = new CallOperationActionComparer();
                    callOperationActionComparer.Compare((ICallOperationAction)oldElement, (ICallOperationAction)newElement, comparisonContext);
                },
                ["Clause"] = (oldElement, newElement, comparisonContext) =>
                {
                    var clauseComparer = new ClauseComparer();
                    clauseComparer.Compare((IClause)oldElement, (IClause)newElement, comparisonContext);
                },
                ["ClearAssociationAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var clearAssociationActionComparer = new ClearAssociationActionComparer();
                    clearAssociationActionComparer.Compare((IClearAssociationAction)oldElement, (IClearAssociationAction)newElement, comparisonContext);
                },
                ["ClearStructuralFeatureAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var clearStructuralFeatureActionComparer = new ClearStructuralFeatureActionComparer();
                    clearStructuralFeatureActionComparer.Compare((IClearStructuralFeatureAction)oldElement, (IClearStructuralFeatureAction)newElement, comparisonContext);
                },
                ["ClearVariableAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var clearVariableActionComparer = new ClearVariableActionComparer();
                    clearVariableActionComparer.Compare((IClearVariableAction)oldElement, (IClearVariableAction)newElement, comparisonContext);
                },
                ["ConditionalNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var conditionalNodeComparer = new ConditionalNodeComparer();
                    conditionalNodeComparer.Compare((IConditionalNode)oldElement, (IConditionalNode)newElement, comparisonContext);
                },
                ["CreateLinkAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var createLinkActionComparer = new CreateLinkActionComparer();
                    createLinkActionComparer.Compare((ICreateLinkAction)oldElement, (ICreateLinkAction)newElement, comparisonContext);
                },
                ["CreateLinkObjectAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var createLinkObjectActionComparer = new CreateLinkObjectActionComparer();
                    createLinkObjectActionComparer.Compare((ICreateLinkObjectAction)oldElement, (ICreateLinkObjectAction)newElement, comparisonContext);
                },
                ["CreateObjectAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var createObjectActionComparer = new CreateObjectActionComparer();
                    createObjectActionComparer.Compare((ICreateObjectAction)oldElement, (ICreateObjectAction)newElement, comparisonContext);
                },
                ["DestroyLinkAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var destroyLinkActionComparer = new DestroyLinkActionComparer();
                    destroyLinkActionComparer.Compare((IDestroyLinkAction)oldElement, (IDestroyLinkAction)newElement, comparisonContext);
                },
                ["DestroyObjectAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var destroyObjectActionComparer = new DestroyObjectActionComparer();
                    destroyObjectActionComparer.Compare((IDestroyObjectAction)oldElement, (IDestroyObjectAction)newElement, comparisonContext);
                },
                ["ExpansionNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var expansionNodeComparer = new ExpansionNodeComparer();
                    expansionNodeComparer.Compare((IExpansionNode)oldElement, (IExpansionNode)newElement, comparisonContext);
                },
                ["ExpansionRegion"] = (oldElement, newElement, comparisonContext) =>
                {
                    var expansionRegionComparer = new ExpansionRegionComparer();
                    expansionRegionComparer.Compare((IExpansionRegion)oldElement, (IExpansionRegion)newElement, comparisonContext);
                },
                ["InputPin"] = (oldElement, newElement, comparisonContext) =>
                {
                    var inputPinComparer = new InputPinComparer();
                    inputPinComparer.Compare((IInputPin)oldElement, (IInputPin)newElement, comparisonContext);
                },
                ["LinkEndCreationData"] = (oldElement, newElement, comparisonContext) =>
                {
                    var linkEndCreationDataComparer = new LinkEndCreationDataComparer();
                    linkEndCreationDataComparer.Compare((ILinkEndCreationData)oldElement, (ILinkEndCreationData)newElement, comparisonContext);
                },
                ["LinkEndData"] = (oldElement, newElement, comparisonContext) =>
                {
                    var linkEndDataComparer = new LinkEndDataComparer();
                    linkEndDataComparer.Compare((ILinkEndData)oldElement, (ILinkEndData)newElement, comparisonContext);
                },
                ["LinkEndDestructionData"] = (oldElement, newElement, comparisonContext) =>
                {
                    var linkEndDestructionDataComparer = new LinkEndDestructionDataComparer();
                    linkEndDestructionDataComparer.Compare((ILinkEndDestructionData)oldElement, (ILinkEndDestructionData)newElement, comparisonContext);
                },
                ["LoopNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var loopNodeComparer = new LoopNodeComparer();
                    loopNodeComparer.Compare((ILoopNode)oldElement, (ILoopNode)newElement, comparisonContext);
                },
                ["OpaqueAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var opaqueActionComparer = new OpaqueActionComparer();
                    opaqueActionComparer.Compare((IOpaqueAction)oldElement, (IOpaqueAction)newElement, comparisonContext);
                },
                ["OutputPin"] = (oldElement, newElement, comparisonContext) =>
                {
                    var outputPinComparer = new OutputPinComparer();
                    outputPinComparer.Compare((IOutputPin)oldElement, (IOutputPin)newElement, comparisonContext);
                },
                ["QualifierValue"] = (oldElement, newElement, comparisonContext) =>
                {
                    var qualifierValueComparer = new QualifierValueComparer();
                    qualifierValueComparer.Compare((IQualifierValue)oldElement, (IQualifierValue)newElement, comparisonContext);
                },
                ["RaiseExceptionAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var raiseExceptionActionComparer = new RaiseExceptionActionComparer();
                    raiseExceptionActionComparer.Compare((IRaiseExceptionAction)oldElement, (IRaiseExceptionAction)newElement, comparisonContext);
                },
                ["ReadExtentAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var readExtentActionComparer = new ReadExtentActionComparer();
                    readExtentActionComparer.Compare((IReadExtentAction)oldElement, (IReadExtentAction)newElement, comparisonContext);
                },
                ["ReadIsClassifiedObjectAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var readIsClassifiedObjectActionComparer = new ReadIsClassifiedObjectActionComparer();
                    readIsClassifiedObjectActionComparer.Compare((IReadIsClassifiedObjectAction)oldElement, (IReadIsClassifiedObjectAction)newElement, comparisonContext);
                },
                ["ReadLinkAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var readLinkActionComparer = new ReadLinkActionComparer();
                    readLinkActionComparer.Compare((IReadLinkAction)oldElement, (IReadLinkAction)newElement, comparisonContext);
                },
                ["ReadLinkObjectEndAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var readLinkObjectEndActionComparer = new ReadLinkObjectEndActionComparer();
                    readLinkObjectEndActionComparer.Compare((IReadLinkObjectEndAction)oldElement, (IReadLinkObjectEndAction)newElement, comparisonContext);
                },
                ["ReadLinkObjectEndQualifierAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var readLinkObjectEndQualifierActionComparer = new ReadLinkObjectEndQualifierActionComparer();
                    readLinkObjectEndQualifierActionComparer.Compare((IReadLinkObjectEndQualifierAction)oldElement, (IReadLinkObjectEndQualifierAction)newElement, comparisonContext);
                },
                ["ReadSelfAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var readSelfActionComparer = new ReadSelfActionComparer();
                    readSelfActionComparer.Compare((IReadSelfAction)oldElement, (IReadSelfAction)newElement, comparisonContext);
                },
                ["ReadStructuralFeatureAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var readStructuralFeatureActionComparer = new ReadStructuralFeatureActionComparer();
                    readStructuralFeatureActionComparer.Compare((IReadStructuralFeatureAction)oldElement, (IReadStructuralFeatureAction)newElement, comparisonContext);
                },
                ["ReadVariableAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var readVariableActionComparer = new ReadVariableActionComparer();
                    readVariableActionComparer.Compare((IReadVariableAction)oldElement, (IReadVariableAction)newElement, comparisonContext);
                },
                ["ReclassifyObjectAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var reclassifyObjectActionComparer = new ReclassifyObjectActionComparer();
                    reclassifyObjectActionComparer.Compare((IReclassifyObjectAction)oldElement, (IReclassifyObjectAction)newElement, comparisonContext);
                },
                ["ReduceAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var reduceActionComparer = new ReduceActionComparer();
                    reduceActionComparer.Compare((IReduceAction)oldElement, (IReduceAction)newElement, comparisonContext);
                },
                ["RemoveStructuralFeatureValueAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var removeStructuralFeatureValueActionComparer = new RemoveStructuralFeatureValueActionComparer();
                    removeStructuralFeatureValueActionComparer.Compare((IRemoveStructuralFeatureValueAction)oldElement, (IRemoveStructuralFeatureValueAction)newElement, comparisonContext);
                },
                ["RemoveVariableValueAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var removeVariableValueActionComparer = new RemoveVariableValueActionComparer();
                    removeVariableValueActionComparer.Compare((IRemoveVariableValueAction)oldElement, (IRemoveVariableValueAction)newElement, comparisonContext);
                },
                ["ReplyAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var replyActionComparer = new ReplyActionComparer();
                    replyActionComparer.Compare((IReplyAction)oldElement, (IReplyAction)newElement, comparisonContext);
                },
                ["SendObjectAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var sendObjectActionComparer = new SendObjectActionComparer();
                    sendObjectActionComparer.Compare((ISendObjectAction)oldElement, (ISendObjectAction)newElement, comparisonContext);
                },
                ["SendSignalAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var sendSignalActionComparer = new SendSignalActionComparer();
                    sendSignalActionComparer.Compare((ISendSignalAction)oldElement, (ISendSignalAction)newElement, comparisonContext);
                },
                ["SequenceNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var sequenceNodeComparer = new SequenceNodeComparer();
                    sequenceNodeComparer.Compare((ISequenceNode)oldElement, (ISequenceNode)newElement, comparisonContext);
                },
                ["StartClassifierBehaviorAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var startClassifierBehaviorActionComparer = new StartClassifierBehaviorActionComparer();
                    startClassifierBehaviorActionComparer.Compare((IStartClassifierBehaviorAction)oldElement, (IStartClassifierBehaviorAction)newElement, comparisonContext);
                },
                ["StartObjectBehaviorAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var startObjectBehaviorActionComparer = new StartObjectBehaviorActionComparer();
                    startObjectBehaviorActionComparer.Compare((IStartObjectBehaviorAction)oldElement, (IStartObjectBehaviorAction)newElement, comparisonContext);
                },
                ["StructuredActivityNode"] = (oldElement, newElement, comparisonContext) =>
                {
                    var structuredActivityNodeComparer = new StructuredActivityNodeComparer();
                    structuredActivityNodeComparer.Compare((IStructuredActivityNode)oldElement, (IStructuredActivityNode)newElement, comparisonContext);
                },
                ["TestIdentityAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var testIdentityActionComparer = new TestIdentityActionComparer();
                    testIdentityActionComparer.Compare((ITestIdentityAction)oldElement, (ITestIdentityAction)newElement, comparisonContext);
                },
                ["UnmarshallAction"] = (oldElement, newElement, comparisonContext) =>
                {
                    var unmarshallActionComparer = new UnmarshallActionComparer();
                    unmarshallActionComparer.Compare((IUnmarshallAction)oldElement, (IUnmarshallAction)newElement, comparisonContext);
                },
                ["ValuePin"] = (oldElement, newElement, comparisonContext) =>
                {
                    var valuePinComparer = new ValuePinComparer();
                    valuePinComparer.Compare((IValuePin)oldElement, (IValuePin)newElement, comparisonContext);
                },
            };

            this.compositePropertiesCache = new Dictionary<string, Func<IElement, IEnumerable<CompositeProperty>>>
            {
                ["Activity"] = element =>
                {
                    var activityComparer = new ActivityComparer();
                    return activityComparer.QueryCompositeProperties((IActivity)element);
                },
                ["ActivityFinalNode"] = element =>
                {
                    var activityFinalNodeComparer = new ActivityFinalNodeComparer();
                    return activityFinalNodeComparer.QueryCompositeProperties((IActivityFinalNode)element);
                },
                ["ActivityParameterNode"] = element =>
                {
                    var activityParameterNodeComparer = new ActivityParameterNodeComparer();
                    return activityParameterNodeComparer.QueryCompositeProperties((IActivityParameterNode)element);
                },
                ["ActivityPartition"] = element =>
                {
                    var activityPartitionComparer = new ActivityPartitionComparer();
                    return activityPartitionComparer.QueryCompositeProperties((IActivityPartition)element);
                },
                ["CentralBufferNode"] = element =>
                {
                    var centralBufferNodeComparer = new CentralBufferNodeComparer();
                    return centralBufferNodeComparer.QueryCompositeProperties((ICentralBufferNode)element);
                },
                ["ControlFlow"] = element =>
                {
                    var controlFlowComparer = new ControlFlowComparer();
                    return controlFlowComparer.QueryCompositeProperties((IControlFlow)element);
                },
                ["DataStoreNode"] = element =>
                {
                    var dataStoreNodeComparer = new DataStoreNodeComparer();
                    return dataStoreNodeComparer.QueryCompositeProperties((IDataStoreNode)element);
                },
                ["DecisionNode"] = element =>
                {
                    var decisionNodeComparer = new DecisionNodeComparer();
                    return decisionNodeComparer.QueryCompositeProperties((IDecisionNode)element);
                },
                ["ExceptionHandler"] = element =>
                {
                    var exceptionHandlerComparer = new ExceptionHandlerComparer();
                    return exceptionHandlerComparer.QueryCompositeProperties((IExceptionHandler)element);
                },
                ["FlowFinalNode"] = element =>
                {
                    var flowFinalNodeComparer = new FlowFinalNodeComparer();
                    return flowFinalNodeComparer.QueryCompositeProperties((IFlowFinalNode)element);
                },
                ["ForkNode"] = element =>
                {
                    var forkNodeComparer = new ForkNodeComparer();
                    return forkNodeComparer.QueryCompositeProperties((IForkNode)element);
                },
                ["InitialNode"] = element =>
                {
                    var initialNodeComparer = new InitialNodeComparer();
                    return initialNodeComparer.QueryCompositeProperties((IInitialNode)element);
                },
                ["InterruptibleActivityRegion"] = element =>
                {
                    var interruptibleActivityRegionComparer = new InterruptibleActivityRegionComparer();
                    return interruptibleActivityRegionComparer.QueryCompositeProperties((IInterruptibleActivityRegion)element);
                },
                ["JoinNode"] = element =>
                {
                    var joinNodeComparer = new JoinNodeComparer();
                    return joinNodeComparer.QueryCompositeProperties((IJoinNode)element);
                },
                ["MergeNode"] = element =>
                {
                    var mergeNodeComparer = new MergeNodeComparer();
                    return mergeNodeComparer.QueryCompositeProperties((IMergeNode)element);
                },
                ["ObjectFlow"] = element =>
                {
                    var objectFlowComparer = new ObjectFlowComparer();
                    return objectFlowComparer.QueryCompositeProperties((IObjectFlow)element);
                },
                ["Variable"] = element =>
                {
                    var variableComparer = new VariableComparer();
                    return variableComparer.QueryCompositeProperties((IVariable)element);
                },
                ["Duration"] = element =>
                {
                    var durationComparer = new DurationComparer();
                    return durationComparer.QueryCompositeProperties((IDuration)element);
                },
                ["DurationConstraint"] = element =>
                {
                    var durationConstraintComparer = new DurationConstraintComparer();
                    return durationConstraintComparer.QueryCompositeProperties((IDurationConstraint)element);
                },
                ["DurationInterval"] = element =>
                {
                    var durationIntervalComparer = new DurationIntervalComparer();
                    return durationIntervalComparer.QueryCompositeProperties((IDurationInterval)element);
                },
                ["DurationObservation"] = element =>
                {
                    var durationObservationComparer = new DurationObservationComparer();
                    return durationObservationComparer.QueryCompositeProperties((IDurationObservation)element);
                },
                ["Expression"] = element =>
                {
                    var expressionComparer = new ExpressionComparer();
                    return expressionComparer.QueryCompositeProperties((IExpression)element);
                },
                ["Interval"] = element =>
                {
                    var intervalComparer = new IntervalComparer();
                    return intervalComparer.QueryCompositeProperties((IInterval)element);
                },
                ["IntervalConstraint"] = element =>
                {
                    var intervalConstraintComparer = new IntervalConstraintComparer();
                    return intervalConstraintComparer.QueryCompositeProperties((IIntervalConstraint)element);
                },
                ["LiteralBoolean"] = element =>
                {
                    var literalBooleanComparer = new LiteralBooleanComparer();
                    return literalBooleanComparer.QueryCompositeProperties((ILiteralBoolean)element);
                },
                ["LiteralInteger"] = element =>
                {
                    var literalIntegerComparer = new LiteralIntegerComparer();
                    return literalIntegerComparer.QueryCompositeProperties((ILiteralInteger)element);
                },
                ["LiteralNull"] = element =>
                {
                    var literalNullComparer = new LiteralNullComparer();
                    return literalNullComparer.QueryCompositeProperties((ILiteralNull)element);
                },
                ["LiteralReal"] = element =>
                {
                    var literalRealComparer = new LiteralRealComparer();
                    return literalRealComparer.QueryCompositeProperties((ILiteralReal)element);
                },
                ["LiteralString"] = element =>
                {
                    var literalStringComparer = new LiteralStringComparer();
                    return literalStringComparer.QueryCompositeProperties((ILiteralString)element);
                },
                ["LiteralUnlimitedNatural"] = element =>
                {
                    var literalUnlimitedNaturalComparer = new LiteralUnlimitedNaturalComparer();
                    return literalUnlimitedNaturalComparer.QueryCompositeProperties((ILiteralUnlimitedNatural)element);
                },
                ["OpaqueExpression"] = element =>
                {
                    var opaqueExpressionComparer = new OpaqueExpressionComparer();
                    return opaqueExpressionComparer.QueryCompositeProperties((IOpaqueExpression)element);
                },
                ["StringExpression"] = element =>
                {
                    var stringExpressionComparer = new StringExpressionComparer();
                    return stringExpressionComparer.QueryCompositeProperties((IStringExpression)element);
                },
                ["TimeConstraint"] = element =>
                {
                    var timeConstraintComparer = new TimeConstraintComparer();
                    return timeConstraintComparer.QueryCompositeProperties((ITimeConstraint)element);
                },
                ["TimeExpression"] = element =>
                {
                    var timeExpressionComparer = new TimeExpressionComparer();
                    return timeExpressionComparer.QueryCompositeProperties((ITimeExpression)element);
                },
                ["TimeInterval"] = element =>
                {
                    var timeIntervalComparer = new TimeIntervalComparer();
                    return timeIntervalComparer.QueryCompositeProperties((ITimeInterval)element);
                },
                ["TimeObservation"] = element =>
                {
                    var timeObservationComparer = new TimeObservationComparer();
                    return timeObservationComparer.QueryCompositeProperties((ITimeObservation)element);
                },
                ["Actor"] = element =>
                {
                    var actorComparer = new ActorComparer();
                    return actorComparer.QueryCompositeProperties((IActor)element);
                },
                ["Extend"] = element =>
                {
                    var extendComparer = new ExtendComparer();
                    return extendComparer.QueryCompositeProperties((IExtend)element);
                },
                ["ExtensionPoint"] = element =>
                {
                    var extensionPointComparer = new ExtensionPointComparer();
                    return extensionPointComparer.QueryCompositeProperties((IExtensionPoint)element);
                },
                ["Include"] = element =>
                {
                    var includeComparer = new IncludeComparer();
                    return includeComparer.QueryCompositeProperties((IInclude)element);
                },
                ["UseCase"] = element =>
                {
                    var useCaseComparer = new UseCaseComparer();
                    return useCaseComparer.QueryCompositeProperties((IUseCase)element);
                },
                ["Association"] = element =>
                {
                    var associationComparer = new AssociationComparer();
                    return associationComparer.QueryCompositeProperties((IAssociation)element);
                },
                ["AssociationClass"] = element =>
                {
                    var associationClassComparer = new AssociationClassComparer();
                    return associationClassComparer.QueryCompositeProperties((IAssociationClass)element);
                },
                ["Class"] = element =>
                {
                    var classComparer = new ClassComparer();
                    return classComparer.QueryCompositeProperties((IClass)element);
                },
                ["Collaboration"] = element =>
                {
                    var collaborationComparer = new CollaborationComparer();
                    return collaborationComparer.QueryCompositeProperties((ICollaboration)element);
                },
                ["CollaborationUse"] = element =>
                {
                    var collaborationUseComparer = new CollaborationUseComparer();
                    return collaborationUseComparer.QueryCompositeProperties((ICollaborationUse)element);
                },
                ["Component"] = element =>
                {
                    var componentComparer = new ComponentComparer();
                    return componentComparer.QueryCompositeProperties((IComponent)element);
                },
                ["ComponentRealization"] = element =>
                {
                    var componentRealizationComparer = new ComponentRealizationComparer();
                    return componentRealizationComparer.QueryCompositeProperties((IComponentRealization)element);
                },
                ["ConnectableElementTemplateParameter"] = element =>
                {
                    var connectableElementTemplateParameterComparer = new ConnectableElementTemplateParameterComparer();
                    return connectableElementTemplateParameterComparer.QueryCompositeProperties((IConnectableElementTemplateParameter)element);
                },
                ["Connector"] = element =>
                {
                    var connectorComparer = new ConnectorComparer();
                    return connectorComparer.QueryCompositeProperties((IConnector)element);
                },
                ["ConnectorEnd"] = element =>
                {
                    var connectorEndComparer = new ConnectorEndComparer();
                    return connectorEndComparer.QueryCompositeProperties((IConnectorEnd)element);
                },
                ["Port"] = element =>
                {
                    var portComparer = new PortComparer();
                    return portComparer.QueryCompositeProperties((IPort)element);
                },
                ["ConnectionPointReference"] = element =>
                {
                    var connectionPointReferenceComparer = new ConnectionPointReferenceComparer();
                    return connectionPointReferenceComparer.QueryCompositeProperties((IConnectionPointReference)element);
                },
                ["FinalState"] = element =>
                {
                    var finalStateComparer = new FinalStateComparer();
                    return finalStateComparer.QueryCompositeProperties((IFinalState)element);
                },
                ["ProtocolConformance"] = element =>
                {
                    var protocolConformanceComparer = new ProtocolConformanceComparer();
                    return protocolConformanceComparer.QueryCompositeProperties((IProtocolConformance)element);
                },
                ["ProtocolStateMachine"] = element =>
                {
                    var protocolStateMachineComparer = new ProtocolStateMachineComparer();
                    return protocolStateMachineComparer.QueryCompositeProperties((IProtocolStateMachine)element);
                },
                ["ProtocolTransition"] = element =>
                {
                    var protocolTransitionComparer = new ProtocolTransitionComparer();
                    return protocolTransitionComparer.QueryCompositeProperties((IProtocolTransition)element);
                },
                ["Pseudostate"] = element =>
                {
                    var pseudostateComparer = new PseudostateComparer();
                    return pseudostateComparer.QueryCompositeProperties((IPseudostate)element);
                },
                ["Region"] = element =>
                {
                    var regionComparer = new RegionComparer();
                    return regionComparer.QueryCompositeProperties((IRegion)element);
                },
                ["State"] = element =>
                {
                    var stateComparer = new StateComparer();
                    return stateComparer.QueryCompositeProperties((IState)element);
                },
                ["StateMachine"] = element =>
                {
                    var stateMachineComparer = new StateMachineComparer();
                    return stateMachineComparer.QueryCompositeProperties((IStateMachine)element);
                },
                ["Transition"] = element =>
                {
                    var transitionComparer = new TransitionComparer();
                    return transitionComparer.QueryCompositeProperties((ITransition)element);
                },
                ["DataType"] = element =>
                {
                    var dataTypeComparer = new DataTypeComparer();
                    return dataTypeComparer.QueryCompositeProperties((IDataType)element);
                },
                ["Enumeration"] = element =>
                {
                    var enumerationComparer = new EnumerationComparer();
                    return enumerationComparer.QueryCompositeProperties((IEnumeration)element);
                },
                ["EnumerationLiteral"] = element =>
                {
                    var enumerationLiteralComparer = new EnumerationLiteralComparer();
                    return enumerationLiteralComparer.QueryCompositeProperties((IEnumerationLiteral)element);
                },
                ["Interface"] = element =>
                {
                    var interfaceComparer = new InterfaceComparer();
                    return interfaceComparer.QueryCompositeProperties((IInterface)element);
                },
                ["InterfaceRealization"] = element =>
                {
                    var interfaceRealizationComparer = new InterfaceRealizationComparer();
                    return interfaceRealizationComparer.QueryCompositeProperties((IInterfaceRealization)element);
                },
                ["PrimitiveType"] = element =>
                {
                    var primitiveTypeComparer = new PrimitiveTypeComparer();
                    return primitiveTypeComparer.QueryCompositeProperties((IPrimitiveType)element);
                },
                ["Reception"] = element =>
                {
                    var receptionComparer = new ReceptionComparer();
                    return receptionComparer.QueryCompositeProperties((IReception)element);
                },
                ["Signal"] = element =>
                {
                    var signalComparer = new SignalComparer();
                    return signalComparer.QueryCompositeProperties((ISignal)element);
                },
                ["Extension"] = element =>
                {
                    var extensionComparer = new ExtensionComparer();
                    return extensionComparer.QueryCompositeProperties((IExtension)element);
                },
                ["ExtensionEnd"] = element =>
                {
                    var extensionEndComparer = new ExtensionEndComparer();
                    return extensionEndComparer.QueryCompositeProperties((IExtensionEnd)element);
                },
                ["Image"] = element =>
                {
                    var imageComparer = new ImageComparer();
                    return imageComparer.QueryCompositeProperties((IImage)element);
                },
                ["Model"] = element =>
                {
                    var modelComparer = new ModelComparer();
                    return modelComparer.QueryCompositeProperties((IModel)element);
                },
                ["Package"] = element =>
                {
                    var packageComparer = new PackageComparer();
                    return packageComparer.QueryCompositeProperties((IPackage)element);
                },
                ["PackageMerge"] = element =>
                {
                    var packageMergeComparer = new PackageMergeComparer();
                    return packageMergeComparer.QueryCompositeProperties((IPackageMerge)element);
                },
                ["Profile"] = element =>
                {
                    var profileComparer = new ProfileComparer();
                    return profileComparer.QueryCompositeProperties((IProfile)element);
                },
                ["ProfileApplication"] = element =>
                {
                    var profileApplicationComparer = new ProfileApplicationComparer();
                    return profileApplicationComparer.QueryCompositeProperties((IProfileApplication)element);
                },
                ["Stereotype"] = element =>
                {
                    var stereotypeComparer = new StereotypeComparer();
                    return stereotypeComparer.QueryCompositeProperties((IStereotype)element);
                },
                ["ActionExecutionSpecification"] = element =>
                {
                    var actionExecutionSpecificationComparer = new ActionExecutionSpecificationComparer();
                    return actionExecutionSpecificationComparer.QueryCompositeProperties((IActionExecutionSpecification)element);
                },
                ["BehaviorExecutionSpecification"] = element =>
                {
                    var behaviorExecutionSpecificationComparer = new BehaviorExecutionSpecificationComparer();
                    return behaviorExecutionSpecificationComparer.QueryCompositeProperties((IBehaviorExecutionSpecification)element);
                },
                ["CombinedFragment"] = element =>
                {
                    var combinedFragmentComparer = new CombinedFragmentComparer();
                    return combinedFragmentComparer.QueryCompositeProperties((ICombinedFragment)element);
                },
                ["ConsiderIgnoreFragment"] = element =>
                {
                    var considerIgnoreFragmentComparer = new ConsiderIgnoreFragmentComparer();
                    return considerIgnoreFragmentComparer.QueryCompositeProperties((IConsiderIgnoreFragment)element);
                },
                ["Continuation"] = element =>
                {
                    var continuationComparer = new ContinuationComparer();
                    return continuationComparer.QueryCompositeProperties((IContinuation)element);
                },
                ["DestructionOccurrenceSpecification"] = element =>
                {
                    var destructionOccurrenceSpecificationComparer = new DestructionOccurrenceSpecificationComparer();
                    return destructionOccurrenceSpecificationComparer.QueryCompositeProperties((IDestructionOccurrenceSpecification)element);
                },
                ["ExecutionOccurrenceSpecification"] = element =>
                {
                    var executionOccurrenceSpecificationComparer = new ExecutionOccurrenceSpecificationComparer();
                    return executionOccurrenceSpecificationComparer.QueryCompositeProperties((IExecutionOccurrenceSpecification)element);
                },
                ["Gate"] = element =>
                {
                    var gateComparer = new GateComparer();
                    return gateComparer.QueryCompositeProperties((IGate)element);
                },
                ["GeneralOrdering"] = element =>
                {
                    var generalOrderingComparer = new GeneralOrderingComparer();
                    return generalOrderingComparer.QueryCompositeProperties((IGeneralOrdering)element);
                },
                ["Interaction"] = element =>
                {
                    var interactionComparer = new InteractionComparer();
                    return interactionComparer.QueryCompositeProperties((IInteraction)element);
                },
                ["InteractionConstraint"] = element =>
                {
                    var interactionConstraintComparer = new InteractionConstraintComparer();
                    return interactionConstraintComparer.QueryCompositeProperties((IInteractionConstraint)element);
                },
                ["InteractionOperand"] = element =>
                {
                    var interactionOperandComparer = new InteractionOperandComparer();
                    return interactionOperandComparer.QueryCompositeProperties((IInteractionOperand)element);
                },
                ["InteractionUse"] = element =>
                {
                    var interactionUseComparer = new InteractionUseComparer();
                    return interactionUseComparer.QueryCompositeProperties((IInteractionUse)element);
                },
                ["Lifeline"] = element =>
                {
                    var lifelineComparer = new LifelineComparer();
                    return lifelineComparer.QueryCompositeProperties((ILifeline)element);
                },
                ["Message"] = element =>
                {
                    var messageComparer = new MessageComparer();
                    return messageComparer.QueryCompositeProperties((IMessage)element);
                },
                ["MessageOccurrenceSpecification"] = element =>
                {
                    var messageOccurrenceSpecificationComparer = new MessageOccurrenceSpecificationComparer();
                    return messageOccurrenceSpecificationComparer.QueryCompositeProperties((IMessageOccurrenceSpecification)element);
                },
                ["OccurrenceSpecification"] = element =>
                {
                    var occurrenceSpecificationComparer = new OccurrenceSpecificationComparer();
                    return occurrenceSpecificationComparer.QueryCompositeProperties((IOccurrenceSpecification)element);
                },
                ["PartDecomposition"] = element =>
                {
                    var partDecompositionComparer = new PartDecompositionComparer();
                    return partDecompositionComparer.QueryCompositeProperties((IPartDecomposition)element);
                },
                ["StateInvariant"] = element =>
                {
                    var stateInvariantComparer = new StateInvariantComparer();
                    return stateInvariantComparer.QueryCompositeProperties((IStateInvariant)element);
                },
                ["InformationFlow"] = element =>
                {
                    var informationFlowComparer = new InformationFlowComparer();
                    return informationFlowComparer.QueryCompositeProperties((IInformationFlow)element);
                },
                ["InformationItem"] = element =>
                {
                    var informationItemComparer = new InformationItemComparer();
                    return informationItemComparer.QueryCompositeProperties((IInformationItem)element);
                },
                ["Artifact"] = element =>
                {
                    var artifactComparer = new ArtifactComparer();
                    return artifactComparer.QueryCompositeProperties((IArtifact)element);
                },
                ["CommunicationPath"] = element =>
                {
                    var communicationPathComparer = new CommunicationPathComparer();
                    return communicationPathComparer.QueryCompositeProperties((ICommunicationPath)element);
                },
                ["Deployment"] = element =>
                {
                    var deploymentComparer = new DeploymentComparer();
                    return deploymentComparer.QueryCompositeProperties((IDeployment)element);
                },
                ["DeploymentSpecification"] = element =>
                {
                    var deploymentSpecificationComparer = new DeploymentSpecificationComparer();
                    return deploymentSpecificationComparer.QueryCompositeProperties((IDeploymentSpecification)element);
                },
                ["Device"] = element =>
                {
                    var deviceComparer = new DeviceComparer();
                    return deviceComparer.QueryCompositeProperties((IDevice)element);
                },
                ["ExecutionEnvironment"] = element =>
                {
                    var executionEnvironmentComparer = new ExecutionEnvironmentComparer();
                    return executionEnvironmentComparer.QueryCompositeProperties((IExecutionEnvironment)element);
                },
                ["Manifestation"] = element =>
                {
                    var manifestationComparer = new ManifestationComparer();
                    return manifestationComparer.QueryCompositeProperties((IManifestation)element);
                },
                ["Node"] = element =>
                {
                    var nodeComparer = new NodeComparer();
                    return nodeComparer.QueryCompositeProperties((INode)element);
                },
                ["Abstraction"] = element =>
                {
                    var abstractionComparer = new AbstractionComparer();
                    return abstractionComparer.QueryCompositeProperties((IAbstraction)element);
                },
                ["Comment"] = element =>
                {
                    var commentComparer = new CommentComparer();
                    return commentComparer.QueryCompositeProperties((IComment)element);
                },
                ["Constraint"] = element =>
                {
                    var constraintComparer = new ConstraintComparer();
                    return constraintComparer.QueryCompositeProperties((IConstraint)element);
                },
                ["Dependency"] = element =>
                {
                    var dependencyComparer = new DependencyComparer();
                    return dependencyComparer.QueryCompositeProperties((IDependency)element);
                },
                ["ElementImport"] = element =>
                {
                    var elementImportComparer = new ElementImportComparer();
                    return elementImportComparer.QueryCompositeProperties((IElementImport)element);
                },
                ["PackageImport"] = element =>
                {
                    var packageImportComparer = new PackageImportComparer();
                    return packageImportComparer.QueryCompositeProperties((IPackageImport)element);
                },
                ["Realization"] = element =>
                {
                    var realizationComparer = new RealizationComparer();
                    return realizationComparer.QueryCompositeProperties((IRealization)element);
                },
                ["TemplateBinding"] = element =>
                {
                    var templateBindingComparer = new TemplateBindingComparer();
                    return templateBindingComparer.QueryCompositeProperties((ITemplateBinding)element);
                },
                ["TemplateParameter"] = element =>
                {
                    var templateParameterComparer = new TemplateParameterComparer();
                    return templateParameterComparer.QueryCompositeProperties((ITemplateParameter)element);
                },
                ["TemplateParameterSubstitution"] = element =>
                {
                    var templateParameterSubstitutionComparer = new TemplateParameterSubstitutionComparer();
                    return templateParameterSubstitutionComparer.QueryCompositeProperties((ITemplateParameterSubstitution)element);
                },
                ["TemplateSignature"] = element =>
                {
                    var templateSignatureComparer = new TemplateSignatureComparer();
                    return templateSignatureComparer.QueryCompositeProperties((ITemplateSignature)element);
                },
                ["Usage"] = element =>
                {
                    var usageComparer = new UsageComparer();
                    return usageComparer.QueryCompositeProperties((IUsage)element);
                },
                ["AnyReceiveEvent"] = element =>
                {
                    var anyReceiveEventComparer = new AnyReceiveEventComparer();
                    return anyReceiveEventComparer.QueryCompositeProperties((IAnyReceiveEvent)element);
                },
                ["CallEvent"] = element =>
                {
                    var callEventComparer = new CallEventComparer();
                    return callEventComparer.QueryCompositeProperties((ICallEvent)element);
                },
                ["ChangeEvent"] = element =>
                {
                    var changeEventComparer = new ChangeEventComparer();
                    return changeEventComparer.QueryCompositeProperties((IChangeEvent)element);
                },
                ["FunctionBehavior"] = element =>
                {
                    var functionBehaviorComparer = new FunctionBehaviorComparer();
                    return functionBehaviorComparer.QueryCompositeProperties((IFunctionBehavior)element);
                },
                ["OpaqueBehavior"] = element =>
                {
                    var opaqueBehaviorComparer = new OpaqueBehaviorComparer();
                    return opaqueBehaviorComparer.QueryCompositeProperties((IOpaqueBehavior)element);
                },
                ["SignalEvent"] = element =>
                {
                    var signalEventComparer = new SignalEventComparer();
                    return signalEventComparer.QueryCompositeProperties((ISignalEvent)element);
                },
                ["TimeEvent"] = element =>
                {
                    var timeEventComparer = new TimeEventComparer();
                    return timeEventComparer.QueryCompositeProperties((ITimeEvent)element);
                },
                ["Trigger"] = element =>
                {
                    var triggerComparer = new TriggerComparer();
                    return triggerComparer.QueryCompositeProperties((ITrigger)element);
                },
                ["Substitution"] = element =>
                {
                    var substitutionComparer = new SubstitutionComparer();
                    return substitutionComparer.QueryCompositeProperties((ISubstitution)element);
                },
                ["ClassifierTemplateParameter"] = element =>
                {
                    var classifierTemplateParameterComparer = new ClassifierTemplateParameterComparer();
                    return classifierTemplateParameterComparer.QueryCompositeProperties((IClassifierTemplateParameter)element);
                },
                ["Generalization"] = element =>
                {
                    var generalizationComparer = new GeneralizationComparer();
                    return generalizationComparer.QueryCompositeProperties((IGeneralization)element);
                },
                ["GeneralizationSet"] = element =>
                {
                    var generalizationSetComparer = new GeneralizationSetComparer();
                    return generalizationSetComparer.QueryCompositeProperties((IGeneralizationSet)element);
                },
                ["InstanceSpecification"] = element =>
                {
                    var instanceSpecificationComparer = new InstanceSpecificationComparer();
                    return instanceSpecificationComparer.QueryCompositeProperties((IInstanceSpecification)element);
                },
                ["InstanceValue"] = element =>
                {
                    var instanceValueComparer = new InstanceValueComparer();
                    return instanceValueComparer.QueryCompositeProperties((IInstanceValue)element);
                },
                ["Operation"] = element =>
                {
                    var operationComparer = new OperationComparer();
                    return operationComparer.QueryCompositeProperties((IOperation)element);
                },
                ["OperationTemplateParameter"] = element =>
                {
                    var operationTemplateParameterComparer = new OperationTemplateParameterComparer();
                    return operationTemplateParameterComparer.QueryCompositeProperties((IOperationTemplateParameter)element);
                },
                ["Parameter"] = element =>
                {
                    var parameterComparer = new ParameterComparer();
                    return parameterComparer.QueryCompositeProperties((IParameter)element);
                },
                ["ParameterSet"] = element =>
                {
                    var parameterSetComparer = new ParameterSetComparer();
                    return parameterSetComparer.QueryCompositeProperties((IParameterSet)element);
                },
                ["Property"] = element =>
                {
                    var propertyComparer = new PropertyComparer();
                    return propertyComparer.QueryCompositeProperties((IProperty)element);
                },
                ["RedefinableTemplateSignature"] = element =>
                {
                    var redefinableTemplateSignatureComparer = new RedefinableTemplateSignatureComparer();
                    return redefinableTemplateSignatureComparer.QueryCompositeProperties((IRedefinableTemplateSignature)element);
                },
                ["Slot"] = element =>
                {
                    var slotComparer = new SlotComparer();
                    return slotComparer.QueryCompositeProperties((ISlot)element);
                },
                ["ValueSpecificationAction"] = element =>
                {
                    var valueSpecificationActionComparer = new ValueSpecificationActionComparer();
                    return valueSpecificationActionComparer.QueryCompositeProperties((IValueSpecificationAction)element);
                },
                ["AcceptCallAction"] = element =>
                {
                    var acceptCallActionComparer = new AcceptCallActionComparer();
                    return acceptCallActionComparer.QueryCompositeProperties((IAcceptCallAction)element);
                },
                ["AcceptEventAction"] = element =>
                {
                    var acceptEventActionComparer = new AcceptEventActionComparer();
                    return acceptEventActionComparer.QueryCompositeProperties((IAcceptEventAction)element);
                },
                ["ActionInputPin"] = element =>
                {
                    var actionInputPinComparer = new ActionInputPinComparer();
                    return actionInputPinComparer.QueryCompositeProperties((IActionInputPin)element);
                },
                ["AddStructuralFeatureValueAction"] = element =>
                {
                    var addStructuralFeatureValueActionComparer = new AddStructuralFeatureValueActionComparer();
                    return addStructuralFeatureValueActionComparer.QueryCompositeProperties((IAddStructuralFeatureValueAction)element);
                },
                ["AddVariableValueAction"] = element =>
                {
                    var addVariableValueActionComparer = new AddVariableValueActionComparer();
                    return addVariableValueActionComparer.QueryCompositeProperties((IAddVariableValueAction)element);
                },
                ["BroadcastSignalAction"] = element =>
                {
                    var broadcastSignalActionComparer = new BroadcastSignalActionComparer();
                    return broadcastSignalActionComparer.QueryCompositeProperties((IBroadcastSignalAction)element);
                },
                ["CallBehaviorAction"] = element =>
                {
                    var callBehaviorActionComparer = new CallBehaviorActionComparer();
                    return callBehaviorActionComparer.QueryCompositeProperties((ICallBehaviorAction)element);
                },
                ["CallOperationAction"] = element =>
                {
                    var callOperationActionComparer = new CallOperationActionComparer();
                    return callOperationActionComparer.QueryCompositeProperties((ICallOperationAction)element);
                },
                ["Clause"] = element =>
                {
                    var clauseComparer = new ClauseComparer();
                    return clauseComparer.QueryCompositeProperties((IClause)element);
                },
                ["ClearAssociationAction"] = element =>
                {
                    var clearAssociationActionComparer = new ClearAssociationActionComparer();
                    return clearAssociationActionComparer.QueryCompositeProperties((IClearAssociationAction)element);
                },
                ["ClearStructuralFeatureAction"] = element =>
                {
                    var clearStructuralFeatureActionComparer = new ClearStructuralFeatureActionComparer();
                    return clearStructuralFeatureActionComparer.QueryCompositeProperties((IClearStructuralFeatureAction)element);
                },
                ["ClearVariableAction"] = element =>
                {
                    var clearVariableActionComparer = new ClearVariableActionComparer();
                    return clearVariableActionComparer.QueryCompositeProperties((IClearVariableAction)element);
                },
                ["ConditionalNode"] = element =>
                {
                    var conditionalNodeComparer = new ConditionalNodeComparer();
                    return conditionalNodeComparer.QueryCompositeProperties((IConditionalNode)element);
                },
                ["CreateLinkAction"] = element =>
                {
                    var createLinkActionComparer = new CreateLinkActionComparer();
                    return createLinkActionComparer.QueryCompositeProperties((ICreateLinkAction)element);
                },
                ["CreateLinkObjectAction"] = element =>
                {
                    var createLinkObjectActionComparer = new CreateLinkObjectActionComparer();
                    return createLinkObjectActionComparer.QueryCompositeProperties((ICreateLinkObjectAction)element);
                },
                ["CreateObjectAction"] = element =>
                {
                    var createObjectActionComparer = new CreateObjectActionComparer();
                    return createObjectActionComparer.QueryCompositeProperties((ICreateObjectAction)element);
                },
                ["DestroyLinkAction"] = element =>
                {
                    var destroyLinkActionComparer = new DestroyLinkActionComparer();
                    return destroyLinkActionComparer.QueryCompositeProperties((IDestroyLinkAction)element);
                },
                ["DestroyObjectAction"] = element =>
                {
                    var destroyObjectActionComparer = new DestroyObjectActionComparer();
                    return destroyObjectActionComparer.QueryCompositeProperties((IDestroyObjectAction)element);
                },
                ["ExpansionNode"] = element =>
                {
                    var expansionNodeComparer = new ExpansionNodeComparer();
                    return expansionNodeComparer.QueryCompositeProperties((IExpansionNode)element);
                },
                ["ExpansionRegion"] = element =>
                {
                    var expansionRegionComparer = new ExpansionRegionComparer();
                    return expansionRegionComparer.QueryCompositeProperties((IExpansionRegion)element);
                },
                ["InputPin"] = element =>
                {
                    var inputPinComparer = new InputPinComparer();
                    return inputPinComparer.QueryCompositeProperties((IInputPin)element);
                },
                ["LinkEndCreationData"] = element =>
                {
                    var linkEndCreationDataComparer = new LinkEndCreationDataComparer();
                    return linkEndCreationDataComparer.QueryCompositeProperties((ILinkEndCreationData)element);
                },
                ["LinkEndData"] = element =>
                {
                    var linkEndDataComparer = new LinkEndDataComparer();
                    return linkEndDataComparer.QueryCompositeProperties((ILinkEndData)element);
                },
                ["LinkEndDestructionData"] = element =>
                {
                    var linkEndDestructionDataComparer = new LinkEndDestructionDataComparer();
                    return linkEndDestructionDataComparer.QueryCompositeProperties((ILinkEndDestructionData)element);
                },
                ["LoopNode"] = element =>
                {
                    var loopNodeComparer = new LoopNodeComparer();
                    return loopNodeComparer.QueryCompositeProperties((ILoopNode)element);
                },
                ["OpaqueAction"] = element =>
                {
                    var opaqueActionComparer = new OpaqueActionComparer();
                    return opaqueActionComparer.QueryCompositeProperties((IOpaqueAction)element);
                },
                ["OutputPin"] = element =>
                {
                    var outputPinComparer = new OutputPinComparer();
                    return outputPinComparer.QueryCompositeProperties((IOutputPin)element);
                },
                ["QualifierValue"] = element =>
                {
                    var qualifierValueComparer = new QualifierValueComparer();
                    return qualifierValueComparer.QueryCompositeProperties((IQualifierValue)element);
                },
                ["RaiseExceptionAction"] = element =>
                {
                    var raiseExceptionActionComparer = new RaiseExceptionActionComparer();
                    return raiseExceptionActionComparer.QueryCompositeProperties((IRaiseExceptionAction)element);
                },
                ["ReadExtentAction"] = element =>
                {
                    var readExtentActionComparer = new ReadExtentActionComparer();
                    return readExtentActionComparer.QueryCompositeProperties((IReadExtentAction)element);
                },
                ["ReadIsClassifiedObjectAction"] = element =>
                {
                    var readIsClassifiedObjectActionComparer = new ReadIsClassifiedObjectActionComparer();
                    return readIsClassifiedObjectActionComparer.QueryCompositeProperties((IReadIsClassifiedObjectAction)element);
                },
                ["ReadLinkAction"] = element =>
                {
                    var readLinkActionComparer = new ReadLinkActionComparer();
                    return readLinkActionComparer.QueryCompositeProperties((IReadLinkAction)element);
                },
                ["ReadLinkObjectEndAction"] = element =>
                {
                    var readLinkObjectEndActionComparer = new ReadLinkObjectEndActionComparer();
                    return readLinkObjectEndActionComparer.QueryCompositeProperties((IReadLinkObjectEndAction)element);
                },
                ["ReadLinkObjectEndQualifierAction"] = element =>
                {
                    var readLinkObjectEndQualifierActionComparer = new ReadLinkObjectEndQualifierActionComparer();
                    return readLinkObjectEndQualifierActionComparer.QueryCompositeProperties((IReadLinkObjectEndQualifierAction)element);
                },
                ["ReadSelfAction"] = element =>
                {
                    var readSelfActionComparer = new ReadSelfActionComparer();
                    return readSelfActionComparer.QueryCompositeProperties((IReadSelfAction)element);
                },
                ["ReadStructuralFeatureAction"] = element =>
                {
                    var readStructuralFeatureActionComparer = new ReadStructuralFeatureActionComparer();
                    return readStructuralFeatureActionComparer.QueryCompositeProperties((IReadStructuralFeatureAction)element);
                },
                ["ReadVariableAction"] = element =>
                {
                    var readVariableActionComparer = new ReadVariableActionComparer();
                    return readVariableActionComparer.QueryCompositeProperties((IReadVariableAction)element);
                },
                ["ReclassifyObjectAction"] = element =>
                {
                    var reclassifyObjectActionComparer = new ReclassifyObjectActionComparer();
                    return reclassifyObjectActionComparer.QueryCompositeProperties((IReclassifyObjectAction)element);
                },
                ["ReduceAction"] = element =>
                {
                    var reduceActionComparer = new ReduceActionComparer();
                    return reduceActionComparer.QueryCompositeProperties((IReduceAction)element);
                },
                ["RemoveStructuralFeatureValueAction"] = element =>
                {
                    var removeStructuralFeatureValueActionComparer = new RemoveStructuralFeatureValueActionComparer();
                    return removeStructuralFeatureValueActionComparer.QueryCompositeProperties((IRemoveStructuralFeatureValueAction)element);
                },
                ["RemoveVariableValueAction"] = element =>
                {
                    var removeVariableValueActionComparer = new RemoveVariableValueActionComparer();
                    return removeVariableValueActionComparer.QueryCompositeProperties((IRemoveVariableValueAction)element);
                },
                ["ReplyAction"] = element =>
                {
                    var replyActionComparer = new ReplyActionComparer();
                    return replyActionComparer.QueryCompositeProperties((IReplyAction)element);
                },
                ["SendObjectAction"] = element =>
                {
                    var sendObjectActionComparer = new SendObjectActionComparer();
                    return sendObjectActionComparer.QueryCompositeProperties((ISendObjectAction)element);
                },
                ["SendSignalAction"] = element =>
                {
                    var sendSignalActionComparer = new SendSignalActionComparer();
                    return sendSignalActionComparer.QueryCompositeProperties((ISendSignalAction)element);
                },
                ["SequenceNode"] = element =>
                {
                    var sequenceNodeComparer = new SequenceNodeComparer();
                    return sequenceNodeComparer.QueryCompositeProperties((ISequenceNode)element);
                },
                ["StartClassifierBehaviorAction"] = element =>
                {
                    var startClassifierBehaviorActionComparer = new StartClassifierBehaviorActionComparer();
                    return startClassifierBehaviorActionComparer.QueryCompositeProperties((IStartClassifierBehaviorAction)element);
                },
                ["StartObjectBehaviorAction"] = element =>
                {
                    var startObjectBehaviorActionComparer = new StartObjectBehaviorActionComparer();
                    return startObjectBehaviorActionComparer.QueryCompositeProperties((IStartObjectBehaviorAction)element);
                },
                ["StructuredActivityNode"] = element =>
                {
                    var structuredActivityNodeComparer = new StructuredActivityNodeComparer();
                    return structuredActivityNodeComparer.QueryCompositeProperties((IStructuredActivityNode)element);
                },
                ["TestIdentityAction"] = element =>
                {
                    var testIdentityActionComparer = new TestIdentityActionComparer();
                    return testIdentityActionComparer.QueryCompositeProperties((ITestIdentityAction)element);
                },
                ["UnmarshallAction"] = element =>
                {
                    var unmarshallActionComparer = new UnmarshallActionComparer();
                    return unmarshallActionComparer.QueryCompositeProperties((IUnmarshallAction)element);
                },
                ["ValuePin"] = element =>
                {
                    var valuePinComparer = new ValuePinComparer();
                    return valuePinComparer.QueryCompositeProperties((IValuePin)element);
                },
            };
        }

        /// <summary>
        /// Gets the names of the metaclasses that are supported
        /// </summary>
        public IReadOnlyCollection<string> Metaclasses => this.comparerCache.Keys;

        /// <summary>
        /// Compares the properties of two <see cref="IElement"/>s, other than the elements that they contain
        /// </summary>
        /// <param name="metaclass">
        /// The name of the metaclass whose properties are compared, both elements are an instance of it
        /// </param>
        /// <param name="oldElement">
        /// The <see cref="IElement"/> in the old model
        /// </param>
        /// <param name="newElement">
        /// The <see cref="IElement"/> in the new model
        /// </param>
        /// <param name="comparisonContext">
        /// The <see cref="IComparisonContext"/> that compares the values
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// thrown when the <paramref name="metaclass"/> is not supported and no <see cref="IElementComparer{TElement}"/>
        /// was found
        /// </exception>
        public void Compare(string metaclass, IElement oldElement, IElement newElement, IComparisonContext comparisonContext)
        {
            if (metaclass == null)
            {
                throw new ArgumentNullException(nameof(metaclass));
            }

            if (!this.comparerCache.TryGetValue(metaclass, out var comparer))
            {
                throw new InvalidOperationException($"No comparer found for type {metaclass}");
            }

            comparer(oldElement, newElement, comparisonContext);
        }

        /// <summary>
        /// Queries the composite properties of the <see cref="IElement"/>, which hold the elements that it contains
        /// </summary>
        /// <param name="element">
        /// The subject <see cref="IElement"/>
        /// </param>
        /// <returns>
        /// The <see cref="CompositeProperty"/> instances, ordered by name
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// thrown when the concrete type of the <see cref="IElement"/> is not supported and no
        /// <see cref="IElementComparer{TElement}"/> was found
        /// </exception>
        public IEnumerable<CompositeProperty> QueryCompositeProperties(IElement element)
        {
            if (element == null)
            {
                throw new ArgumentNullException(nameof(element));
            }

            var typeName = element.GetType().Name;

            if (!this.compositePropertiesCache.TryGetValue(typeName, out var queryCompositeProperties))
            {
                throw new InvalidOperationException($"No comparer found for type {typeName}");
            }

            return queryCompositeProperties(element);
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
