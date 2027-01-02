// -------------------------------------------------------------------------------------------------
// <copyright file="RealModelComparisonTestFixture.cs" company="Starion Group S.A.">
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
    using System.Diagnostics;
    using System.IO;
    using System.Linq;

    using Microsoft.Extensions.Logging.Abstractions;

    using NUnit.Framework;

    using uml4net.CommonStructure;
    using uml4net.Extensions.Comparison;
    using uml4net.Packages;
    using uml4net.StructuredClassifiers;
    using uml4net.xmi;

    /// <summary>
    /// Compares models that are published by OMG or exported by a tool
    /// </summary>
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    public class RealModelComparisonTestFixture
    {
        private static readonly string[][] ModelPaths =
        [
            ["UML.xmi"],
            ["StandardProfile.xmi"],
            ["BallotDefinition UML Model.xml"],
            ["EAExport.xmi"],
            ["eclipse", "UML_Standard_Profile.Validation_Profile.profile.uml"],
            ["eclipse", "UML_Standard_Profile.MagicDraw_Profile.DSL_Customization.profile.uml"],
            ["SySML1.7", "QUDV.xmi"],
            ["SySML2", "ad-23-02-11.xmi"],
            ["SySML2", "ptc-24-02-19.xmi"],
            ["SySML2", "SysML_only_xmi.uml"]
        ];

        [TestCaseSource(nameof(ModelPaths))]
        public void Verify_that_a_model_that_is_read_twice_has_no_changes(string[] path)
        {
            using var comparer = UmlComparerBuilder.Create().Build();

            var result = comparer.Compare(TestModel.Read(path), TestModel.Read(path));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Changes, Is.Empty, result.Describe());
                Assert.That(result.UndeterminedReferences, Is.Empty);
                Assert.That(result.Matches, Is.Not.Empty);
            }
        }

        [TestCaseSource(nameof(ModelPaths))]
        public void Verify_that_a_model_with_other_identifiers_has_no_changes(string[] path)
        {
            using var comparer = UmlComparerBuilder.Create().Build();

            var result = comparer.Compare(TestModel.Read(path), TestModel.ReadWithOtherIdentifiers(path));

            Assert.That(result.Changes, Is.Empty, result.Describe());
        }

        [Test]
        public void Verify_that_a_model_that_is_written_and_read_back_has_no_changes([Values] bool useCanonicalXmi, [ValueSource(nameof(ModelPaths))] string[] path)
        {
            var filePath = Path.Combine([TestModel.RootPath, .. path]);
            var rootPath = Path.GetDirectoryName(filePath);

            using var fileStream = File.OpenRead(filePath);
            var xmiReaderResult = TestModel.ReadDocument(fileStream, path[^1], rootPath);

            using var stream = new MemoryStream();

            using (var writer = XmiWriterBuilder.Create().UsingSettings(x => x.UseCanonicalXmi = useCanonicalXmi).WithLogger(NullLoggerFactory.Instance).Build())
            {
                writer.Write(xmiReaderResult.DocumentRootElements, stream, path[^1], xmiReaderResult.XmiRoot);
            }

            stream.Position = 0;

            var writtenPackages = TestModel.Read(stream, path[^1], rootPath);

            using var comparer = UmlComparerBuilder.Create().Build();

            var result = comparer.Compare(xmiReaderResult.RootElements.OfType<IPackage>(), writtenPackages);

            var duplicateIdentifiers = result.Matches.GroupBy(x => (x.OldElement.DocumentName, x.OldElement.XmiId)).Where(x => x.Count() > 1).Select(x => x.Key).ToHashSet();

            bool HasDuplicateIdentifier(IXmiElement element)
            {
                return element != null && (duplicateIdentifiers.Contains((element.DocumentName, element.XmiId)) || HasDuplicateIdentifier((element as IElement)?.Possessor));
            }

            // two effects of reading and writing are real differences: UML.xmi uses the same xmi:id for two operations, and the
            // references of one of both are not resolved and not written; Canonical XMI has other identifiers, and those in the
            // tagged values that are not typed are not recognized and keep their old value, which then refers to nothing
            static bool HasText(object value)
            {
                return value is string || (value is IEnumerable<object> values && values.Any(x => x is string));
            }

            var unexpectedChanges = result.Changes
                .Where(x => !HasDuplicateIdentifier(x.OldElement))
                .Where(x => !useCanonicalXmi || x.StereotypeName == null || !(result.StereotypesComparedAsText.Contains(x.StereotypeName) || (HasText(x.NewValue) && !HasText(x.OldValue))))
                .ToList();

            Assert.That(unexpectedChanges, Is.Empty, result.Describe());
        }

        [Test]
        public void Verify_that_two_releases_of_the_SysML2_metamodel_can_be_compared()
        {
            var oldPackages = TestModel.Read("SySML2", "ad-23-02-11.xmi");
            var newPackages = TestModel.Read("SySML2", "SysML_only_xmi.uml");

            using var comparer = UmlComparerBuilder.Create().Build();

            var stopwatch = Stopwatch.StartNew();

            var result = comparer.Compare(oldPackages, newPackages);

            stopwatch.Stop();

            TestContext.Out.WriteLine($"{result.Matches.Count} matches, {result.Changes.Count} changes and {result.UndeterminedReferences.Count} references that could not be compared in {stopwatch.ElapsedMilliseconds} [ms]");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(stopwatch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(60)));

                // the releases have no xmi:id in common, the elements are matched on their content
                Assert.That(result.Matches.Count(x => x.OldNode.Metaclass == "Class"), Is.GreaterThan(80));
                Assert.That(result.Matches.Where(x => x.OldElement.DocumentName == "ad-23-02-11.xmi").Select(x => x.StrategyName).Distinct(), Is.SubsetOf(new[] { "root package", "qualified name", "role" }));

                // the associations had no name in the old release
                Assert.That(result.Changes.Count(x => x.Kind == ModelChangeKind.Renamed && x.Element is IAssociation), Is.GreaterThan(100));

                // the KerML metamodel that the old release refers to is not available
                Assert.That(result.UndeterminedReferences, Is.Not.Empty);

                Assert.That(result.Changes.Single(x => x.PropertyName == "metaclass").NewValue, Is.EqualTo("Model"));
            }
        }
    }
}
