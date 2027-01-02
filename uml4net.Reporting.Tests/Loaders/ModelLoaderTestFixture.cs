// -------------------------------------------------------------------------------------------------
// <copyright file="ModelLoaderTestFixture.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Reporting.Tests.Loaders
{
    using System.Collections.Generic;
    using System.IO;

    using NUnit.Framework;

    using uml4net.Reporting.Loaders;

    /// <summary>
    /// Suite of tests for the <see cref="ModelLoader"/> class
    /// </summary>
    [TestFixture]
    public class ModelLoaderTestFixture
    {
        private ModelLoader modelLoader;

        private FileInfo modelPath;

        [SetUp]
        public void SetUp()
        {
            this.modelLoader = new ModelLoader();
            this.modelPath = new FileInfo(Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "PrimitiveTypes.xmi"));
        }

        [Test]
        public void Verify_that_a_model_is_loaded()
        {
            var result = this.modelLoader.Load(this.modelPath, this.modelPath.Directory, true, []);

            Assert.That(result.Packages, Is.Not.Empty);
        }

        [Test]
        public void Verify_that_arguments_are_checked()
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(() => this.modelLoader.Load(null, this.modelPath.Directory, true, new Dictionary<string, string>()), Throws.ArgumentNullException);
                Assert.That(() => this.modelLoader.Load(this.modelPath, null, true, new Dictionary<string, string>()), Throws.ArgumentNullException);
            }
        }
    }
}
