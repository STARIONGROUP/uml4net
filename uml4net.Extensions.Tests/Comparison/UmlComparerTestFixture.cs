// -------------------------------------------------------------------------------------------------
// <copyright file="UmlComparerTestFixture.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Tests.Comparison
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    using Moq;

    using NUnit.Framework;

    using uml4net.Classification;
    using uml4net.CommonStructure;
    using uml4net.Extensions.Comparison;
    using uml4net.Extensions.Comparison.Comparers;
    using uml4net.Extensions.Comparison.Matching;
    using uml4net.Extensions.Comparison.Settings;
    using uml4net.Packages;
    using uml4net.StructuredClassifiers;
    using uml4net.Values;

    /// <summary>
    /// Suite of tests for the <see cref="UmlComparer"/> class
    /// </summary>
    [TestFixture]
    public class UmlComparerTestFixture
    {
        private const string Model =
            """
            <uml:Model xmi:type="uml:Model" xmi:id="model" name="Model">
              <packagedElement xmi:type="uml:Package" xmi:id="vehicles" name="Vehicles">
                <packagedElement xmi:type="uml:Class" xmi:id="vehicle" name="Vehicle">
                  <ownedComment xmi:type="uml:Comment" xmi:id="vehicle-comment" body="A vehicle."/>
                  <ownedAttribute xmi:type="uml:Property" xmi:id="vehicle-mass" name="mass" type="real"/>
                  <ownedAttribute xmi:type="uml:Property" xmi:id="vehicle-wheels" name="wheels" type="wheel" association="vehicle-wheel">
                    <lowerValue xmi:type="uml:LiteralInteger" xmi:id="vehicle-wheels-lower" value="2"/>
                    <upperValue xmi:type="uml:LiteralUnlimitedNatural" xmi:id="vehicle-wheels-upper" value="*"/>
                  </ownedAttribute>
                  <ownedOperation xmi:type="uml:Operation" xmi:id="vehicle-start" name="start">
                    <ownedParameter xmi:type="uml:Parameter" xmi:id="vehicle-start-key" name="key" type="real"/>
                  </ownedOperation>
                </packagedElement>
                <packagedElement xmi:type="uml:Class" xmi:id="wheel" name="Wheel">
                  <generalization xmi:type="uml:Generalization" xmi:id="wheel-part" general="part"/>
                </packagedElement>
                <packagedElement xmi:type="uml:Class" xmi:id="part" name="Part"/>
                <packagedElement xmi:type="uml:Association" xmi:id="vehicle-wheel" name="A_wheels_vehicle" memberEnd="vehicle-wheels vehicle-wheel-vehicle">
                  <ownedEnd xmi:type="uml:Property" xmi:id="vehicle-wheel-vehicle" name="vehicle" type="vehicle" association="vehicle-wheel"/>
                </packagedElement>
              </packagedElement>
              <packagedElement xmi:type="uml:Package" xmi:id="types" name="Types">
                <packagedElement xmi:type="uml:PrimitiveType" xmi:id="real" name="Real"/>
              </packagedElement>
            </uml:Model>
            """;

        /// <summary>
        /// Replaces a part of the <see cref="Model"/>, which has to exist
        /// </summary>
        /// <param name="oldText">The text that is replaced</param>
        /// <param name="newText">The text that takes its place</param>
        /// <param name="model">The model, the <see cref="Model"/> when it is null</param>
        /// <returns>The model</returns>
        private static string Edit(string oldText, string newText, string model = null)
        {
            model ??= Model;
            Assert.That(model, Does.Contain(oldText));

            return model.Replace(oldText, newText);
        }

        /// <summary>
        /// Compares two models
        /// </summary>
        /// <param name="oldModel">The old model</param>
        /// <param name="newModel">The new model</param>
        /// <param name="configure">The delegate that configures the settings</param>
        /// <returns>The <see cref="ComparisonResult"/></returns>
        private static ComparisonResult Compare(string oldModel, string newModel, UmlComparerBuilder.ConfigureUmlComparerSettings configure = null)
        {
            using var comparer = UmlComparerBuilder.Create()
                .UsingSettings(configure ?? (_ => { }))
                .WithLogger(NullLoggerFactory.Instance)
                .Build();

            return comparer.Compare(TestModel.Parse(oldModel), TestModel.Parse(newModel));
        }

        /// <summary>
        /// Queries the identifier of each change: its kind, the element and the property
        /// </summary>
        /// <param name="result">The <see cref="ComparisonResult"/></param>
        /// <returns>The identifiers</returns>
        private static List<string> Summarize(ComparisonResult result)
        {
            return result.Changes.Select(x => $"{x.Kind} {x.Element.XmiId} {x.StereotypeName} {x.PropertyName}".Replace("  ", " ").TrimEnd()).ToList();
        }

        [Test]
        public void Verify_that_an_element_that_is_added_or_removed_is_reported_once()
        {
            const string AddedClass = """
                                      <packagedElement xmi:type="uml:Class" xmi:id="engine" name="Engine"><ownedAttribute xmi:type="uml:Property" xmi:id="engine-power" name="power" type="real"/></packagedElement><packagedElement xmi:type="uml:Class" xmi:id="part"
                                      """;

            var otherModel = Edit("""<packagedElement xmi:type="uml:Class" xmi:id="part" """.TrimEnd(), AddedClass);

            var added = Compare(Model, otherModel);
            var removed = Compare(otherModel, Model);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(added), Is.EqualTo(new[] { "Added engine" }));
                Assert.That(added.Changes[0].OldElement, Is.Null);
                Assert.That(added.Changes[0].Match, Is.Null);

                Assert.That(Summarize(removed), Is.EqualTo(new[] { "Removed engine" }));
                Assert.That(removed.Changes[0].NewElement, Is.Null);
                Assert.That(removed.Changes[0].Element, Is.SameAs(removed.Changes[0].OldElement));
                Assert.That(removed.QueryNumberOfChanges(ModelChangeKind.Removed), Is.EqualTo(1));
                Assert.That(removed.QueryNumberOfChanges(ModelChangeKind.Added), Is.Zero);
            }
        }

        [Test]
        public void Verify_that_a_rename_is_reported_as_renamed_and_references_to_the_element_are_not_changed()
        {
            var result = Compare(Model, Edit("name=\"Wheel\"", "name=\"Tyre\""));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Renamed wheel name" }));
                Assert.That(result.Changes[0].OldValue, Is.EqualTo("Wheel"));
                Assert.That(result.Changes[0].NewValue, Is.EqualTo("Tyre"));
                Assert.That(result.Changes[0].Match.StrategyName, Is.EqualTo("xmi:id"));
            }
        }

        [Test]
        public void Verify_that_a_moved_element_is_reported_as_moved()
        {
            const string Part = """<packagedElement xmi:type="uml:Class" xmi:id="part" name="Part"/>""";

            var newModel = Edit(Part, string.Empty);
            newModel = Edit("""<packagedElement xmi:type="uml:PrimitiveType" """.TrimEnd(), $"""{Part}<packagedElement xmi:type="uml:PrimitiveType" """.TrimEnd(), newModel);

            var result = Compare(Model, newModel);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Moved part owner" }));
                Assert.That(((INamedElement)result.Changes[0].OldValue).Name, Is.EqualTo("Vehicles"));
                Assert.That(((INamedElement)result.Changes[0].NewValue).Name, Is.EqualTo("Types"));
            }
        }

        [Test]
        public void Verify_that_a_changed_value_is_reported()
        {
            var result = Compare(Model, Edit("name=\"mass\"", "name=\"mass\" isReadOnly=\"true\""));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Changed vehicle-mass isReadOnly" }));
                Assert.That(result.Changes[0].OldValue, Is.False);
                Assert.That(result.Changes[0].NewValue, Is.True);
            }
        }

        [Test]
        public void Verify_that_a_changed_reference_is_reported()
        {
            var result = Compare(Model, Edit("name=\"mass\" type=\"real\"", "name=\"mass\" type=\"part\""));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Changed vehicle-mass type" }));
                Assert.That(((INamedElement)result.Changes[0].OldValue).Name, Is.EqualTo("Real"));
                Assert.That(((INamedElement)result.Changes[0].NewValue).Name, Is.EqualTo("Part"));
            }
        }

        [Test]
        public void Verify_that_a_removed_reference_is_reported()
        {
            var result = Compare(Model, Edit("name=\"mass\" type=\"real\"", "name=\"mass\""));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Changed vehicle-mass type" }));
                Assert.That(result.Changes[0].NewValue, Is.Null);
            }
        }

        [Test]
        public void Verify_that_a_changed_order_is_reported_for_an_ordered_property_only()
        {
            const string Mass = """<ownedAttribute xmi:type="uml:Property" xmi:id="vehicle-mass" name="mass" type="real"/>""";
            const string Operation = """<ownedOperation xmi:type="uml:Operation" xmi:id="vehicle-start" """;
            const string Part = """<packagedElement xmi:type="uml:Class" xmi:id="part" name="Part"/>""";
            const string Vehicle = """<packagedElement xmi:type="uml:Class" xmi:id="vehicle" """;

            var reorderedAttributes = Edit(Operation, $"{Mass}{Operation}", Edit(Mass, string.Empty));
            var reorderedClasses = Edit(Vehicle, $"{Part}{Vehicle}", Edit(Part, string.Empty));

            var result = Compare(Model, reorderedAttributes);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Reordered vehicle ownedAttribute" }));
                Assert.That(((IEnumerable<object>)result.Changes[0].OldValue).Cast<IProperty>().Select(x => x.Name), Is.EqualTo(new[] { "mass", "wheels" }));
                Assert.That(((IEnumerable<object>)result.Changes[0].NewValue).Cast<IProperty>().Select(x => x.Name), Is.EqualTo(new[] { "wheels", "mass" }));

                Assert.That(Summarize(Compare(Model, reorderedClasses)), Is.Empty);
            }
        }

        [Test]
        public void Verify_that_an_implicit_multiplicity_is_equal_to_an_explicit_one()
        {
            var explicitModel = Edit("""name="mass" type="real"/>""",
                """name="mass" type="real"><lowerValue xmi:type="uml:LiteralInteger" xmi:id="mass-lower" value="1"/><upperValue xmi:type="uml:LiteralUnlimitedNatural" xmi:id="mass-upper" value="1"/></ownedAttribute>""");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(Compare(Model, explicitModel)), Is.Empty);
                Assert.That(Summarize(Compare(explicitModel, Model)), Is.Empty);
                Assert.That(Summarize(Compare(Model, Edit("value=\"*\"", "value=\"-1\""))), Is.Empty);
            }
        }

        [Test]
        public void Verify_that_a_changed_multiplicity_is_reported_on_the_element()
        {
            var result = Compare(Model, Edit("value=\"2\"", "value=\"4\"", Edit("value=\"*\"", "value=\"4\"")));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Changed vehicle-wheels lower", "Changed vehicle-wheels upper" }));
                Assert.That(result.Changes.Select(x => x.OldValue), Is.EqualTo(new object[] { 2, "*" }));
                Assert.That(result.Changes.Select(x => x.NewValue), Is.EqualTo(new object[] { 4, "4" }));
            }
        }

        [Test]
        public void Verify_that_a_multiplicity_that_is_not_a_literal_is_compared()
        {
            string Expression(string body) => Edit("""<upperValue xmi:type="uml:LiteralUnlimitedNatural" xmi:id="vehicle-wheels-upper" value="*"/>""",
                $"""<upperValue xmi:type="uml:OpaqueExpression" xmi:id="vehicle-wheels-upper"><body>{body}</body></upperValue>""");

            var result = Compare(Expression("n"), Expression("2 * n"));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Changed vehicle-wheels-upper body" }));
                Assert.That(result.Changes[0].NewValue, Is.EqualTo(new[] { "2 * n" }));
            }
        }

        [Test]
        public void Verify_that_an_ordered_list_of_values_is_compared()
        {
            string Expression(string bodies) => Edit("""<upperValue xmi:type="uml:LiteralUnlimitedNatural" xmi:id="vehicle-wheels-upper" value="*"/>""",
                $"""<upperValue xmi:type="uml:OpaqueExpression" xmi:id="vehicle-wheels-upper">{bodies}</upperValue>""");

            var result = Compare(Expression("<body>a</body><body>b</body>"), Expression("<body>b</body><body>a</body>"));

            Assert.That(Summarize(result), Is.EqualTo(new[] { "Reordered vehicle-wheels-upper body" }));
        }

        [Test]
        public void Verify_that_changed_documentation_is_told_apart()
        {
            var result = Compare(Model, Edit("A vehicle.", "A vehicle with wheels."));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Changed vehicle-comment body" }));
                Assert.That(result.Changes[0].IsDocumentation, Is.True);

                Assert.That(Compare(Model, Edit("A vehicle.", "Another."), x => x.IncludeDocumentation = false).HasChanges, Is.False);
            }
        }

        [Test]
        public void Verify_that_a_line_ending_is_not_content()
        {
            Assert.That(Summarize(Compare(Edit("A vehicle.", "A&#xD;&#xA;vehicle."), Edit("A vehicle.", "A&#xA;vehicle."))), Is.Empty);
        }

        [Test]
        public void Verify_that_a_position_based_identifier_of_an_element_without_name_is_overruled_by_its_content()
        {
            const string First = """<ownedComment xmi:type="uml:Comment" xmi:id="comment.0" body="First."/>""";

            var oldModel = Edit("""<ownedComment xmi:type="uml:Comment" xmi:id="vehicle-comment" body="A vehicle."/>""",
                $"""{First}<ownedComment xmi:type="uml:Comment" xmi:id="comment.1" body="Second."/>""");

            var newModel = Edit("""<ownedComment xmi:type="uml:Comment" xmi:id="vehicle-comment" body="A vehicle."/>""",
                """<ownedComment xmi:type="uml:Comment" xmi:id="comment.0" body="Inserted."/><ownedComment xmi:type="uml:Comment" xmi:id="comment.1" body="First."/><ownedComment xmi:type="uml:Comment" xmi:id="comment.2" body="Second."/>""");

            var result = Compare(oldModel, newModel);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Added comment.0" }));
                Assert.That(result.Matches.Where(x => x.OldElement is IComment).Select(x => x.StrategyName), Is.All.EqualTo("role"));
            }
        }

        [Test]
        public void Verify_that_a_position_based_identifier_of_a_generalization_is_overruled_by_its_general_classifier()
        {
            const string Generalization = """<generalization xmi:type="uml:Generalization" xmi:id="wheel-part" general="part"/>""";

            var oldModel = Edit(Generalization, """<generalization xmi:type="uml:Generalization" xmi:id="generalization.0" general="part"/>""");
            var newModel = Edit(Generalization, """<generalization xmi:type="uml:Generalization" xmi:id="generalization.0" general="vehicle"/><generalization xmi:type="uml:Generalization" xmi:id="generalization.1" general="part"/>""");

            Assert.That(Summarize(Compare(oldModel, newModel)), Is.EqualTo(new[] { "Added generalization.0" }));
        }

        [Test]
        public void Verify_that_the_general_classifier_of_a_generalization_can_change()
        {
            var result = Compare(Model, Edit("general=\"part\"", "general=\"vehicle\""));

            Assert.That(Summarize(result), Is.EqualTo(new[] { "Changed wheel-part general" }));
        }

        [Test]
        public void Verify_that_overloaded_operations_are_matched_on_the_types_of_their_parameters()
        {
            static string Operations(string first, string second, string prefix) =>
                $"""
                 <ownedOperation xmi:type="uml:Operation" xmi:id="{prefix}1" name="stop"><ownedParameter xmi:type="uml:Parameter" xmi:id="{prefix}1p" name="p" type="{first}"/></ownedOperation>
                 <ownedOperation xmi:type="uml:Operation" xmi:id="{prefix}2" name="stop"><ownedParameter xmi:type="uml:Parameter" xmi:id="{prefix}2p" name="p" type="{second}"/></ownedOperation>
                 <ownedOperation xmi:type="uml:Operation" xmi:id="vehicle-start" 
                 """.TrimEnd();

            const string Start = """<ownedOperation xmi:type="uml:Operation" xmi:id="vehicle-start" """;

            var result = Compare(Edit(Start.TrimEnd(), Operations("real", "part", "old")), Edit(Start.TrimEnd(), Operations("part", "real", "new")));

            var matches = result.Matches.Where(x => x.OldElement is IOperation).ToDictionary(x => x.OldElement.XmiId, x => x.NewElement.XmiId);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(matches["old1"], Is.EqualTo("new2"));
                Assert.That(matches["old2"], Is.EqualTo("new1"));
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Reordered vehicle ownedOperation" }));
            }
        }

        [Test]
        public void Verify_that_an_operation_that_is_not_overloaded_is_matched_when_a_parameter_type_changes()
        {
            var newModel = Edit("xmi:id=\"vehicle-start\"", "xmi:id=\"start2\"", Edit("""name="key" type="real" """.TrimEnd(), """name="key" type="part" """.TrimEnd()));

            Assert.That(Summarize(Compare(Model, newModel)), Is.EqualTo(new[] { "Changed vehicle-start-key type" }));
        }

        [Test]
        public void Verify_that_a_root_package_that_becomes_a_model_is_one_change()
        {
            var oldModel = Edit("uml:Model", "uml:Package", Edit("xmi:id=\"model\"", "xmi:id=\"package\""));

            var result = Compare(oldModel, Model);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Changed model metaclass" }));
                Assert.That(result.Changes[0].OldValue, Is.EqualTo("Package"));
                Assert.That(result.Changes[0].NewValue, Is.EqualTo("Model"));
            }
        }

        [Test]
        public void Verify_that_the_only_root_package_is_matched_when_it_is_renamed()
        {
            var result = Compare(Model, Edit("xmi:id=\"model\" name=\"Model\"", "xmi:id=\"other\" name=\"Other\""));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Renamed other name" }));
                Assert.That(result.Changes[0].Match.StrategyName, Is.EqualTo("root package"));
            }
        }

        [Test]
        public void Verify_that_a_model_of_several_documents_is_compared_as_a_whole()
        {
            const string Class = """<packagedElement xmi:type="uml:Class" xmi:id="c" name="C"/>""";

            static string Package(string name, string content) => $"""<uml:Package xmi:type="uml:Package" xmi:id="{name}" name="{name}">{content}</uml:Package>""";

            List<IElement> oldPackages = [.. TestModel.Parse(Package("A", Class), "a.xmi"), .. TestModel.Parse(Package("B", string.Empty), "b.xmi")];
            List<IElement> newPackages = [.. TestModel.Parse(Package("B", Class), "b.xmi"), .. TestModel.Parse(Package("A", string.Empty), "a.xmi")];

            using var comparer = UmlComparerBuilder.Create().Build();

            var result = comparer.Compare(oldPackages, newPackages);
            var removedRoot = comparer.Compare(oldPackages, [newPackages[1]]);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Moved c owner" }), "a class that moves to another document has moved");
                Assert.That(Summarize(removedRoot), Is.EqualTo(new[] { "Removed c", "Removed B" }));
            }
        }

        [Test]
        public void Verify_that_an_element_in_several_composite_properties_is_reported_once()
        {
            var newModel = Edit("type=\"vehicle\" association=\"vehicle-wheel\"/>", "type=\"vehicle\" association=\"vehicle-wheel\"/><navigableOwnedEnd xmi:idref=\"vehicle-wheel-vehicle\"/>");

            const string End = """<ownedEnd xmi:type="uml:Property" xmi:id="third" name="third" type="part" association="vehicle-wheel"/>""";

            var addedEnd = Edit("vehicle-wheels vehicle-wheel-vehicle\">", $"vehicle-wheels vehicle-wheel-vehicle third\">{End}");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(Compare(Model, newModel)), Is.EqualTo(new[] { "Changed vehicle-wheel navigableOwnedEnd" }));
                Assert.That(Summarize(Compare(Model, addedEnd)), Is.EqualTo(new[] { "Added third" }), "a member end that the association owns is not reported for memberEnd as well");
            }
        }

        [Test]
        public void Verify_that_an_unresolved_reference_is_not_counted_as_a_change()
        {
            static string Reference(string href) => Edit("name=\"mass\" type=\"real\"/>", $"name=\"mass\"><type href=\"{href}\"/></ownedAttribute>");

            var same = Compare(Reference("missing.xmi#a"), Reference("missing.xmi#a"));
            var different = Compare(Reference("missing.xmi#a"), Reference("absent.xmi#a"));
            var resolved = Compare(Reference("missing.xmi#a"), Model);
            var removed = Compare(Reference("missing.xmi#a"), Edit("name=\"mass\" type=\"real\"", "name=\"mass\""));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(same.HasChanges, Is.False);
                Assert.That(same.UndeterminedReferences, Is.Empty);

                Assert.That(different.HasChanges, Is.False);
                Assert.That(different.UndeterminedReferences, Has.Count.EqualTo(1));
                Assert.That(different.UndeterminedReferences[0].PropertyName, Is.EqualTo("type"));
                Assert.That(different.UndeterminedReferences[0].OldElement.XmiId, Is.EqualTo("vehicle-mass"));
                Assert.That(different.UndeterminedReferences[0].NewElement.XmiId, Is.EqualTo("vehicle-mass"));
                Assert.That(different.UndeterminedReferences[0].OldValue, Is.EqualTo("missing.xmi#a"));
                Assert.That(different.UndeterminedReferences[0].NewValue, Is.EqualTo("absent.xmi#a"));

                Assert.That(resolved.HasChanges, Is.False);
                Assert.That(resolved.UndeterminedReferences, Has.Count.EqualTo(1));

                Assert.That(Summarize(removed), Is.EqualTo(new[] { "Changed vehicle-mass type" }), "a reference in one of the models only is a change");
                Assert.That(removed.UndeterminedReferences, Is.Empty);
            }
        }

        [Test]
        public void Verify_that_relationships_with_an_unresolved_reference_are_not_added_and_removed()
        {
            static string Generalization(string identifier, string href) => Edit("""<generalization xmi:type="uml:Generalization" xmi:id="wheel-part" general="part"/>""",
                $"""<generalization xmi:type="uml:Generalization" xmi:id="{identifier}"><general href="{href}"/></generalization>""");

            var result = Compare(Generalization("g1", "missing.xmi#a"), Generalization("g2", "absent.xmi#a"));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.HasChanges, Is.False, result.Describe());
                Assert.That(result.UndeterminedReferences.Select(x => x.PropertyName), Is.EqualTo(new[] { "general" }));
            }
        }

        [Test]
        public void Verify_that_references_to_another_document_are_compared_on_the_qualified_name()
        {
            static string Reference(string href) => Edit("name=\"mass\" type=\"real\"/>", $"name=\"mass\"><type href=\"{href}\"/></ownedAttribute>");

            var oldModel = TestModel.Parse(Reference("http://www.omg.org/spec/UML/20131001/PrimitiveTypes.xmi#Real"));
            var newModel = TestModel.Parse(Reference("http://www.omg.org/spec/UML/20161101/PrimitiveTypes.xmi#Real"));
            var otherModel = TestModel.Parse(Reference("http://www.omg.org/spec/UML/20161101/PrimitiveTypes.xmi#String"));

            using var comparer = UmlComparerBuilder.Create().Build();

            // the other documents are not part of the comparison
            var result = comparer.Compare(oldModel.OfType<IModel>().Single(), newModel.OfType<IModel>().Single());
            var otherResult = comparer.Compare(oldModel.OfType<IModel>().Single(), otherModel.OfType<IModel>().Single());

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.HasChanges, Is.False, result.Describe());
                Assert.That(Summarize(otherResult), Is.EqualTo(new[] { "Changed vehicle-mass type" }));
            }
        }

        [Test]
        public void Verify_that_likely_matches_are_made_on_request_only()
        {
            var newModel = Edit("xmi:id=\"vehicle-mass\" name=\"mass\"", "xmi:id=\"other\" name=\"weight\"");

            var result = Compare(Model, newModel);
            var likelyResult = Compare(Model, newModel, x => x.MatchOnSimilarity = true);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EquivalentTo(new[] { "Removed vehicle-mass", "Added other" }));
                Assert.That(result.Matches.Any(x => x.IsLikely), Is.False);

                Assert.That(Summarize(likelyResult), Is.EqualTo(new[] { "Renamed other name" }));
                Assert.That(likelyResult.Changes[0].Match.IsLikely, Is.True);
                Assert.That(likelyResult.Changes[0].Match.StrategyName, Is.EqualTo("similarity"));
            }
        }

        [Test]
        public void Verify_that_a_renamed_class_and_an_edited_comment_are_likely_matches()
        {
            var newModel = Edit("xmi:id=\"vehicle\" name=\"Vehicle\"", "xmi:id=\"vehicle\" name=\"Vehicle\" isActive=\"true\"", Model);
            newModel = Edit("xmi:id=\"vehicle-comment\" body=\"A vehicle.\"", "xmi:id=\"other\" body=\"A vehicle with wheels.\"", newModel);

            var result = Compare(Model, newModel, x =>
            {
                x.MatchOnSimilarity = true;
                x.SimilarityThreshold = 0.5;
            });

            Assert.That(Summarize(result), Is.EqualTo(new[] { "Changed vehicle isActive", "Changed other body" }));
        }

        [Test]
        public void Verify_that_an_element_with_another_metaclass_is_removed_and_added()
        {
            var result = Compare(Model, Edit("xmi:type=\"uml:Class\" xmi:id=\"part\"", "xmi:type=\"uml:DataType\" xmi:id=\"part\""));

            Assert.That(Summarize(result), Is.EquivalentTo(new[] { "Removed part", "Added part", "Changed wheel-part general" }), result.Describe());
        }

        [Test]
        public void Verify_that_a_library_that_replaces_another_one_is_not_a_renamed_one()
        {
            static string Library(string name) => $"""<uml:Package xmi:type="uml:Package" xmi:id="{name}" name="{name}"/>""";

            var replaced = Compare(Model + Library("PrimitiveTypes"), Model + Library("Units"));
            var renamed = Compare(Model + Library("PrimitiveTypes"), Edit("xmi:id=\"model\" name=\"Model\"", "xmi:id=\"other\" name=\"Other\"") + Library("PrimitiveTypes"));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(replaced), Is.EquivalentTo(new[] { "Removed PrimitiveTypes", "Added Units" }), replaced.Describe());
                Assert.That(Summarize(renamed), Is.EqualTo(new[] { "Renamed other name" }), renamed.Describe());
            }
        }

        [Test]
        public void Verify_that_an_association_and_its_ends_can_be_root_elements([Values("", "new-")] string prefix)
        {
            static string Roots(string prefix, string name) =>
                $"""
                 <uml:Association xmi:type="uml:Association" xmi:id="{prefix}a" memberEnd="{prefix}x {prefix}y"/>
                 <uml:Property xmi:type="uml:Property" xmi:id="{prefix}x" name="x"/>
                 <uml:Property xmi:type="uml:Property" xmi:id="{prefix}y" name="y" {name}/>
                 """;

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(Compare(Roots(string.Empty, string.Empty), Roots(prefix, string.Empty))), Is.Empty);
                Assert.That(Summarize(Compare(Roots(string.Empty, string.Empty), Roots(prefix, "isStatic=\"true\""))), Is.EqualTo(new[] { $"Changed {prefix}y isStatic" }));
            }
        }

        [Test]
        public void Verify_that_constraints_are_matched_on_the_similarity_of_their_text()
        {
            var oldModel = QueryConstraints("r", "self.mass > 1 and self.length > 2", "owner.name = null");
            var newModel = QueryConstraints("q", "owner.name = empty", "self.mass > 1 and self.length > 3");

            var result = Compare(oldModel, newModel, x => x.MatchOnSimilarity = true);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Matches.Where(x => x.OldElement is IConstraint).Select(x => $"{x.OldElement.XmiId} {x.NewElement.XmiId}"), Is.EquivalentTo(new[] { "r0 q1", "r1 q0" }));
                Assert.That(result.Changes.Select(x => x.PropertyName), Is.EqualTo(new[] { "body", "body" }), result.Describe());
            }
        }

        [TestCase("uml:OpaqueExpression", "body")]
        [TestCase("uml:LiteralString", "value")]
        public void Verify_that_constraints_with_another_text_are_not_likely_matches(string metaclass, string attribute)
        {
            string Query(string prefix, string text) => QueryConstraints(prefix, text).Replace("uml:OpaqueExpression", metaclass).Replace("body=", $"{attribute}=");

            var result = Compare(Query("r", "self.a > 1"), Query("q", "foo bar"), x => x.MatchOnSimilarity = true);

            Assert.That(Summarize(result), Is.EquivalentTo(new[] { "Removed r0", "Added q0" }), result.Describe());
        }

        /// <summary>
        /// Queries a model with a class that has constraints without a name
        /// </summary>
        /// <param name="prefix">The prefix of the identifiers of the constraints</param>
        /// <param name="texts">The text of each constraint</param>
        /// <returns>The model</returns>
        private static string QueryConstraints(string prefix, params string[] texts)
        {
            var constraints = texts.Select((x, index) => $"<ownedRule xmi:type=\"uml:Constraint\" xmi:id=\"{prefix}{index}\"><specification xmi:type=\"uml:OpaqueExpression\" xmi:id=\"{prefix}{index}-text\" body=\"{x.Replace(">", "&gt;")}\"/></ownedRule>");

            return $"<uml:Model xmi:type=\"uml:Model\" xmi:id=\"model\" name=\"Model\"><packagedElement xmi:type=\"uml:Class\" xmi:id=\"c\" name=\"C\">{string.Concat(constraints)}</packagedElement></uml:Model>";
        }

        [Test]
        public void Verify_that_a_root_package_is_not_matched_with_a_root_profile()
        {
            const string Package = """<uml:Package xmi:type="uml:Package" xmi:id="p" name="P"/>""";

            var result = Compare(Package, Edit("uml:Package", "uml:Profile", Package));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EquivalentTo(new[] { "Removed p", "Added p" }), result.Describe());
                Assert.That(result.Matches, Is.Empty);
            }
        }

        [Test]
        public void Verify_that_a_renamed_class_is_matched_on_its_features()
        {
            var newModel = Edit("type=\"vehicle\"", "type=\"car\"", Edit("xmi:id=\"vehicle\" name=\"Vehicle\"", "xmi:id=\"car\" name=\"Car\""));

            var result = Compare(Model, newModel, x => x.MatchOnSimilarity = true);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Renamed car name" }), result.Describe());
                Assert.That(result.Changes[0].Match.IsLikely, Is.True);
            }
        }

        [Test]
        public void Verify_that_elements_that_are_not_similar_are_not_matched()
        {
            var result = Compare(QueryClasses(("old", "abc")), QueryClasses(("new", "xyz")), x => x.MatchOnSimilarity = true);

            Assert.That(Summarize(result), Is.EquivalentTo(new[] { "Removed old", "Added new" }), result.Describe());
        }

        [Test]
        public void Verify_that_similar_elements_are_matched_from_the_threshold()
        {
            var oldModel = QueryClasses(("old", "abcd"));
            var newModel = QueryClasses(("new", "abxy"));

            // two of the four attributes are the same
            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(Compare(oldModel, newModel, x => Configure(x, 0.5))), Is.EquivalentTo(new[] { "Renamed new name", "Removed old-c", "Removed old-d", "Added new-x", "Added new-y" }));
                Assert.That(Summarize(Compare(oldModel, newModel, x => Configure(x, 0.51))), Is.EquivalentTo(new[] { "Removed old", "Added new" }));
            }

            static void Configure(IUmlComparerSettings settings, double similarityThreshold)
            {
                settings.MatchOnSimilarity = true;
                settings.SimilarityThreshold = similarityThreshold;
            }
        }

        [Test]
        public void Verify_that_the_most_similar_element_is_matched()
        {
            var result = Compare(QueryClasses(("a", "pqr")), QueryClasses(("b", "pqx"), ("c", "pqr")), x => x.MatchOnSimilarity = true);

            Assert.That(Summarize(result), Is.EquivalentTo(new[] { "Renamed c name", "Added b" }), result.Describe());
        }

        [TestCase("<a/><b/><c/>", "<n/><a/><b/><c/>", "Renamed Auto", "Added n")]
        [TestCase("<a/><b/><c/>", "<b/><a/><c/>", "Renamed Auto", "Reordered Auto")]
        [TestCase("<a/><b/><c/>", "<a/><c/>", "Renamed Auto", "Removed b")]
        public void Verify_that_the_attributes_of_a_likely_match_are_matched_on_their_name(string oldAttributes, string newAttributes, params string[] expectedChanges)
        {
            static string CreateModel(string prefix, string className, string attributes)
            {
                var ownedAttributes = System.Text.RegularExpressions.Regex.Replace(attributes, "<(.)/>", $"<ownedAttribute xmi:type=\"uml:Property\" xmi:id=\"{prefix}$1\" name=\"$1\" type=\"{prefix}t\"/>");

                return $"<uml:Model xmi:type=\"uml:Model\" xmi:id=\"{prefix}model\" name=\"Model\"><packagedElement xmi:type=\"uml:Class\" xmi:id=\"{prefix}class\" name=\"{className}\">{ownedAttributes}</packagedElement><packagedElement xmi:type=\"uml:PrimitiveType\" xmi:id=\"{prefix}t\" name=\"T\"/></uml:Model>";
            }

            var result = Compare(CreateModel("old-", "Car", oldAttributes), CreateModel("new-", "Auto", newAttributes), x => x.MatchOnSimilarity = true);

            Assert.That(result.Changes.Select(x => $"{x.Kind} {((INamedElement)x.Element).Name}"), Is.EquivalentTo(expectedChanges), result.Describe());
        }

        [Test]
        public void Verify_that_content_of_a_document_that_is_not_found_is_not_added_or_removed([Values] bool isOldMissing, [Values(null, "Class", "Model::Sub")] string restriction)
        {
            const string Main = """<uml:Model xmi:type="uml:Model" xmi:id="model" name="Model"><packagedElement xmi:type="uml:Package" href="sub.xmi#sub"/>{0}</uml:Model>""";
            const string Sub = """<uml:Package xmi:type="uml:Package" xmi:id="sub" name="Sub"><packagedElement xmi:type="uml:Class" xmi:id="a" name="A"/></uml:Package>""";
            const string Extra = """<packagedElement xmi:type="uml:Class" xmi:id="extra" name="Extra"/>""";

            var complete = ReadDocuments(string.Format(Main, Extra), Sub);
            var incomplete = ReadDocuments(string.Format(Main, string.Empty), null);

            using var comparer = UmlComparerBuilder.Create().UsingSettings(x =>
            {
                x.PackageName = restriction == "Model::Sub" ? restriction : null;
                x.Metaclasses = restriction == "Class" ? ["Class"] : [];
            }).Build();

            var result = isOldMissing ? comparer.Compare(incomplete, complete) : comparer.Compare(complete, incomplete);
            var reference = result.UndeterminedReferences.Single();

            using (Assert.EnterMultipleScope())
            {
                // the class that is next to the reference is a change, it can not be in the document that is missing
                var expectedChanges = restriction == "Model::Sub" ? [] : new[] { isOldMissing ? "Added extra" : "Removed extra" };
                Assert.That(Summarize(result), Is.EqualTo(expectedChanges), result.Describe());

                Assert.That(reference.OldElement.XmiId, Is.EqualTo("model"));
                Assert.That(reference.PropertyName, Is.EqualTo("packagedElement"));
                Assert.That(isOldMissing ? reference.OldValue : reference.NewValue, Is.EqualTo(new[] { "sub.xmi#sub" }));
            }
        }

        [Test]
        public void Verify_that_content_that_moved_to_a_document_that_is_not_found_is_not_removed()
        {
            var result = Compare(Model, Edit("""<packagedElement xmi:type="uml:Class" xmi:id="part" name="Part"/>""", """<packagedElement xmi:type="uml:Class" href="missing.xmi#part"/>"""));
            var otherResult = Compare(Model, Edit("""<packagedElement xmi:type="uml:Class" xmi:id="part" name="Part"/>""", """<packagedElement xmi:type="uml:Class" href="missing.xmi#other"/>"""));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Changes.Any(x => x.Kind == ModelChangeKind.Removed), Is.False, result.Describe());
                Assert.That(result.UndeterminedReferences.Select(x => x.PropertyName), Has.Member("packagedElement"));

                Assert.That(Summarize(otherResult), Has.Member("Removed part").And.Member("Changed vehicles packagedElement"));
                Assert.That(otherResult.UndeterminedReferences.Select(x => x.PropertyName), Has.No.Member("packagedElement"));
            }
        }

        /// <summary>
        /// Reads a model that refers to another document
        /// </summary>
        /// <param name="main">The content of the document that is read</param>
        /// <param name="sub">The content of the document <c>sub.xmi</c>, null when it is missing</param>
        /// <returns>The root elements</returns>
        private static List<IElement> ReadDocuments(string main, string sub)
        {
            static string Document(string content) => $"<xmi:XMI xmlns:xmi=\"http://www.omg.org/spec/XMI/20131001\" xmlns:uml=\"http://www.omg.org/spec/UML/20161101\">{content}</xmi:XMI>";

            var directory = Directory.CreateDirectory(Path.Combine(TestContext.CurrentContext.WorkDirectory, $"documents-{Guid.NewGuid():N}"));

            try
            {
                if (sub != null)
                {
                    File.WriteAllText(Path.Combine(directory.FullName, "sub.xmi"), Document(sub));
                }

                using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(Document(main)));

                return TestModel.Read(stream, "model.xmi", directory.FullName);
            }
            finally
            {
                directory.Delete(true);
            }
        }

        /// <summary>
        /// Queries a model with classes
        /// </summary>
        /// <param name="classes">The name of each class, and the names of its attributes, which are one character</param>
        /// <returns>The model</returns>
        private static string QueryClasses(params (string Name, string Attributes)[] classes)
        {
            var packagedElements = classes.Select(x => $"<packagedElement xmi:type=\"uml:Class\" xmi:id=\"{x.Name}\" name=\"{x.Name}\">{string.Concat(x.Attributes.Select(y => $"<ownedAttribute xmi:type=\"uml:Property\" xmi:id=\"{x.Name}-{y}\" name=\"{y}\"/>"))}</packagedElement>");

            return $"<uml:Model xmi:type=\"uml:Model\" xmi:id=\"model\" name=\"Model\">{string.Concat(packagedElements)}</uml:Model>";
        }

        [Test]
        public void Verify_that_the_comparison_can_be_restricted_to_a_package()
        {
            var newModel = Edit("name=\"Real\"", "name=\"Number\"", Edit("name=\"Wheel\"", "name=\"Tyre\""));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(Compare(Model, newModel)), Is.EqualTo(new[] { "Renamed wheel name", "Renamed real name" }));
                Assert.That(Summarize(Compare(Model, newModel, x => x.PackageName = "Model::Types")), Is.EqualTo(new[] { "Renamed real name" }));
                Assert.That(() => Compare(Model, newModel, x => x.PackageName = "Model::Unknown"), Throws.TypeOf<InvalidComparisonSettingsException>().With.Message.Contains("Model::Unknown"));
            }
        }

        [Test]
        public void Verify_that_the_comparison_can_be_restricted_to_metaclasses()
        {
            var newModel = Edit("name=\"Wheel\"", "name=\"Tyre\"", Edit("name=\"mass\"", "name=\"weight\""));
            newModel = Edit("""<packagedElement xmi:type="uml:PrimitiveType" xmi:id="real" name="Real"/>""",
                """<packagedElement xmi:type="uml:PrimitiveType" xmi:id="real" name="Real"/><packagedElement xmi:type="uml:Class" xmi:id="engine" name="Engine"><ownedAttribute xmi:type="uml:Property" xmi:id="power" name="power"/></packagedElement>""", newModel);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(Compare(Model, newModel, x => x.Metaclasses = ["Class"])), Is.EqualTo(new[] { "Renamed wheel name", "Added engine" }));

                Assert.That(Summarize(Compare(Model, newModel, x => x.Metaclasses = ["Property"])), Is.EqualTo(new[] { "Renamed vehicle-mass name", "Added power" }),
                    "a property of an added class is reported when the class itself is not");

                Assert.That(Summarize(Compare(newModel, Model, x => x.Metaclasses = ["Property"])), Is.EqualTo(new[] { "Renamed vehicle-mass name", "Removed power" }));

                Assert.That(() => Compare(Model, newModel, x => x.Metaclasses = ["Klass"]), Throws.TypeOf<InvalidComparisonSettingsException>().With.Message.Contains("Klass"));
            }
        }

        [Test]
        public void Verify_that_derived_properties_are_compared_on_request_only()
        {
            var newModel = Edit("name=\"Types\"", "name=\"DataTypes\"");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(Compare(Model, newModel)), Is.EqualTo(new[] { "Renamed types name" }));

                Assert.That(Summarize(Compare(Model, newModel, x => x.IncludeDerivedProperties = true)),
                    Is.EqualTo(new[] { "Renamed types name", "Changed types qualifiedName", "Changed real qualifiedName" }));
            }
        }

        [Test]
        public void Verify_that_neither_model_is_modified_and_that_the_result_is_deterministic()
        {
            var oldModel = TestModel.Parse(Model);
            var newModel = TestModel.Parse(Edit("name=\"Wheel\"", "name=\"Tyre\"", Edit("value=\"2\"", "value=\"4\"")));

            using var comparer = UmlComparerBuilder.Create().Build();

            var first = comparer.Compare(oldModel, newModel);
            var second = comparer.Compare(oldModel, newModel);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(second.Describe(), Is.EqualTo(first.Describe()));
                Assert.That(comparer.Compare(oldModel, TestModel.Parse(Model)).HasChanges, Is.False);
                Assert.That(comparer.Compare(newModel, TestModel.Parse(Edit("name=\"Wheel\"", "name=\"Tyre\"", Edit("value=\"2\"", "value=\"4\"")))).HasChanges, Is.False);
            }
        }

        [Test]
        public void Verify_that_a_model_that_is_built_in_code_is_equal_to_one_that_is_read()
        {
            var part = new Class { XmiId = "x1", Name = "Part" };
            var wheel = new Class { XmiId = "x2", Name = "Wheel" };
            wheel.Generalization.Add(new Generalization { XmiId = "x3", General = part });
            wheel.OwnedAttribute.Add(new Property { XmiId = "x4", Name = "size", Type = part });

            var package = new Package { XmiId = "x5", Name = "P" };
            package.PackagedElement.Add(wheel);
            package.PackagedElement.Add(part);

            var readPackage = TestModel.Parse("""
                                              <uml:Package xmi:type="uml:Package" xmi:id="p" name="P">
                                                <packagedElement xmi:type="uml:Class" xmi:id="part" name="Part"/>
                                                <packagedElement xmi:type="uml:Class" xmi:id="wheel" name="Wheel">
                                                  <generalization xmi:type="uml:Generalization" xmi:id="g" general="part"/>
                                                  <ownedAttribute xmi:type="uml:Property" xmi:id="size" name="size" type="part">
                                                    <lowerValue xmi:type="uml:LiteralInteger" xmi:id="l" value="1"/>
                                                  </ownedAttribute>
                                                </packagedElement>
                                              </uml:Package>
                                              """);

            using var comparer = UmlComparerBuilder.Create().Build();

            var result = comparer.Compare(package, (IPackage)readPackage.Single());

            Assert.That(result.HasChanges, Is.False, result.Describe());
        }

        [Test]
        public void Verify_that_default_values_are_matched_on_the_property_that_holds_them()
        {
            static string DefaultValue(string value) => Edit("name=\"mass\" type=\"real\"/>", $"name=\"mass\" type=\"real\">{value}</ownedAttribute>");

            var result = Compare(
                DefaultValue("""<defaultValue xmi:type="uml:LiteralString" xmi:id="d1" value="a"/>"""),
                DefaultValue("""<defaultValue xmi:type="uml:LiteralString" xmi:id="d2" value="b"/>"""));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(result), Is.EqualTo(new[] { "Changed d2 value" }));
                Assert.That(result.Matches.Single(x => x.OldElement is ILiteralString).StrategyName, Is.EqualTo("role"));
            }
        }

        [Test]
        public void Verify_that_the_matching_can_be_replaced_or_extended()
        {
            var oldModel = TestModel.Parse(Model);
            var newModel = TestModel.Parse(Edit("xmi:id=\"part\" name=\"Part\"", "xmi:id=\"other\" name=\"Component\"", Edit("general=\"part\"", "general=\"other\"")));

            using var extendedComparer = UmlComparerBuilder.Create().WithMatchingStrategy<PartMatchingStrategy>().Build();
            using var replacedComparer = UmlComparerBuilder.Create().WithElementMatcher<NoElementMatcher>().Build();

            var extendedResult = extendedComparer.Compare(oldModel, newModel);
            var replacedResult = replacedComparer.Compare(oldModel, newModel);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Summarize(extendedResult), Is.EqualTo(new[] { "Renamed other name" }));
                Assert.That(extendedResult.Changes[0].Match.StrategyName, Is.EqualTo("part"));

                Assert.That(Summarize(replacedResult), Is.EqualTo(new[] { "Added model", "Removed model" }));
            }
        }

        [Test]
        public void Verify_that_the_settings_can_be_provided_as_an_instance()
        {
            using var comparer = UmlComparerBuilder.Create().UsingSettings(new DefaultComparerSettings { IncludeDocumentation = false }).Build();

            Assert.That(comparer.Compare(TestModel.Parse(Model), TestModel.Parse(Edit("A vehicle.", "Another."))).HasChanges, Is.False);
        }

        [Test]
        public void Verify_that_the_logger_factory_is_not_disposed_with_the_comparer()
        {
            var loggerFactory = new Mock<ILoggerFactory>();
            loggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(Mock.Of<ILogger>());

            UmlComparerBuilder.Create().WithLogger(loggerFactory.Object).Build().Dispose();

            loggerFactory.Verify(x => x.Dispose(), Times.Never);
        }

        [Test]
        public void Verify_that_root_elements_that_are_not_a_package_are_compared()
        {
            const string OldRoots = """
                                    <uml:Class xmi:type="uml:Class" xmi:id="a" name="A"/>
                                    <uml:Class xmi:type="uml:Class" xmi:id="b" name="B"/>
                                    <uml:Class xmi:type="uml:Class" xmi:id="c" name="C"/>
                                    <uml:Comment xmi:type="uml:Comment" xmi:id="d" body="Text"/>
                                    """;

            var newRoots = Edit("xmi:id=\"a\" name=\"A\"", "xmi:id=\"a\" name=\"Z\"", OldRoots);
            newRoots = Edit("xmi:id=\"b\"", "xmi:id=\"other\"", newRoots);
            newRoots = Edit("xmi:id=\"c\" name=\"C\"", "xmi:id=\"new\" name=\"New\"", newRoots);
            newRoots = Edit("xmi:id=\"d\"", "xmi:id=\"other-comment\"", newRoots);

            var result = Compare(OldRoots, newRoots);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Changes.Select(x => $"{x.Kind} {x.Element.XmiId}"), Is.EquivalentTo(new[] { "Renamed a", "Added new", "Removed c" }), result.Describe());
                Assert.That(Compare(OldRoots, OldRoots).HasChanges, Is.False);
                Assert.That(Compare(Model, Model + OldRoots).Changes.Select(x => x.Kind), Is.EqualTo(Enumerable.Repeat(ModelChangeKind.Added, 4)));
            }
        }

        [TestCase("name=\"Vehicles\"", "name=\"Cars\"", "Model::Vehicles")]
        [TestCase("name=\"Vehicles\"", "name=\"Cars\"", "Model::Cars")]
        [TestCase("name=\"Model\"", "name=\"Other\"", "Model::Vehicles")]
        [TestCase("name=\"Model\"", "name=\"Other\"", "Other::Vehicles")]
        public void Verify_that_a_renamed_package_is_compared_when_the_comparison_is_restricted_to_it(string oldName, string newName, string packageName)
        {
            var newModel = Edit(oldName, newName, Edit("""<packagedElement xmi:type="uml:Class" xmi:id="part" name="Part"/>""", """<packagedElement xmi:type="uml:Class" xmi:id="part" name="Part"/><packagedElement xmi:type="uml:Class" xmi:id="extra" name="Extra"/>"""));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Compare(Model, newModel, x => x.PackageName = packageName).Changes.Select(x => x.Element.XmiId), Has.Member("extra"));

                // the models are exchanged, so that the names are as well
                var removed = Compare(newModel, Model, x => x.PackageName = packageName).Changes;
                Assert.That(removed.Where(x => x.Kind == ModelChangeKind.Removed).Select(x => x.Element.XmiId), Is.EqualTo(new[] { "extra" }));
            }
        }

        [Test]
        public void Verify_that_a_reference_is_compared_when_its_opposite_is_not_part_of_the_model()
        {
            const string Operation = """<ownedOperation xmi:type="uml:Operation" xmi:id="vehicle-start" name="start">""";

            string WithMethod(string href) => Edit(Operation, $"""{Operation}<method xmi:type="uml:Activity" href="{href}"/>""");

            var added = Compare(Model, WithMethod("missing.xmi#a"));
            var changed = Compare(WithMethod("missing.xmi#a"), WithMethod("missing.xmi#b"));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(added.Changes.Select(x => $"{x.Kind} {x.Element.XmiId} {x.PropertyName}"), Is.EqualTo(new[] { "Changed vehicle-start method" }), added.Describe());
                Assert.That(changed.Changes, Is.Empty);
                Assert.That(changed.UndeterminedReferences.Select(x => x.PropertyName), Is.EqualTo(new[] { "method" }));
                Assert.That(Compare(WithMethod("missing.xmi#a"), WithMethod("missing.xmi#a")).UndeterminedReferences, Is.Empty);
            }
        }

        [Test]
        public void Verify_that_a_reference_to_an_element_of_a_package_that_is_not_provided_is_compared()
        {
            const string Behaviors = """
                                     <uml:Package xmi:type="uml:Package" xmi:id="behaviors" name="Behaviors">
                                       <packagedElement xmi:type="uml:Activity" xmi:id="activity" name="Activity"/>
                                     </uml:Package>
                                     """;

            const string Operation = "xmi:id=\"vehicle-start\" name=\"start\"";

            var oldModel = Model + Behaviors;
            var newModel = Edit(Operation, $"{Operation} method=\"activity\"") + Edit("xmi:id=\"activity\"", "xmi:id=\"activity\" specification=\"vehicle-start\"", Behaviors);

            using var comparer = UmlComparerBuilder.Create().Build();

            var part = comparer.Compare((IPackage)TestModel.Parse(oldModel)[0], (IPackage)TestModel.Parse(newModel)[0]);
            var whole = comparer.Compare(TestModel.Parse(oldModel), TestModel.Parse(newModel));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(part.Changes.Select(x => $"{x.Element.XmiId} {x.PropertyName}"), Is.EqualTo(new[] { "vehicle-start method" }), part.Describe());
                Assert.That(whole.Changes.Select(x => $"{x.Element.XmiId} {x.PropertyName}"), Is.EqualTo(new[] { "activity specification" }), whole.Describe());
            }
        }

        [TestCase("Dependency", "client=\"part\" supplier=\"c{0}\"")]
        [TestCase("Comment", "body=\"Comment {0}\"")]
        public void Verify_that_many_elements_with_a_position_based_identifier_are_matched_in_reasonable_time(string metaclass, string attributes)
        {
            const int Count = 3000;

            string CreateModel(int first)
            {
                var classes = string.Concat(Enumerable.Range(0, Count + 1).Select(x => $"<packagedElement xmi:type=\"uml:Class\" xmi:id=\"c{x}\" name=\"C{x}\"/>"));
                var property = metaclass == "Comment" ? "ownedComment" : "packagedElement";
                var elements = string.Concat(Enumerable.Range(first, Count + 1 - first).Select(x => $"<{property} xmi:type=\"uml:{metaclass}\" xmi:id=\"position-{x - first}\" {string.Format(attributes, x)}/>"));

                return $"<uml:Package xmi:type=\"uml:Package\" xmi:id=\"many\" name=\"Many\"><packagedElement xmi:type=\"uml:Class\" xmi:id=\"part\" name=\"Part\"/>{classes}{elements}</uml:Package>";
            }

            var oldModel = TestModel.Parse(CreateModel(1));
            var newModel = TestModel.Parse(CreateModel(0));

            using var comparer = UmlComparerBuilder.Create().Build();

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var result = comparer.Compare(oldModel, newModel);
            TestContext.Out.WriteLine($"{metaclass}: {stopwatch.ElapsedMilliseconds} [ms]");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Changes.Select(x => x.Kind), Is.EqualTo(new[] { ModelChangeKind.Added }), result.Describe());
                Assert.That(stopwatch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(10)));
            }
        }

        [Test]
        public void Verify_that_models_with_a_cyclic_generalization_are_compared()
        {
            var cyclicModel = Edit("""<packagedElement xmi:type="uml:Class" xmi:id="part" name="Part"/>""", """<packagedElement xmi:type="uml:Class" xmi:id="part" name="Part"><generalization xmi:type="uml:Generalization" xmi:id="part-wheel" general="wheel"/></packagedElement>""");

            Assert.That(Compare(cyclicModel, cyclicModel, x => x.IncludeDerivedProperties = true).Changes, Is.Empty);
        }

        [Test]
        public void Verify_that_arguments_are_checked()
        {
            var matcher = Mock.Of<IElementMatcher>();
            var facade = new ElementComparerFacade();
            var stereoTypeApplicationComparer = new StereoTypeApplicationComparer();
            var settings = new DefaultComparerSettings();

            using var comparer = new UmlComparer(matcher, facade, stereoTypeApplicationComparer, settings);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(() => new UmlComparer(null, facade, stereoTypeApplicationComparer, settings), Throws.ArgumentNullException);
                Assert.That(() => new UmlComparer(matcher, null, stereoTypeApplicationComparer, settings), Throws.ArgumentNullException);
                Assert.That(() => new UmlComparer(matcher, facade, null, settings), Throws.ArgumentNullException);
                Assert.That(() => new UmlComparer(matcher, facade, stereoTypeApplicationComparer, null), Throws.ArgumentNullException);
                Assert.That(() => comparer.Compare((IPackage)null, new Package()), Throws.ArgumentNullException);
                Assert.That(() => comparer.Compare(new Package(), null), Throws.ArgumentNullException);
                Assert.That(() => comparer.Compare((IEnumerable<IPackage>)null, []), Throws.ArgumentNullException);
                Assert.That(() => comparer.Compare([], null), Throws.ArgumentNullException);
            }
        }

        [Test]
        public void Verify_that_a_result_can_be_based_on_a_hash()
        {
            var result = ComparisonResult.CreateForIdenticalFiles("ABC");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.IsBasedOnHash, Is.True);
                Assert.That(result.IdenticalFilesHash, Is.EqualTo("ABC"));
                Assert.That(result.HasChanges, Is.False);
                Assert.That(new ComparisonResult().IsBasedOnHash, Is.False);
                Assert.That(() => ComparisonResult.CreateForIdenticalFiles(""), Throws.ArgumentException);
            }
        }

        /// <summary>
        /// An <see cref="IMatchingStrategy"/> that matches the class Part with the class Component
        /// </summary>
        private sealed class PartMatchingStrategy : IMatchingStrategy
        {
            public string Name => "part";

            public bool IsLikely => false;

            public void Match(IMatchingContext matchingContext)
            {
                var oldNode = matchingContext.OldModel.Nodes.Single(x => x.Name == "Part");
                var newNode = matchingContext.NewModel.Nodes.Single(x => x.Name == "Component");

                matchingContext.TryMatch(oldNode, newNode, this);
            }
        }

        /// <summary>
        /// An <see cref="IElementMatcher"/> that does not match any element
        /// </summary>
        private sealed class NoElementMatcher : IElementMatcher
        {
            public IMatchingContext Match(IModelIndex oldModel, IModelIndex newModel)
            {
                return new MatchingContext(oldModel, newModel);
            }
        }
    }
}
