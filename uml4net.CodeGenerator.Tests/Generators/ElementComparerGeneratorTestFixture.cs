// -------------------------------------------------------------------------------------------------
// <copyright file="ElementComparerGeneratorTestFixture.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.CodeGenerator.Tests.Generators
{
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using Microsoft.Extensions.Logging;

    using NUnit.Framework;

    using Serilog;

    using uml4net.CodeGenerator.Generators;
    using uml4net.CodeGenerator.Transformers;
    using uml4net.Extensions;
    using uml4net.StructuredClassifiers;
    using uml4net.xmi;
    using uml4net.xmi.Readers;

    [TestFixture]
    public class ElementComparerGeneratorTestFixture
    {
        private DirectoryInfo elementComparerDirectoryInfo;

        private ElementComparerGenerator elementComparerGenerator;

        private XmiReaderResult xmiReaderResult;

        private ILoggerFactory loggerFactory;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .CreateLogger();

            this.loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.AddSerilog();
            });
        }

        [SetUp]
        public void SetUp()
        {
            var rootPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData");

            var reader = XmiReaderBuilder.Create()
                .UsingSettings(x => x.LocalReferenceBasePath = rootPath)
                .WithLogger(this.loggerFactory)
                .Build();

            this.xmiReaderResult = reader.Read(Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "UML.xmi"));

            var modelTransformer = new ModelTransformer(loggerFactory);
            modelTransformer.TryTransform(this.xmiReaderResult, "_0", "UML", out var updatedElements);

            var directoryInfo = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);

            this.elementComparerDirectoryInfo = directoryInfo.CreateSubdirectory("_uml4net.Extensions.Comparison.AutoGenComparers");

            this.elementComparerGenerator = new ElementComparerGenerator();
        }

        [Test]
        public async Task Verify_that_concrete_classes_are_generated([Values(
            "Activity","Association",
            "Class", "Connector",
            "DurationConstraint", "DurationObservation",
            "ExceptionHandler", "Expression",
            "Generalization",
            "LiteralInteger","LiteralReal","LiteralUnlimitedNatural",
            "OpaqueExpression",
            "Property",
            "StateMachine",
            "TimeConstraint")] string className)
        {
            var root = this.xmiReaderResult.QueryRoot(xmiId:"_0", name: "UML");

            var classes = root.QueryPackages()
                .SelectMany(x => x.PackagedElement.OfType<IClass>())
                .Where(x => !x.IsAbstract)
                .ToList();

            var @class = classes.Single(x => x.Name == className);

            var generatedCode = await this.elementComparerGenerator.GenerateElementComparerAsync(this.elementComparerDirectoryInfo, @class);

            var expected = await File.ReadAllTextAsync(Path.Combine(TestContext.CurrentContext.TestDirectory, $"Expected/AutoGenComparers/{className}Comparer.cs"));

            Assert.That(generatedCode, Is.EqualTo(expected));
        }

        [Test]
        public void Verify_that_concrete_element_comparer_classes_are_generated()
        {
            Assert.That(async () => await this.elementComparerGenerator.GenerateAsync(xmiReaderResult, "_0", "UML", this.elementComparerDirectoryInfo),
                Throws.Nothing);
        }

        [Test]
        public void Verify_that_GenerateElementComparerFacade_is_generated()
        {
            Assert.That(async () => await this.elementComparerGenerator.GenerateElementComparerFacadeAsync(xmiReaderResult, "_0", "UML", this.elementComparerDirectoryInfo),
                Throws.Nothing);
        }

        [Test]
        public async Task Verify_that_the_comparers_of_uml4net_Extensions_are_up_to_date()
        {
            var solutionDirectory = new DirectoryInfo(TestContext.CurrentContext.TestDirectory)
                .Parent.Parent.Parent.Parent;

            var autoGenComparersPath = Path.Combine(solutionDirectory.FullName, "uml4net.Extensions", "Comparison", "AutoGenComparers");
            var generatedDirectoryInfo = new DirectoryInfo(TestContext.CurrentContext.TestDirectory).CreateSubdirectory("_uml4net.Extensions.Comparison.AutoGenComparers.UpToDate");

            await this.elementComparerGenerator.GenerateAsync(this.xmiReaderResult, "_0", "UML", generatedDirectoryInfo);
            await this.elementComparerGenerator.GenerateElementComparerFacadeAsync(this.xmiReaderResult, "_0", "UML", generatedDirectoryInfo);

            var generatedFiles = generatedDirectoryInfo.GetFiles("*.cs");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Directory.GetFiles(autoGenComparersPath, "*.cs").Select(Path.GetFileName), Is.EquivalentTo(generatedFiles.Select(x => x.Name)));

                foreach (var generatedFile in generatedFiles)
                {
                    // the line endings of the committed files depend on the platform
                    var generatedCode = await File.ReadAllTextAsync(generatedFile.FullName);
                    var committedCode = await File.ReadAllTextAsync(Path.Combine(autoGenComparersPath, generatedFile.Name));

                    Assert.That(committedCode.ReplaceLineEndings(), Is.EqualTo(generatedCode.ReplaceLineEndings()), generatedFile.Name);
                }
            }
        }

        [Test]
        [Explicit("Regenerates the AutoGenComparers of the uml4net.Extensions project - the production code")]
        public async Task Regenerate_AutoGenComparers_of_uml4net_Extensions()
        {
            var solutionDirectory = new DirectoryInfo(TestContext.CurrentContext.TestDirectory)
                .Parent.Parent.Parent.Parent;

            var autoGenComparersDirectory = new DirectoryInfo(Path.Combine(solutionDirectory.FullName, "uml4net.Extensions", "Comparison", "AutoGenComparers"));

            Assert.That(autoGenComparersDirectory.Exists, Is.True, $"the {autoGenComparersDirectory.FullName} directory does not exist");

            await this.elementComparerGenerator.GenerateAsync(this.xmiReaderResult, "_0", "UML", autoGenComparersDirectory);

            await this.elementComparerGenerator.GenerateElementComparerFacadeAsync(this.xmiReaderResult, "_0", "UML", autoGenComparersDirectory);
        }
    }
}
