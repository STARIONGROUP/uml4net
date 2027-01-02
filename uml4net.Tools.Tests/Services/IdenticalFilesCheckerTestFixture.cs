// -------------------------------------------------------------------------------------------------
// <copyright file="IdenticalFilesCheckerTestFixture.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Tools.Tests.Services
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Security.Cryptography;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    using Moq;

    using NUnit.Framework;

    using uml4net.Tools.Services;

    /// <summary>
    /// Suite of tests for the <see cref="IdenticalFilesChecker"/> class
    /// </summary>
    [TestFixture]
    public class IdenticalFilesCheckerTestFixture
    {
        private IdenticalFilesChecker identicalFilesChecker;

        private string directory;

        [SetUp]
        public void SetUp()
        {
            this.identicalFilesChecker = new IdenticalFilesChecker(NullLoggerFactory.Instance);
            this.directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"identical-files-{Guid.NewGuid():N}");
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(this.directory))
            {
                Directory.Delete(this.directory, true);
            }
        }

        /// <summary>
        /// Writes a document with a reference for each href
        /// </summary>
        /// <param name="path">The path in the directory of the test</param>
        /// <param name="hrefs">The references</param>
        /// <returns>The <see cref="FileInfo"/></returns>
        private FileInfo Write(string path, params string[] hrefs)
        {
            var file = new FileInfo(Path.Combine(this.directory, path));
            file.Directory!.Create();

            File.WriteAllText(file.FullName, $"<model>{string.Concat(Array.ConvertAll(hrefs, x => $"<type href=\"{x}\"/>"))}</model>");

            return file;
        }

        [TestCase("other.xmi#id", "have different hashes", true)]
        [TestCase("other.xmi#id", "have different hashes", false)]
        [TestCase("missing.xmi#id", "it can not be established", true)]
        [TestCase("missing.xmi#id", "it can not be established", false)]
        public void Verify_that_the_reason_to_compare_the_models_is_logged(string newReference, string expectedText, bool isEnabled)
        {
            var logger = new Mock<ILogger>();
            logger.Setup(x => x.IsEnabled(LogLevel.Information)).Returns(isEnabled);

            var loggerFactory = new Mock<ILoggerFactory>();
            loggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(logger.Object);

            var oldModel = this.Write("old/model.xmi", "missing.xmi#id");
            var newModel = this.Write("new/model.xmi", newReference);

            Assert.That(new IdenticalFilesChecker(loggerFactory.Object).QueryHash(oldModel, newModel, []), Is.Null);

            logger.Verify(x => x.Log(LogLevel.Information, It.IsAny<EventId>(), It.Is<It.IsAnyType>((state, _) => state.ToString().Contains(expectedText)), null, It.IsAny<Func<It.IsAnyType, Exception, string>>()), isEnabled ? Times.Once : Times.Never);
        }

        [Test]
        public void Verify_that_the_hash_of_identical_files_is_returned()
        {
            var oldModel = this.Write("old/model.xmi", "#local", "no-fragment.xmi");
            var newModel = this.Write("new/renamed.xmi", "#local", "no-fragment.xmi");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(this.identicalFilesChecker.QueryHash(oldModel, newModel, []), Is.EqualTo(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(oldModel.FullName)))));
                Assert.That(this.identicalFilesChecker.QueryHash(oldModel, oldModel, []), Is.Not.Null);
            }
        }

        [Test]
        public void Verify_that_different_files_have_no_hash()
        {
            Assert.That(this.identicalFilesChecker.QueryHash(this.Write("old.xmi", "#a"), this.Write("new.xmi", "#b"), []), Is.Null);
        }

        [Test]
        public void Verify_that_the_documents_that_are_referred_to_have_to_be_identical()
        {
            var oldModel = this.Write("old/model.xmi", "types.xmi#a");
            var newModel = this.Write("new/model.xmi", "types.xmi#a");

            this.Write("old/types.xmi", "base/base.xmi#a", "model.xmi#a");
            this.Write("old/base/base.xmi", "../types.xmi#a");

            Assert.That(this.identicalFilesChecker.QueryHash(oldModel, newModel, []), Is.Null, "the document exists for the old model only");

            this.Write("new/types.xmi", "base/base.xmi#a", "model.xmi#a");

            Assert.That(this.identicalFilesChecker.QueryHash(oldModel, newModel, []), Is.Null, "an indirectly referenced document is missing");

            this.Write("new/base/base.xmi", "../types.xmi#b");

            Assert.That(this.identicalFilesChecker.QueryHash(oldModel, newModel, []), Is.Null, "an indirectly referenced document differs");

            File.Copy(Path.Combine(this.directory, "old/base/base.xmi"), Path.Combine(this.directory, "new/base/base.xmi"), true);
            File.Copy(Path.Combine(this.directory, "old/types.xmi"), Path.Combine(this.directory, "new/types.xmi"), true);

            Assert.That(this.identicalFilesChecker.QueryHash(oldModel, newModel, []), Is.Not.Null, "all documents are identical");
        }

        [Test]
        public void Verify_that_a_reference_that_can_not_be_resolved_leads_to_a_comparison()
        {
            var oldModel = this.Write("old/model.xmi", "missing.xmi#a");
            var newModel = this.Write("new/model.xmi", "missing.xmi#a");

            Assert.That(this.identicalFilesChecker.QueryHash(oldModel, newModel, []), Is.Null);
        }

        [Test]
        public void Verify_that_a_reference_that_is_written_as_an_attribute_is_checked()
        {
            const string Content = "<model xmlns:x=\"http://example.org/a#b\" type=\"other.xmi#a types.xmi#a\"/>";

            var oldModel = this.Write("old/model.xmi");
            var newModel = this.Write("new/model.xmi");
            File.WriteAllText(oldModel.FullName, Content);
            File.WriteAllText(newModel.FullName, Content);

            this.Write("old/other.xmi");
            this.Write("new/other.xmi");
            this.Write("old/types.xmi", "#a");
            this.Write("new/types.xmi", "#b");

            Assert.That(this.identicalFilesChecker.QueryHash(oldModel, newModel, []), Is.Null);

            this.Write("new/types.xmi", "#a");

            Assert.That(this.identicalFilesChecker.QueryHash(oldModel, newModel, []), Is.Not.Null);
        }

        [TestCase("<ownedComment body=\"See http://example.org/page#anchor\"/>", true)]
        [TestCase("<Tag value=\"http://example.org/schema#string\"/>", true)]
        [TestCase("<qualifier value=\"missing.xmi#pin\"/>", false)]
        [TestCase("<clause body=\"missing.xmi#node\"/>", false)]
        public void Verify_that_text_is_not_taken_for_a_reference(string content, bool isIdentical)
        {
            var oldModel = this.Write("old.xmi");
            var newModel = this.Write("new.xmi");
            File.WriteAllText(oldModel.FullName, content);
            File.WriteAllText(newModel.FullName, content);

            Assert.That(this.identicalFilesChecker.QueryHash(oldModel, newModel, []) != null, Is.EqualTo(isIdentical));
        }

        [Test]
        public void Verify_that_known_documents_and_path_maps_are_resolved()
        {
            var types = this.Write("types.xmi");
            var oldModel = this.Write("old/model.xmi", "http://www.omg.org/spec/UML/20161101/PrimitiveTypes.xmi#String", "pathmap://TYPES/types.xmi#a");
            var newModel = this.Write("new/model.xmi", "http://www.omg.org/spec/UML/20161101/PrimitiveTypes.xmi#String", "pathmap://TYPES/types.xmi#a");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(this.identicalFilesChecker.QueryHash(oldModel, newModel, []), Is.Null);
                Assert.That(this.identicalFilesChecker.QueryHash(oldModel, newModel, new Dictionary<string, string> { ["pathmap://TYPES/types.xmi"] = types.FullName }), Is.Not.Null);
            }
        }

        [Test]
        public void Verify_that_files_that_are_not_XML_lead_to_a_comparison()
        {
            var oldModel = this.Write("old.xmi");
            var newModel = this.Write("new.xmi");

            File.WriteAllText(oldModel.FullName, "not xml");
            File.WriteAllText(newModel.FullName, "not xml");

            Assert.That(this.identicalFilesChecker.QueryHash(oldModel, newModel, []), Is.Null);
        }

        [Test]
        public void Verify_that_arguments_are_checked()
        {
            var file = new FileInfo("model.xmi");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(() => this.identicalFilesChecker.QueryHash(null, file, []), Throws.ArgumentNullException);
                Assert.That(() => this.identicalFilesChecker.QueryHash(file, null, []), Throws.ArgumentNullException);
                Assert.That(() => this.identicalFilesChecker.QueryHash(file, file, null), Throws.ArgumentNullException);
            }
        }
    }
}
