// -------------------------------------------------------------------------------------------------
// <copyright file="MatchingStrategyTestFixture.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Tests.Comparison.Matching
{
    using System.Linq;

    using Moq;

    using NUnit.Framework;

    using uml4net.Extensions.Comparison;
    using uml4net.Extensions.Comparison.Comparers;
    using uml4net.Extensions.Comparison.Matching;
    using uml4net.Extensions.Comparison.Settings;
    using uml4net.Packages;
    using uml4net.StructuredClassifiers;

    /// <summary>
    /// Suite of tests for the implementations of <see cref="IMatchingStrategy"/> and the classes that they use
    /// </summary>
    [TestFixture]
    public class MatchingStrategyTestFixture
    {
        /// <summary>
        /// A model in which each element with a % in its identifier has no name, and refers to other elements
        /// </summary>
        private const string Model =
            """
            <uml:Package xmi:type="uml:Package" xmi:id="model" name="Model">
              <packagedElement xmi:type="uml:Package" xmi:id="a" name="A">
                <packageImport xmi:type="uml:PackageImport" xmi:id="%import-c" importedPackage="c"/>
                <packageImport xmi:type="uml:PackageImport" xmi:id="%import-b" importedPackage="b"/>
                <elementImport xmi:type="uml:ElementImport" xmi:id="%import-two" importedElement="two"/>
                <elementImport xmi:type="uml:ElementImport" xmi:id="%import-one" importedElement="one"/>
                <packageMerge xmi:type="uml:PackageMerge" xmi:id="%merge-c" mergedPackage="c"/>
                <packageMerge xmi:type="uml:PackageMerge" xmi:id="%merge-b" mergedPackage="b"/>
                <packagedElement xmi:type="uml:Dependency" xmi:id="%depend-two" client="one" supplier="two"/>
                <packagedElement xmi:type="uml:Dependency" xmi:id="%depend-one" client="two" supplier="one"/>
                <packagedElement xmi:type="uml:InstanceSpecification" xmi:id="instance" name="instance" classifier="one">
                  <slot xmi:type="uml:Slot" xmi:id="%slot-right" definingFeature="right"/>
                  <slot xmi:type="uml:Slot" xmi:id="%slot-left" definingFeature="left"/>
                </packagedElement>
              </packagedElement>
              <packagedElement xmi:type="uml:Package" xmi:id="b" name="B">
                <packagedElement xmi:type="uml:Interface" xmi:id="first" name="First"/>
                <packagedElement xmi:type="uml:Interface" xmi:id="second" name="Second"/>
                <packagedElement xmi:type="uml:Class" xmi:id="one" name="One">
                  <interfaceRealization xmi:type="uml:InterfaceRealization" xmi:id="%realize-second" client="one" supplier="second" contract="second"/>
                  <interfaceRealization xmi:type="uml:InterfaceRealization" xmi:id="%realize-first" client="one" supplier="first" contract="first"/>
                  <ownedAttribute xmi:type="uml:Property" xmi:id="left" name="left" type="two" aggregation="composite"/>
                  <ownedAttribute xmi:type="uml:Property" xmi:id="right" name="right" type="two" aggregation="composite"/>
                  <ownedConnector xmi:type="uml:Connector" xmi:id="connector" name="connector">
                    <end xmi:type="uml:ConnectorEnd" xmi:id="%end-right" role="right"/>
                    <end xmi:type="uml:ConnectorEnd" xmi:id="%end-left" role="left"/>
                  </ownedConnector>
                </packagedElement>
                <packagedElement xmi:type="uml:Class" xmi:id="two" name="Two"/>
              </packagedElement>
              <packagedElement xmi:type="uml:Package" xmi:id="c" name="C">
                <packagedElement xmi:type="uml:StateMachine" xmi:id="machine" name="Machine">
                  <region xmi:type="uml:Region" xmi:id="region" name="region">
                    <subvertex xmi:type="uml:State" xmi:id="on" name="on"/>
                    <subvertex xmi:type="uml:State" xmi:id="off" name="off"/>
                    <transition xmi:type="uml:Transition" xmi:id="%to-off" source="on" target="off">
                      <trigger xmi:type="uml:Trigger" xmi:id="%trigger-two" event="event-two"/>
                      <trigger xmi:type="uml:Trigger" xmi:id="%trigger-one" event="event-one"/>
                    </transition>
                    <transition xmi:type="uml:Transition" xmi:id="%to-on" source="off" target="on"/>
                  </region>
                </packagedElement>
                <packagedElement xmi:type="uml:AnyReceiveEvent" xmi:id="event-one" name="EventOne"/>
                <packagedElement xmi:type="uml:AnyReceiveEvent" xmi:id="event-two" name="EventTwo"/>
                <packagedElement xmi:type="uml:Activity" xmi:id="activity" name="Activity">
                  <node xmi:type="uml:InitialNode" xmi:id="start" name="start"/>
                  <node xmi:type="uml:MergeNode" xmi:id="middle" name="middle"/>
                  <node xmi:type="uml:ActivityFinalNode" xmi:id="stop" name="stop"/>
                  <edge xmi:type="uml:ControlFlow" xmi:id="%edge-stop" source="middle" target="stop"/>
                  <edge xmi:type="uml:ControlFlow" xmi:id="%edge-middle" source="start" target="middle"/>
                </packagedElement>
              </packagedElement>
            </uml:Package>
            """;

        [Test]
        public void Verify_that_elements_without_name_are_matched_on_the_elements_that_they_refer_to()
        {
            using var comparer = UmlComparerBuilder.Create().Build();

            var result = comparer.Compare(TestModel.Parse(Model.Replace("%", "old-")), TestModel.Parse(Model.Replace("%", "new-")));

            var matches = result.Matches.Where(x => x.OldElement.XmiId.StartsWith("old-")).ToList();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Changes, Is.Empty, result.Describe());
                Assert.That(matches, Has.Count.EqualTo(Model.Split('%').Length - 1));
                Assert.That(matches.Select(x => x.StrategyName).Distinct(), Is.EqualTo(new[] { "role" }));
                Assert.That(matches.Select(x => x.NewElement.XmiId), Is.EqualTo(matches.Select(x => x.OldElement.XmiId.Replace("old-", "new-"))));
            }
        }

        [Test]
        public void Verify_that_a_package_that_is_provided_with_its_owner_is_compared_once()
        {
            var oldRoot = (IPackage)TestModel.Parse(Model)[0];
            var newRoot = (IPackage)TestModel.Parse(Model.Replace("name=\"One\"", "name=\"Uno\""))[0];

            using var comparer = UmlComparerBuilder.Create().Build();

            var result = comparer.Compare([oldRoot, oldRoot.NestedPackage.Single(x => x.Name == "B")], [newRoot.NestedPackage.Single(x => x.Name == "B"), newRoot]);

            Assert.That(result.Changes.Select(x => x.Kind), Is.EqualTo(new[] { ModelChangeKind.Renamed }), result.Describe());
        }

        [Test]
        public void Verify_that_arguments_are_checked()
        {
            var facade = new ElementComparerFacade();
            var calculator = new ElementKeyCalculator(facade);
            var model = new ModelIndex(TestModel.Parse(Model), facade);
            var context = new MatchingContext(model, model);
            var strategy = new XmiIdMatchingStrategy(calculator);
            var node = model.Roots[0];

            using (Assert.EnterMultipleScope())
            {
                Assert.That(() => new ElementMatcher(null), Throws.ArgumentNullException);
                Assert.That(() => new ModelIndex(null, facade), Throws.ArgumentNullException);
                Assert.That(() => new ModelIndex(Enumerable.Empty<IPackage>(), null), Throws.ArgumentNullException);
                Assert.That(() => new MatchingContext(null, model), Throws.ArgumentNullException);
                Assert.That(() => new MatchingContext(model, null), Throws.ArgumentNullException);

                Assert.That(() => new XmiIdMatchingStrategy(null), Throws.ArgumentNullException);
                Assert.That(() => new QualifiedNameMatchingStrategy(null), Throws.ArgumentNullException);
                Assert.That(() => new RoleMatchingStrategy(null), Throws.ArgumentNullException);
                Assert.That(() => new SimilarityMatchingStrategy(null, new DefaultComparerSettings()), Throws.ArgumentNullException);
                Assert.That(() => new SimilarityMatchingStrategy(facade, null), Throws.ArgumentNullException);

                Assert.That(() => strategy.Match(null), Throws.ArgumentNullException);
                Assert.That(() => new RootPackageMatchingStrategy().Match(null), Throws.ArgumentNullException);
                Assert.That(() => new QualifiedNameMatchingStrategy(calculator).Match(null), Throws.ArgumentNullException);

                Assert.That(() => context.TryMatch(null, node, strategy), Throws.ArgumentNullException);
                Assert.That(() => context.TryMatch(node, null, strategy), Throws.ArgumentNullException);
                Assert.That(() => context.TryMatch(node, node, null), Throws.ArgumentNullException);
                Assert.That(() => context.QueryIdentity(null, node.Element), Throws.ArgumentNullException);

                Assert.That(() => calculator.QueryRoleKey(null, model, context), Throws.ArgumentNullException);
                Assert.That(() => calculator.QueryRoleKey(node, model, null), Throws.ArgumentNullException);
                Assert.That(() => calculator.QueryContentKey(null, model, context), Throws.ArgumentNullException);
            }
        }

        [Test]
        public void Verify_that_elements_with_another_metaclass_are_not_matched()
        {
            var facade = new ElementComparerFacade();
            var oldModel = new ModelIndex(TestModel.Parse(Model), facade);
            var newModel = new ModelIndex(TestModel.Parse(Model), facade);
            var context = new MatchingContext(oldModel, newModel);

            var oldClass = oldModel.Nodes.First(x => x.Element is IClass);
            var newPackage = newModel.Nodes.First(x => x.Element is IPackage && x.Owner != null);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(context.TryMatch(oldClass, newPackage, new RootPackageMatchingStrategy()), Is.False);
                Assert.That(context.Matches, Is.Empty);
            }
        }

        [Test]
        public void Verify_that_an_element_is_matched_once()
        {
            var facade = new ElementComparerFacade();
            var oldModel = new ModelIndex(TestModel.Parse(Model), facade);
            var newModel = new ModelIndex(TestModel.Parse(Model), facade);
            var context = new MatchingContext(oldModel, newModel);

            var strategy = new Mock<IMatchingStrategy>();
            strategy.Setup(x => x.Name).Returns("test");

            var oldClasses = oldModel.Nodes.Where(x => x.Element is IClass).ToList();
            var newClasses = newModel.Nodes.Where(x => x.Element is IClass).ToList();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(context.TryMatch(oldClasses[0], newClasses[0], strategy.Object), Is.True);
                Assert.That(context.TryMatch(oldClasses[0], newClasses[1], strategy.Object), Is.False);
                Assert.That(context.TryMatch(oldClasses[1], newClasses[0], strategy.Object), Is.False);
                Assert.That(context.Matches.Select(x => x.StrategyName), Is.EqualTo(new[] { "test" }));
            }
        }
    }
}
