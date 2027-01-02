// -------------------------------------------------------------------------------------------------
// <copyright file="StereoTypeApplicationComparerTestFixture.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Tests.Comparison.Comparers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using NUnit.Framework;

    using uml4net.Extensions.Comparison;
    using uml4net.Extensions.Comparison.Comparers;
    using uml4net.Extensions.Comparison.Matching;
    using uml4net.Profiling;

    /// <summary>
    /// Suite of tests for the <see cref="StereoTypeApplicationComparer"/> class
    /// </summary>
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    public class StereoTypeApplicationComparerTestFixture
    {
        private const string Profile =
            """
            <uml:Profile xmi:type="uml:Profile" xmi:id="profile" name="CustomProfile" URI="http://www.example.org/custom">
              <packagedElement xmi:type="uml:Stereotype" xmi:id="Tracked" name="Tracked">
                <ownedAttribute xmi:type="uml:Property" xmi:id="Tracked-status" name="status">
                  <type href="http://www.omg.org/spec/UML/20161101/PrimitiveTypes.xmi#String"/>
                </ownedAttribute>
                <ownedAttribute xmi:type="uml:Property" xmi:id="Tracked-steps" name="steps" isOrdered="true">
                  <type href="http://www.omg.org/spec/UML/20161101/PrimitiveTypes.xmi#String"/>
                  <upperValue xmi:type="uml:LiteralUnlimitedNatural" xmi:id="Tracked-steps-upper" value="*"/>
                </ownedAttribute>
                <ownedAttribute xmi:type="uml:Property" xmi:id="Tracked-tracedTo" name="tracedTo">
                  <type href="http://www.omg.org/spec/UML/20161101/UML.xmi#NamedElement"/>
                  <upperValue xmi:type="uml:LiteralUnlimitedNatural" xmi:id="Tracked-tracedTo-upper" value="*"/>
                </ownedAttribute>
              </packagedElement>
            </uml:Profile>
            """;

        /// <summary>
        /// Gets a model with two classes
        /// </summary>
        /// <param name="prefix">The prefix of the identifiers</param>
        /// <returns>The model</returns>
        private static string QueryModel(string prefix = "")
        {
            return $"""
                    <uml:Model xmi:type="uml:Model" xmi:id="{prefix}model" name="Model">
                      <packagedElement xmi:type="uml:Class" xmi:id="{prefix}a" name="A"/>
                      <packagedElement xmi:type="uml:Class" xmi:id="{prefix}b" name="B"/>
                    </uml:Model>
                    """;
        }

        /// <summary>
        /// Compares two models
        /// </summary>
        /// <param name="oldModel">The old model</param>
        /// <param name="newModel">The new model</param>
        /// <returns>The <see cref="ComparisonResult"/></returns>
        private static ComparisonResult Compare(string oldModel, string newModel)
        {
            using var comparer = UmlComparerBuilder.Create().Build();

            return comparer.Compare(TestModel.Parse(oldModel), TestModel.Parse(newModel));
        }

        /// <summary>
        /// Compares two versions of the applications
        /// </summary>
        /// <param name="oldApplications">The applications in the old model</param>
        /// <param name="newApplications">The applications in the new model</param>
        /// <param name="withProfile">A value indicating whether the profile is loaded</param>
        /// <returns>The <see cref="ComparisonResult"/></returns>
        private static ComparisonResult CompareApplications(string oldApplications, string newApplications, bool withProfile)
        {
            var model = (withProfile ? Profile : string.Empty) + QueryModel();

            return Compare(model + oldApplications, model + newApplications);
        }

        [Test]
        public void Verify_that_an_application_that_is_added_or_removed_is_reported_on_the_extended_element([Values] bool withProfile)
        {
            const string Application = """<custom:Tracked xmi:id="s" base_Class="a" status="draft"/>""";

            var added = CompareApplications(string.Empty, Application, withProfile).Changes.Single();
            var removed = CompareApplications(Application, string.Empty, withProfile).Changes.Single();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(added.Kind, Is.EqualTo(ModelChangeKind.Added));
                Assert.That(added.Element.XmiId, Is.EqualTo("a"));
                Assert.That(added.StereotypeName, Does.EndWith("::Tracked"));
                Assert.That(added.PropertyName, Is.Null);
                Assert.That(added.OldStereoTypeApplication, Is.Null);
                Assert.That(added.NewStereoTypeApplication.XmiId, Is.EqualTo("s"));
                Assert.That(added.Match, Is.Not.Null);

                Assert.That(removed.Kind, Is.EqualTo(ModelChangeKind.Removed));
                Assert.That(removed.Element.XmiId, Is.EqualTo("a"));
                Assert.That(removed.OldStereoTypeApplication.XmiId, Is.EqualTo("s"));
                Assert.That(removed.NewStereoTypeApplication, Is.Null);
            }
        }

        [TestCase("", "status=\"draft\"", ModelChangeKind.Added, null, "draft")]
        [TestCase("status=\"draft\"", "", ModelChangeKind.Removed, "draft", null)]
        [TestCase("status=\"draft\"", "status=\"final\"", ModelChangeKind.Changed, "draft", "final")]
        public void Verify_that_a_tagged_value_that_is_added_removed_or_changed_is_reported(string oldValue, string newValue, ModelChangeKind kind, string expectedOldValue, string expectedNewValue)
        {
            foreach (var withProfile in new[] { true, false })
            {
                var change = CompareApplications($"""<custom:Tracked xmi:id="s" base_Class="a" {oldValue}/>""", $"""<custom:Tracked xmi:id="s" base_Class="a" {newValue}/>""", withProfile).Changes.Single();

                using (Assert.EnterMultipleScope())
                {
                    Assert.That(change.Kind, Is.EqualTo(kind));
                    Assert.That(change.Element.XmiId, Is.EqualTo("a"));
                    Assert.That(change.StereotypeName, Is.EqualTo(withProfile ? "CustomProfile::Tracked" : "custom::Tracked"));
                    Assert.That(change.PropertyName, Is.EqualTo("status"));
                    Assert.That(change.OldValue, Is.EqualTo(expectedOldValue));
                    Assert.That(change.NewValue, Is.EqualTo(expectedNewValue));
                }
            }
        }

        [Test]
        public void Verify_that_an_attribute_is_equal_to_an_element([Values] bool withProfile)
        {
            var result = CompareApplications("""<custom:Tracked xmi:id="s" base_Class="a" status="draft"/>""", """<custom:Tracked xmi:id="s" base_Class="a"><status>draft</status></custom:Tracked>""", withProfile);

            Assert.That(result.HasChanges, Is.False, result.Describe());
        }

        [Test]
        public void Verify_that_a_tagged_value_that_refers_to_an_element_follows_the_matches([Values] bool withProfile)
        {
            var profile = withProfile ? Profile : string.Empty;

            var oldModel = profile + QueryModel() + """<custom:Tracked xmi:id="s" base_Class="a" tracedTo="b"/>""";
            var sameModel = profile + QueryModel("other-") + """<custom:Tracked xmi:id="t" base_Class="other-a" tracedTo="other-b"/>""";
            var changedModel = profile + QueryModel("other-") + """<custom:Tracked xmi:id="t" base_Class="other-a" tracedTo="other-a"/>""";

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Compare(oldModel, sameModel).HasChanges, Is.False);

                var change = Compare(oldModel, changedModel).Changes.Single();
                Assert.That(change.PropertyName, Is.EqualTo("tracedTo"));
                Assert.That(((IXmiElement)change.OldValue).XmiId, Is.EqualTo("b"));
                Assert.That(((IXmiElement)change.NewValue).XmiId, Is.EqualTo("other-a"));
            }
        }

        [Test]
        public void Verify_that_a_tagged_value_that_refers_to_another_application_follows_the_matches([Values] bool withProfile)
        {
            static string Applications(string prefix, string parent) =>
                $"""
                 <custom:Tracked xmi:id="{prefix}1" base_Class="a"/>
                 <custom:Tracked xmi:id="{prefix}2" base_Class="a"/>
                 <custom:Tracked xmi:id="{prefix}3" base_Class="b" parent="{prefix}{parent}"/>
                 """;

            var same = CompareApplications(Applications("s", "1"), Applications("t", "1"), withProfile);
            var otherApplication = CompareApplications(Applications("s", "1"), Applications("t", "2"), withProfile);
            var otherElement = CompareApplications(Applications("s", "1"), Applications("t", "3"), withProfile);
            var unknown = CompareApplications(Applications("s", "1"), Applications("t", "4"), withProfile);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(same.HasChanges, Is.False, same.Describe());

                var change = otherApplication.Changes.Single();
                Assert.That(change.Kind, Is.EqualTo(ModelChangeKind.Changed));
                Assert.That(change.PropertyName, Is.EqualTo("parent"));
                Assert.That(((StereoTypeApplication)change.OldValue).XmiId, Is.EqualTo("s1"));
                Assert.That(((StereoTypeApplication)change.NewValue).XmiId, Is.EqualTo("t2"));

                Assert.That(((StereoTypeApplication)otherElement.Changes.Single().NewValue).XmiId, Is.EqualTo("t3"));
                Assert.That(unknown.Changes.Single().NewValue, Is.EqualTo("t4"));
            }
        }

        [Test]
        public void Verify_that_a_reference_that_can_not_be_resolved_is_compared_as_text()
        {
            var result = CompareApplications("""<custom:Tracked xmi:id="s" base_Class="a" tracedTo="b missing"/>""", """<custom:Tracked xmi:id="s" base_Class="a" tracedTo="b absent"/>""", true);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Changes.Single().OldValue, Is.EqualTo("b missing"));
                Assert.That(result.Changes.Single().NewValue, Is.EqualTo("b absent"));
            }
        }

        [Test]
        public void Verify_that_the_order_of_values_is_reported_for_an_ordered_property_only()
        {
            static string Application(string name, params string[] values) => $"""<custom:Tracked xmi:id="s" base_Class="a">{string.Concat(values.Select(x => $"<{name}>{x}</{name}>"))}</custom:Tracked>""";

            var reordered = CompareApplications(Application("steps", "x", "y"), Application("steps", "y", "x"), true).Changes.Single();
            var changed = CompareApplications(Application("steps", "x", "y"), Application("steps", "x", "z"), true).Changes.Single();
            var extended = CompareApplications(Application("steps", "x"), Application("steps", "x", "x"), true).Changes.Single();
            var unordered = CompareApplications(
                """<custom:Tracked xmi:id="s" base_Class="a" tracedTo="a b"/>""",
                """<custom:Tracked xmi:id="s" base_Class="a" tracedTo="b a"/>""", true);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(reordered.Kind, Is.EqualTo(ModelChangeKind.Reordered));
                Assert.That(reordered.OldValue, Is.EqualTo(new List<object> { "x", "y" }));
                Assert.That(changed.Kind, Is.EqualTo(ModelChangeKind.Changed));
                Assert.That(extended.Kind, Is.EqualTo(ModelChangeKind.Changed));
                Assert.That(unordered.HasChanges, Is.False, unordered.Describe());
            }
        }

        [Test]
        public void Verify_that_several_applications_of_a_stereotype_are_paired_on_identifier_and_then_on_order()
        {
            static string Application(string identifier, string status) => $"""<custom:Tracked xmi:id="{identifier}" base_Class="a" status="{status}"/>""";

            var onIdentifier = CompareApplications(Application("s1", "x") + Application("s2", "y"), Application("s2", "y") + Application("s1", "z"), true).Changes.Single();
            var onOrder = CompareApplications(Application("s1", "x") + Application("s2", "y"), Application("t1", "x") + Application("t2", "z"), true).Changes.Single();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(onIdentifier.OldValue, Is.EqualTo("x"));
                Assert.That(onIdentifier.NewValue, Is.EqualTo("z"));
                Assert.That(onOrder.OldValue, Is.EqualTo("y"));
                Assert.That(onOrder.NewValue, Is.EqualTo("z"));
            }
        }

        [Test]
        public void Verify_that_the_result_says_which_stereotypes_are_compared_as_text()
        {
            const string Application = """<custom:Tracked xmi:id="s" base_Class="a" status="draft"/>""";

            using (Assert.EnterMultipleScope())
            {
                Assert.That(CompareApplications(Application, Application, true).StereotypesComparedAsText, Is.Empty);
                Assert.That(CompareApplications(Application, Application, false).StereotypesComparedAsText, Is.EqualTo(new[] { "custom::Tracked" }));

                // one of the models has the profile
                var result = Compare(QueryModel() + Application, Profile + QueryModel() + Application);
                Assert.That(result.StereotypesComparedAsText, Is.EqualTo(new[] { "CustomProfile::Tracked" }));
                Assert.That(result.Changes.Any(x => x.StereotypeName != null), Is.False, result.Describe());
            }
        }

        [Test]
        public void Verify_that_stereotypes_can_be_left_out()
        {
            using var comparer = UmlComparerBuilder.Create().UsingSettings(x => x.IncludeStereotypes = false).Build();

            var result = comparer.Compare(TestModel.Parse(QueryModel() + """<custom:Tracked xmi:id="s" base_Class="a"/>"""), TestModel.Parse(QueryModel()));

            Assert.That(result.HasChanges, Is.False);
        }

        [Test]
        public void Verify_that_arguments_are_checked()
        {
            var packages = TestModel.Parse(QueryModel());
            var facade = new ElementComparerFacade();
            var model = new ModelIndex(packages, facade);
            var matchingContext = new MatchingContext(model, model);
            matchingContext.TryMatch(model.Roots[0], model.Roots[0], new RootPackageMatchingStrategy());

            var comparer = new StereoTypeApplicationComparer();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(() => comparer.Compare(null, matchingContext, new HashSet<string>()), Throws.ArgumentNullException);
                Assert.That(() => comparer.Compare(matchingContext.Matches[0], null, new HashSet<string>()), Throws.ArgumentNullException);
                Assert.That(() => comparer.Compare(matchingContext.Matches[0], matchingContext, null), Throws.ArgumentNullException);
            }
        }
    }
}
