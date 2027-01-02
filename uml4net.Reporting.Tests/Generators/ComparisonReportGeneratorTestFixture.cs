// -------------------------------------------------------------------------------------------------
// <copyright file="ComparisonReportGeneratorTestFixture.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Reporting.Tests.Generators
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml.Linq;

    using Microsoft.Extensions.Logging.Abstractions;

    using NUnit.Framework;

    using uml4net.Extensions.Comparison;
    using uml4net.Extensions.Comparison.Settings;
    using uml4net.Packages;
    using uml4net.Profiling;
    using uml4net.Reporting.Generators;
    using uml4net.StructuredClassifiers;
    using uml4net.xmi;

    /// <summary>
    /// Suite of tests for the <see cref="HtmlComparisonReportGenerator"/> and <see cref="MarkdownComparisonReportGenerator"/>
    /// classes
    /// </summary>
    [TestFixture]
    public class ComparisonReportGeneratorTestFixture
    {
        private const string OldModel =
            """
            <uml:Model xmi:type="uml:Model" xmi:id="model" name="Model">
              <packagedElement xmi:type="uml:Package" xmi:id="vehicles" name="Vehicles">
                <packagedElement xmi:type="uml:Class" xmi:id="vehicle" name="Vehicle">
                  <ownedComment xmi:type="uml:Comment" xmi:id="vehicle-comment" body="A vehicle."/>
                  <ownedAttribute xmi:type="uml:Property" xmi:id="vehicle-mass" name="mass" type="real"/>
                  <ownedAttribute xmi:type="uml:Property" xmi:id="vehicle-length" name="length" type="real"/>
                  <ownedAttribute xmi:type="uml:Property" xmi:id="vehicle-owner" name="owner" type="real"/>
                  <ownedAttribute xmi:type="uml:Property" xmi:id="vehicle-other" name="other">
                    <type xmi:type="uml:Class" href="missing.xmi#a"/>
                  </ownedAttribute>
                </packagedElement>
                <packagedElement xmi:type="uml:Class" xmi:id="wheel" name="Wheel" isAbstract="true"/>
                <packagedElement xmi:type="uml:Class" xmi:id="gone" name="Gone"/>
                <packagedElement xmi:type="uml:Class" xmi:id="migrant" name="Migrant"/>
              </packagedElement>
              <packagedElement xmi:type="uml:Package" xmi:id="types" name="Types">
                <packagedElement xmi:type="uml:PrimitiveType" xmi:id="real" name="Real"/>
              </packagedElement>
            </uml:Model>
            <custom:Tracked xmi:id="tracked" base_Class="wheel" ticket="A|1"/>
            """;

        private const string NewModel =
            """
            <uml:Model xmi:type="uml:Model" xmi:id="model" name="Model">
              <packagedElement xmi:type="uml:Package" xmi:id="vehicles" name="Vehicles">
                <packagedElement xmi:type="uml:Class" xmi:id="vehicle" name="Vehicle">
                  <ownedComment xmi:type="uml:Comment" xmi:id="vehicle-comment" body="A &lt;b>vehicle&lt;/b>.&#10;It *moves*."/>
                  <ownedAttribute xmi:type="uml:Property" xmi:id="vehicle-length" name="length" type="real"/>
                  <ownedAttribute xmi:type="uml:Property" xmi:id="vehicle-mass" name="mass" type="real"/>
                  <ownedAttribute xmi:type="uml:Property" xmi:id="vehicle-owner" name="keeper" type="real"/>
                  <ownedAttribute xmi:type="uml:Property" xmi:id="vehicle-other" name="other">
                    <type xmi:type="uml:Class" href="absent.xmi#a"/>
                  </ownedAttribute>
                </packagedElement>
                <packagedElement xmi:type="uml:Class" xmi:id="wheel" name="Wheel" visibility="private"/>
                <packagedElement xmi:type="uml:Class" xmi:id="fresh" name="Fresh"/>
              </packagedElement>
              <packagedElement xmi:type="uml:Package" xmi:id="types" name="Types">
                <packagedElement xmi:type="uml:PrimitiveType" xmi:id="real" name="Real"/>
                <packagedElement xmi:type="uml:Class" xmi:id="migrant" name="Migrant"/>
              </packagedElement>
            </uml:Model>
            <custom:Tracked xmi:id="tracked" base_Class="wheel" ticket="B-2"/>
            """;

        private HtmlComparisonReportGenerator htmlReportGenerator;

        private MarkdownComparisonReportGenerator markdownReportGenerator;

        [SetUp]
        public void SetUp()
        {
            this.htmlReportGenerator = new HtmlComparisonReportGenerator(NullLoggerFactory.Instance);
            this.markdownReportGenerator = new MarkdownComparisonReportGenerator(NullLoggerFactory.Instance);
        }

        /// <summary>
        /// Reads a model from text
        /// </summary>
        /// <param name="content">The content of the <c>xmi:XMI</c> element</param>
        /// <returns>The root packages</returns>
        private static List<IPackage> Parse(string content)
        {
            var text = $"""<xmi:XMI xmlns:xmi="http://www.omg.org/spec/XMI/20131001" xmlns:uml="http://www.omg.org/spec/UML/20161101" xmlns:custom="http://www.example.org/custom">{content}</xmi:XMI>""";

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(text));
            using var reader = XmiReaderBuilder.Create()
                .UsingSettings(x => x.UseStrictReading = false)
                .WithLogger(NullLoggerFactory.Instance)
                .Build();

            return reader.Read(stream, "model.xmi").RootElements.OfType<IPackage>().ToList();
        }

        /// <summary>
        /// Compares two models
        /// </summary>
        /// <param name="oldModel">The old model</param>
        /// <param name="newModel">The new model</param>
        /// <param name="settings">The <see cref="IUmlComparerSettings"/></param>
        /// <returns>The <see cref="ComparisonResult"/></returns>
        private static ComparisonResult Compare(string oldModel, string newModel, IUmlComparerSettings settings)
        {
            using var comparer = UmlComparerBuilder.Create().UsingSettings(settings).Build();

            return comparer.Compare(Parse(oldModel), Parse(newModel));
        }

        [Test]
        public void Verify_that_the_Markdown_report_contains_every_change()
        {
            var settings = new DefaultComparerSettings();
            var result = Compare(OldModel, NewModel, settings);

            var report = this.markdownReportGenerator.GenerateReport(result, "old_model.xmi", "new.xmi", settings).Replace("\r\n", "\n");

            TestContext.Out.WriteLine(report);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Changes, Has.Count.EqualTo(9));

                Assert.That(report, Does.Contain("| Old | old\\_model.xmi |\n| New | new.xmi |\n"));
                Assert.That(report, Does.Contain("| Derived properties | no |\n| Documentation | yes |\n| Stereotypes | yes |\n| Match on similarity | no |\n| Package | all |\n| Metaclasses | all |\n"));
                Assert.That(report, Does.Contain("| Added | 1 | 0 |\n| Removed | 1 | 0 |\n| Renamed | 1 | 0 |\n| Moved | 1 | 0 |\n| Changed | 3 | 1 |\n| Reordered | 1 | 0 |\n| **Total** | **8** | **1** |\n"));

                Assert.That(report, Does.Contain("### Model::Vehicles\n"));
                Assert.That(report, Does.Contain("#### Class Vehicle\n\n| Change | Property | Old | New |\n| --- | --- | --- | --- |\n| Reordered | ownedAttribute |"));
                Assert.That(report, Does.Contain("#### Property Vehicle::keeper\n\n| Change | Property | Old | New |\n| --- | --- | --- | --- |\n| Renamed | name | owner | keeper |\n"));
                Assert.That(report, Does.Contain("| Changed | isAbstract | true | false |\n"));
                Assert.That(report, Does.Contain("| Changed | «custom::Tracked» ticket | A\\|1 | B-2 |\n"));
                Assert.That(report, Does.Contain("#### Class Fresh\n").And.Contain("#### Class Gone\n").And.Contain("#### Class Migrant\n"));
                Assert.That(report, Does.Contain("private |\n"));

                Assert.That(report, Does.Contain("## Changes in documentation\n"));
                Assert.That(report, Does.Contain("| Changed | body | A vehicle. | A &lt;b&gt;vehicle&lt;/b&gt;.<br>It \\*moves\\*. |\n"));

                Assert.That(report, Does.Contain("| Model::Vehicles::Vehicle::other | type | missing.xmi\\#a | absent.xmi\\#a |\n"));
                Assert.That(report, Does.Contain("- custom::Tracked\n"));
                Assert.That(report, Does.Not.Contain("likely match").And.Not.Contain("Nothing changed"));
            }
        }

        [Test]
        public void Verify_that_the_HTML_report_contains_every_change()
        {
            var settings = new DefaultComparerSettings();
            var result = Compare(OldModel, NewModel, settings);

            var report = this.htmlReportGenerator.GenerateReport(result, "old_model.xmi", "new.xmi", settings);

            TestContext.Out.WriteLine(report);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(report.Split("<span class=\"change ").Length - 1, Is.EqualTo(result.Changes.Count));

                foreach (var kind in Enum.GetNames<ModelChangeKind>())
                {
                    Assert.That(report, Does.Contain($"<span class=\"change {kind}\">{kind}</span>"));
                }

                Assert.That(report, Does.Contain("<td>old_model.xmi</td>").And.Contain("<td>new.xmi</td>"));
                Assert.That(report, Does.Contain("<h3>Model::Vehicles</h3>"));
                Assert.That(report, Does.Contain("<td class=\"value\">owner</td><td class=\"value\">keeper</td>"));
                Assert.That(report, Does.Contain("A &lt;b&gt;vehicle&lt;/b&gt;."));
                Assert.That(report, Does.Contain("<section id=\"documentation\">").And.Contain("<section id=\"undetermined\">").And.Contain("<section id=\"stereotypes\">"));
                Assert.That(report, Does.Not.Contain("Nothing changed"));

                // the report is well-formed, whatever text the models contain
                Assert.That(() => XDocument.Parse(report), Throws.Nothing);
            }
        }

        [Test]
        public void Verify_that_the_report_of_equal_models_says_that_nothing_changed([Values] bool html)
        {
            var settings = new DefaultComparerSettings { PackageName = "Model::Vehicles", Metaclasses = ["Property", "Class"], MatchOnSimilarity = true };

            var report = this.QueryGenerator(html).GenerateReport(Compare(OldModel, OldModel, settings), "old.xmi", "new.xmi", settings);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(report, Does.Contain("Nothing changed.").And.Contain("compared on their content"));
                Assert.That(report, Does.Contain("Model::Vehicles").And.Contain("Class, Property").And.Contain("yes, from 0.6"));
                Assert.That(report, Does.Not.Contain("SHA-256"));
            }
        }

        [Test]
        public void Verify_that_the_report_says_that_references_could_not_be_compared_when_no_changes_were_found([Values] bool html)
        {
            var settings = new DefaultComparerSettings();

            var report = this.QueryGenerator(html).GenerateReport(Compare(OldModel, OldModel.Replace("missing.xmi#a", "absent.xmi#a"), settings), "old.xmi", "new.xmi", settings);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(report, Does.Contain("No changes were found, but some references could not be compared.").And.Contain("compared on their content"));
                Assert.That(report, Does.Contain("References that could not be compared").And.Contain("absent.xmi"));
                Assert.That(report, Does.Not.Contain("Nothing changed"));
            }
        }

        [Test]
        public void Verify_that_a_stereotype_application_is_shown_with_the_element_that_it_extends([Values] bool html)
        {
            var result = new ComparisonResult
            {
                Changes =
                [
                    new ModelChange
                    {
                        Kind = ModelChangeKind.Changed,
                        OldElement = new Class { Name = "Vehicle" },
                        NewElement = new Class { Name = "Vehicle" },
                        StereotypeName = "custom::Rule",
                        PropertyName = "parent",
                        OldValue = new StereoTypeApplication { StereoTypeName = "Rule", ExtendedElement = new Class { Name = "First" } },
                        NewValue = new StereoTypeApplication { StereoTypeName = "Rule", Stereotype = new Stereotype { Name = "Typed Rule" }, ExtendedElement = new Class { Name = "Second" } }
                    }
                ]
            };

            var report = this.QueryGenerator(html).GenerateReport(result, "old.xmi", "new.xmi", new DefaultComparerSettings());

            Assert.That(report, Does.Contain("Rule of First").And.Contain("Typed Rule of Second"));
        }

        [Test]
        public void Verify_that_the_report_of_identical_files_gives_the_hash([Values] bool html)
        {
            var report = this.QueryGenerator(html).GenerateReport(ComparisonResult.CreateForIdenticalFiles("ABC123"), "old.xmi", "new.xmi", new DefaultComparerSettings());

            Assert.That(report, Does.Contain("Nothing changed.").And.Contain("SHA-256").And.Contain("ABC123").And.Not.Contain("compared on their content"));
        }

        [Test]
        public void Verify_that_a_likely_match_is_marked([Values] bool html)
        {
            var settings = new DefaultComparerSettings { MatchOnSimilarity = true };
            var newModel = OldModel.Replace("xmi:id=\"vehicle-mass\" name=\"mass\"", "xmi:id=\"other-id\" name=\"masses\"");

            var result = Compare(OldModel, newModel, settings);
            var report = this.QueryGenerator(html).GenerateReport(result, "old.xmi", "new.xmi", settings);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Changes.Select(x => x.Kind), Is.EqualTo(new[] { ModelChangeKind.Renamed }));
                Assert.That(report.Split("likely match").Length - 1, Is.EqualTo(2), "the explanation and the element");
            }
        }

        [Test]
        public void Verify_that_an_added_comment_is_shown_with_its_text([Values] bool html)
        {
            var settings = new DefaultComparerSettings();
            var newModel = OldModel.Replace("<packagedElement xmi:type=\"uml:Class\" xmi:id=\"gone\" name=\"Gone\"/>", "<packagedElement xmi:type=\"uml:Class\" xmi:id=\"gone\" name=\"Gone\"><ownedComment xmi:type=\"uml:Comment\" xmi:id=\"c\" body=\"Will go\"/></packagedElement>");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(this.QueryGenerator(html).GenerateReport(Compare(OldModel, newModel, settings), "old.xmi", "new.xmi", settings), Does.Contain("Will go").And.Contain("Added"));
                Assert.That(this.QueryGenerator(html).GenerateReport(Compare(newModel, OldModel, settings), "old.xmi", "new.xmi", settings), Does.Contain("Will go").And.Contain("Removed"));
            }
        }

        [Test]
        public void Verify_that_the_report_is_written_to_a_file([Values] bool html)
        {
            var settings = new DefaultComparerSettings();
            var result = Compare(OldModel, NewModel, settings);
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, html ? "comparison-report.html" : "comparison-report.md");

            File.WriteAllText(path, "previous report");

            this.QueryGenerator(html).GenerateReport(result, "old.xmi", "new.xmi", settings, new FileInfo(path));

            Assert.That(File.ReadAllText(path), Is.EqualTo(this.QueryGenerator(html).GenerateReport(result, "old.xmi", "new.xmi", settings)));
        }

        [Test]
        public void Verify_that_the_report_type_and_extension_are_as_expected()
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(this.htmlReportGenerator.QueryReportType(), Is.EqualTo("html comparison"));
                Assert.That(this.markdownReportGenerator.QueryReportType(), Is.EqualTo("markdown comparison"));

                Assert.That(this.htmlReportGenerator.IsValidReportExtension(new FileInfo("report.html")).Item1, Is.True);
                Assert.That(this.htmlReportGenerator.IsValidReportExtension(new FileInfo("report.md")).Item1, Is.False);
                Assert.That(this.markdownReportGenerator.IsValidReportExtension(new FileInfo("report.md")).Item1, Is.True);
                Assert.That(this.markdownReportGenerator.IsValidReportExtension(new FileInfo("report.html")).Item1, Is.False);
            }
        }

        [Test]
        public void Verify_that_arguments_are_checked([Values] bool html)
        {
            var generator = this.QueryGenerator(html);
            var result = ComparisonResult.CreateForIdenticalFiles("ABC123");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(() => generator.GenerateReport(null, "old.xmi", "new.xmi", new DefaultComparerSettings()), Throws.ArgumentNullException);
                Assert.That(() => generator.GenerateReport(result, "old.xmi", "new.xmi", null), Throws.ArgumentNullException);
                Assert.That(() => generator.GenerateReport(result, "old.xmi", "new.xmi", new DefaultComparerSettings(), null), Throws.ArgumentNullException);
                Assert.That(() => generator.IsValidReportExtension(null), Throws.ArgumentNullException);
            }
        }

        /// <summary>
        /// Queries the report generator that is tested
        /// </summary>
        /// <param name="html">A value indicating whether the HTML report is tested, or the Markdown one</param>
        /// <returns>The <see cref="IComparisonReportGenerator"/></returns>
        private IComparisonReportGenerator QueryGenerator(bool html)
        {
            return html ? this.htmlReportGenerator : this.markdownReportGenerator;
        }
    }
}
