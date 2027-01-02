// -------------------------------------------------------------------------------------------------
// <copyright file="CompareCommandTestFixture.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Tools.Tests.Commands
{
    using System;
    using System.Collections.Generic;
    using System.CommandLine;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    using Moq;

    using NUnit.Framework;

    using Spectre.Console;

    using uml4net.Extensions.Comparison;
    using uml4net.Extensions.Comparison.Comparers;
    using uml4net.Extensions.Comparison.Settings;
    using uml4net.Reporting.Generators;
    using uml4net.Reporting.Loaders;
    using uml4net.Tools.Commands;
    using uml4net.Tools.Services;

    /// <summary>
    /// Suite of tests for the <see cref="CompareCommand"/> class.
    /// </summary>
    [TestFixture]
    public class CompareCommandTestFixture
    {
        private const string Model =
            """
            <xmi:XMI xmlns:xmi="http://www.omg.org/spec/XMI/20131001" xmlns:uml="http://www.omg.org/spec/UML/20161101">
              <uml:Package xmi:type="uml:Package" xmi:id="model" name="Model">
                <packagedElement xmi:type="uml:Class" xmi:id="vehicle" name="Vehicle">
                  <generalization xmi:type="uml:Generalization" xmi:id="vehicle-thing">
                    <general xmi:type="uml:Class" href="library.xmi#thing"/>
                  </generalization>
                </packagedElement>
              </uml:Package>
            </xmi:XMI>
            """;

        private const string Library =
            """
            <xmi:XMI xmlns:xmi="http://www.omg.org/spec/XMI/20131001" xmlns:uml="http://www.omg.org/spec/UML/20161101">
              <uml:Package xmi:type="uml:Package" xmi:id="library" name="Library">
                <packagedElement xmi:type="uml:Class" xmi:id="thing" name="Thing"/>
              </uml:Package>
            </xmi:XMI>
            """;

        private RootCommand rootCommand;

        private Mock<IModelLoader> modelLoader;

        private Mock<IVersionChecker> versionChecker;

        private ILoggerFactory loggerFactory;

        private CancellationTokenSource cts;

        private CompareCommand.Handler handler;

        private string directory;

        [SetUp]
        public void SetUp()
        {
            this.cts = new CancellationTokenSource();
            this.rootCommand = [new CompareCommand()];
            this.versionChecker = new Mock<IVersionChecker>();

            // a real one, since it has to survive that the first of both models is read
            this.loggerFactory = LoggerFactory.Create(_ => { });

            var loader = new ModelLoader(this.loggerFactory);
            this.modelLoader = new Mock<IModelLoader>();
            this.modelLoader.Setup(x => x.Load(It.IsAny<FileInfo>(), It.IsAny<DirectoryInfo>(), It.IsAny<bool>(), It.IsAny<Dictionary<string, string>>()))
                .Returns((FileInfo model, DirectoryInfo root, bool strict, Dictionary<string, string> pathMap) => loader.Load(model, root, strict, pathMap));

            this.handler = new CompareCommand.Handler(new MarkdownComparisonReportGenerator(), new HtmlComparisonReportGenerator(), this.modelLoader.Object,
                new IdenticalFilesChecker(NullLoggerFactory.Instance), new ElementComparerFacade(), this.versionChecker.Object, this.loggerFactory);

            this.directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"compare-{Guid.NewGuid():N}");
        }

        [TearDown]
        public void TearDown()
        {
            this.cts.Dispose();
            this.loggerFactory.Dispose();

            if (Directory.Exists(this.directory))
            {
                Directory.Delete(this.directory, true);
            }
        }

        /// <summary>
        /// Writes a file
        /// </summary>
        /// <param name="path">The path in the directory of the test</param>
        /// <param name="content">The content</param>
        /// <returns>The path of the file</returns>
        private string Write(string path, string content)
        {
            var fullPath = Path.Combine(this.directory, path);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            File.WriteAllText(fullPath, content);

            return fullPath;
        }

        /// <summary>
        /// Invokes the command
        /// </summary>
        /// <param name="oldModel">The path of the old model</param>
        /// <param name="newModel">The path of the new model</param>
        /// <param name="report">The name of the report</param>
        /// <param name="options">The other options</param>
        /// <returns>The exit code, and the content of the report when it was written</returns>
        private async Task<(int ExitCode, string Report)> Invoke(string oldModel, string newModel, string report = "report.md", params string[] options)
        {
            var reportPath = Path.Combine(this.directory, report);

            var parseResult = this.rootCommand.Parse(["compare", "--no-logo", "--old-model", oldModel, "--new-model", newModel, "--output-report", reportPath, .. options]);
            Assert.That(parseResult.Errors, Is.Empty);

            var exitCode = await this.handler.InvokeAsync(parseResult, this.cts.Token);

            return (exitCode, File.Exists(reportPath) ? await File.ReadAllTextAsync(reportPath) : null);
        }

        [TestCase("report.md", "# Comparison of two UML models")]
        [TestCase("report.html", "<h1>Comparison of two UML models</h1>")]
        public async Task Verify_that_the_report_is_written(string report, string expectedTitle)
        {
            this.Write("library.xmi", Library);
            var oldModel = this.Write("old.xmi", Model);
            var newModel = this.Write("new.xmi", Model.Replace("name=\"Vehicle\"", "name=\"Car\""));

            var result = await this.Invoke(oldModel, newModel, report);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.ExitCode, Is.Zero);
                Assert.That(result.Report, Does.Contain(expectedTitle).And.Contain("Renamed").And.Contain("Car"));
                this.versionChecker.Verify(x => x.ExecuteAsync(It.IsAny<CancellationToken>()), Times.Once);
            }
        }

        [Test]
        public async Task Verify_that_identical_files_are_not_read()
        {
            this.Write("library.xmi", Library);

            var result = await this.Invoke(this.Write("old.xmi", Model), this.Write("new.xmi", Model));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.ExitCode, Is.Zero);
                Assert.That(result.Report, Does.Contain("Nothing changed.").And.Contain("SHA-256"));
                this.modelLoader.VerifyNoOtherCalls();
            }
        }

        [Test]
        public async Task Verify_that_identical_files_that_refer_to_different_documents_are_compared_on_their_content()
        {
            this.Write("old/library.xmi", Library);
            this.Write("new/library.xmi", Library.Replace("name=\"Thing\"", "name=\"Thing\" isAbstract=\"true\""));

            var result = await this.Invoke(this.Write("old/model.xmi", Model), this.Write("new/model.xmi", Model));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.ExitCode, Is.Zero);
                Assert.That(result.Report, Does.Contain("isAbstract").And.Contain("| **Total** | **1** | **0** |"));
            }
        }

        [Test]
        public async Task Verify_that_different_files_with_the_same_content_have_no_changes()
        {
            this.Write("library.xmi", Library);

            var result = await this.Invoke(this.Write("old.xmi", Model), this.Write("new.xmi", Model.Replace("  ", "\t")));

            Assert.That(result.Report, Does.Contain("Nothing changed.").And.Contain("compared on their content").And.Not.Contain("SHA-256"));
        }

        [Test]
        public async Task Verify_that_a_root_element_that_is_not_a_package_is_compared()
        {
            const string Root = "<xmi:XMI xmlns:xmi=\"http://www.omg.org/spec/XMI/20131001\" xmlns:uml=\"http://www.omg.org/spec/UML/20161101\"><uml:Class xmi:type=\"uml:Class\" xmi:id=\"a\" name=\"A\"/></xmi:XMI>";

            var result = await this.Invoke(this.Write("old.xmi", Root), this.Write("new.xmi", Root.Replace("name=\"A\"", "name=\"B\"")));

            Assert.That(result.Report, Does.Contain("| Renamed | name | A | B |"));
        }

        [Test]
        public async Task Verify_that_a_file_without_elements_is_reported()
        {
            const string Empty = "<xmi:XMI xmlns:xmi=\"http://www.omg.org/spec/XMI/20131001\"/>";

            var result = await this.Invoke(this.Write("old.xmi", Empty), this.Write("new.xmi", Empty + " "));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.ExitCode, Is.EqualTo(-1));
                Assert.That(result.Report, Is.Null);
            }
        }

        [Test]
        public async Task Verify_that_the_options_are_used()
        {
            var markdownReportGenerator = new Mock<IMarkdownComparisonReportGenerator>();
            markdownReportGenerator.Setup(x => x.IsValidReportExtension(It.IsAny<FileInfo>())).Returns(new Tuple<bool, string>(true, "valid extension"));

            IUmlComparerSettings settings = null;
            markdownReportGenerator.Setup(x => x.GenerateReport(It.IsAny<ComparisonResult>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IUmlComparerSettings>(), It.IsAny<FileInfo>()))
                .Callback((ComparisonResult _, string _, string _, IUmlComparerSettings value, FileInfo _) => settings = value);

            this.handler = new CompareCommand.Handler(markdownReportGenerator.Object, Mock.Of<IHtmlComparisonReportGenerator>(), this.modelLoader.Object,
                new IdenticalFilesChecker(NullLoggerFactory.Instance), new ElementComparerFacade(), this.versionChecker.Object, this.loggerFactory);

            this.Write("library.xmi", Library);
            var oldModel = this.Write("old.xmi", Model);
            var newModel = this.Write("new.xmi", Model.Replace("Vehicle", "Car"));

            await this.Invoke(oldModel, newModel);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(settings.IncludeDerivedProperties, Is.False);
                Assert.That(settings.IncludeDocumentation, Is.True);
                Assert.That(settings.IncludeStereotypes, Is.True);
                Assert.That(settings.MatchOnSimilarity, Is.False);
                Assert.That(settings.PackageName, Is.Empty);
                Assert.That(settings.Metaclasses, Is.Empty);
            }

            await this.Invoke(oldModel, newModel, "report.md", "--use-strict-reading", "false", "--pathmaps", $"pathmap://A={oldModel}", "--include-derived-properties", "--exclude-documentation", "--exclude-stereotypes",
                "--match-on-similarity", "--package", "Model", "--metaclasses", "Class", "Property");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(settings.IncludeDerivedProperties, Is.True);
                Assert.That(settings.IncludeDocumentation, Is.False);
                Assert.That(settings.IncludeStereotypes, Is.False);
                Assert.That(settings.MatchOnSimilarity, Is.True);
                Assert.That(settings.PackageName, Is.EqualTo("Model"));
                Assert.That(settings.Metaclasses, Is.EquivalentTo(new[] { "Class", "Property" }));

                this.modelLoader.Verify(x => x.Load(It.IsAny<FileInfo>(), It.Is<DirectoryInfo>(d => d.FullName == this.directory), false, It.Is<Dictionary<string, string>>(m => m["pathmap://A"] == oldModel)), Times.Exactly(2));
            }
        }

        [Test]
        public async Task Verify_that_invalid_input_is_reported()
        {
            this.Write("library.xmi", Library);
            var oldModel = this.Write("old.xmi", Model);
            var newModel = this.Write("new.xmi", Model.Replace("Vehicle", "Car"));
            var missingModel = Path.Combine(this.directory, "missing.xmi");

            using (Assert.EnterMultipleScope())
            {
                Assert.That((await this.Invoke(missingModel, newModel)).ExitCode, Is.EqualTo(-1), "the old model does not exist");
                Assert.That((await this.Invoke(oldModel, missingModel)).ExitCode, Is.EqualTo(-1), "the new model does not exist");
                Assert.That((await this.Invoke(oldModel, newModel, "report.txt")).ExitCode, Is.EqualTo(-1), "the extension is not supported");
                Assert.That((await this.Invoke(oldModel, newModel, "report.md", "--pathmaps", $"pathmap://A={missingModel}")).ExitCode, Is.EqualTo(-1), "the path map does not exist");
                Assert.That((await this.Invoke(oldModel, newModel, "report.md", "--package", "Nope")).ExitCode, Is.EqualTo(-1), "the package does not exist");
                Assert.That(Directory.GetFiles(this.directory, "report.*"), Is.Empty);
            }
        }

        [TestCase("--package", "Nope[1]", true)]
        [TestCase("--package", "Nope[1]", false)]
        [TestCase("--metaclasses", "Clas[1]", true)]
        [TestCase("--metaclasses", "Clas[1]", false)]
        public async Task Verify_that_a_wrong_value_of_an_option_is_not_presented_as_an_issue(string option, string value, bool isChanged)
        {
            this.Write("library.xmi", Library);
            var oldModel = this.Write("old.xmi", Model);
            var newModel = this.Write("new.xmi", isChanged ? Model.Replace("Vehicle", "Car") : Model);

            await this.VerifyThatInputIsRefused(oldModel, newModel, "report.md", value, option, value);
        }

        [Test]
        public async Task Verify_that_a_file_without_elements_is_not_presented_as_an_issue()
        {
            const string Empty = "<xmi:XMI xmlns:xmi=\"http://www.omg.org/spec/XMI/20131001\"/>";

            this.Write("library.xmi", Library);

            await this.VerifyThatInputIsRefused(this.Write("old.xmi", Model), this.Write("new.xmi", Empty), "report.md", "does not contain UML elements");
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task Verify_that_a_file_that_is_not_XML_is_not_presented_as_an_issue(bool isIdentical)
        {
            this.Write("library.xmi", Library);
            var invalidModel = this.Write("invalid.xmi", "not xml");

            await this.VerifyThatInputIsRefused(isIdentical ? invalidModel : this.Write("old.xmi", Model), invalidModel, "report.md", "invalid.xmi can not be read, it is not valid XML");
        }

        [Test]
        public async Task Verify_that_a_report_that_can_not_be_written_is_not_presented_as_an_issue()
        {
            this.Write("library.xmi", Library);
            // a directory can not be overwritten on any operating system, a read-only file can be on Linux
            Directory.CreateDirectory(Path.Combine(this.directory, "report.md"));

            await this.VerifyThatInputIsRefused(this.Write("old.xmi", Model), this.Write("new.xmi", Model.Replace("Vehicle", "Car")), "report.md", "The report file could not be generated");
        }

        [Test]
        public async Task Verify_that_an_unsupported_extension_with_markup_is_reported()
        {
            this.Write("library.xmi", Library);

            await this.VerifyThatInputIsRefused(this.Write("old.xmi", Model), this.Write("new.xmi", Model), "report.[x]", "'.[x]' is not supported");
        }

        [Test]
        public async Task Verify_that_identical_files_are_compared_when_a_package_is_given()
        {
            this.Write("library.xmi", Library);

            var result = await this.Invoke(this.Write("old.xmi", Model), this.Write("new.xmi", Model), "report.md", "--package", "Model");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.ExitCode, Is.Zero);
                Assert.That(result.Report, Does.Contain("Nothing changed.").And.Contain("compared on their content").And.Not.Contain("SHA-256"));
            }
        }

        /// <summary>
        /// Invokes the command and verifies that it explains what is wrong with the input, without asking to report an issue
        /// </summary>
        /// <param name="oldModel">The path of the old model</param>
        /// <param name="newModel">The path of the new model</param>
        /// <param name="report">The name of the report</param>
        /// <param name="expectedText">The text that is expected on the console</param>
        /// <param name="options">The other options</param>
        /// <returns>An awaitable <see cref="Task"/></returns>
        private async Task VerifyThatInputIsRefused(string oldModel, string newModel, string report, string expectedText, params string[] options)
        {
            var console = AnsiConsole.Console;
            using var output = new StringWriter();

            try
            {
                AnsiConsole.Console = AnsiConsole.Create(new AnsiConsoleSettings { Ansi = AnsiSupport.No, Out = new AnsiConsoleOutput(output) });

                // the lines are not wrapped, whatever the length of the paths
                AnsiConsole.Console.Profile.Width = 1000;

                var result = await this.Invoke(oldModel, newModel, report, options);

                using (Assert.EnterMultipleScope())
                {
                    Assert.That(result.ExitCode, Is.EqualTo(-1));
                    Assert.That(result.Report, Is.Null);
                    Assert.That(output.ToString(), Does.Contain(expectedText).And.Not.Contain("please report an issue").And.Not.Contain("Exception"));
                }
            }
            finally
            {
                AnsiConsole.Console = console;
            }
        }

        [Test]
        public async Task Verify_that_a_report_that_can_not_be_written_is_reported()
        {
            this.Write("library.xmi", Library);

            var result = await this.Invoke(this.Write("old.xmi", Model), this.Write("new.xmi", Model.Replace("Vehicle", "Car")), Path.Combine("missing-directory", "report.md"));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.ExitCode, Is.EqualTo(-1));
                Assert.That(result.Report, Is.Null);
            }
        }

        [Test]
        public async Task Verify_that_when_operation_cancelled_OperationCanceledException_is_thrown()
        {
            await this.cts.CancelAsync();

            await Assert.ThatAsync(() => this.Invoke("old.xmi", "new.xmi"), Throws.TypeOf<OperationCanceledException>());
        }

        [Test]
        public void Verify_that_both_models_are_required()
        {
            Assert.That(this.rootCommand.Parse(["compare"]).Errors.Select(x => x.Message), Has.Some.Contains("--old-model").And.Some.Contains("--new-model"));
        }
    }
}
