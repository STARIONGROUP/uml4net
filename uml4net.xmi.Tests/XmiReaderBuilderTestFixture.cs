// -------------------------------------------------------------------------------------------------
// <copyright file="XmiReaderBuilderTestFixture.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.xmi.Tests
{
    using Microsoft.Extensions.Logging;

    using Moq;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the <see cref="XmiReaderBuilder"/> class
    /// </summary>
    [TestFixture]
    public class XmiReaderBuilderTestFixture
    {
        [Test]
        public void Verify_that_the_logger_factory_is_not_disposed_with_the_reader()
        {
            var loggerFactory = new Mock<ILoggerFactory>();
            loggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(Mock.Of<ILogger>());

            XmiReaderBuilder.Create().WithLogger(loggerFactory.Object).Build().Dispose();

            using (Assert.EnterMultipleScope())
            {
                loggerFactory.Verify(x => x.Dispose(), Times.Never);
                Assert.That(() => XmiReaderBuilder.Create().WithLogger(loggerFactory.Object).Build().Dispose(), Throws.Nothing);
            }
        }
    }
}
