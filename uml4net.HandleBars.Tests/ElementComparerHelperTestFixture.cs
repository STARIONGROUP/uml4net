// -------------------------------------------------------------------------------------------------
// <copyright file="ElementComparerHelperTestFixture.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.HandleBars.Tests
{
    using System.IO;
    using System.Linq;

    using HandlebarsDotNet;
    using HandlebarsDotNet.Helpers;

    using Microsoft.Extensions.Logging.Abstractions;

    using NUnit.Framework;

    using uml4net.StructuredClassifiers;
    using uml4net.xmi;

    /// <summary>
    /// Suite of tests for the <see cref="ElementComparerHelper"/> class
    /// </summary>
    [TestFixture]
    public class ElementComparerHelperTestFixture
    {
        private IHandlebars handlebarsContext;

        private IClass[] classes;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var rootPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData");

            using var reader = XmiReaderBuilder.Create()
                .UsingSettings(x => x.LocalReferenceBasePath = rootPath)
                .WithLogger(NullLoggerFactory.Instance)
                .Build();

            var root = reader.Read(Path.Combine(rootPath, "UML.xmi")).QueryRoot(xmiId: "_0", name: "UML");

            this.classes = root.NestedPackage.SelectMany(x => x.PackagedElement.OfType<IClass>()).ToArray();

            this.handlebarsContext = Handlebars.Create();

            HandlebarsHelpers.Register(this.handlebarsContext);
            this.handlebarsContext.RegisterElementComparerHelper();
        }

        /// <summary>
        /// Renders a template with a metaclass as context
        /// </summary>
        /// <param name="template">The template</param>
        /// <param name="className">The name of the metaclass</param>
        /// <returns>The result</returns>
        private string Render(string template, string className)
        {
            return this.handlebarsContext.Compile(template)(this.classes.Single(x => x.Name == className));
        }

        [Test]
        public void Verify_that_QueryComparedProperties_returns_the_content()
        {
            var result = this.Render("{{#each (Class.QueryComparedProperties this) as | property |}}{{ property.Name }};{{/each}}", "Generalization");

            Assert.That(result, Is.EqualTo("general;generalizationSet;isSubstitutable;"), "without the owner end specific and the derived unions");
        }

        [Test]
        public void Verify_that_QueryComparedCompositeProperties_leaves_out_the_multiplicity()
        {
            var result = this.Render("{{#each (Class.QueryComparedCompositeProperties this) as | property |}}{{ property.Name }};{{/each}}", "Property");

            Assert.That(result, Is.EqualTo("defaultValue;deployment;nameExpression;ownedComment;qualifier;templateParameter;").Or.EqualTo("defaultValue;deployment;nameExpression;ownedComment;qualifier;"));
        }

        [Test]
        public void Verify_that_QueryComparedDerivedProperties_leaves_out_what_is_compared_already()
        {
            var result = this.Render("{{#each (Class.QueryComparedDerivedProperties this) as | property |}}{{ property.Name }};{{/each}}", "Class");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(result, Does.Contain("qualifiedName;").And.Contain("superClass;"));
                Assert.That(result, Does.Not.Contain("importedMember").And.Not.Contain("inheritedMember").And.Not.Contain("clientDependency").And.Not.Contain("ownedElement"));
            }
        }

        [TestCase("Property", "yes")]
        [TestCase("Class", "no")]
        public void Verify_that_QueryIsMultiplicityElement_returns_expected_result(string className, string expected)
        {
            Assert.That(this.Render("{{#if (Class.QueryIsMultiplicityElement this)}}yes{{else}}no{{/if}}", className), Is.EqualTo(expected));
        }

        [Test]
        public void Verify_that_WriteCompareForElementComparer_writes_the_statement()
        {
            const string Template = "{{#each (Class.QueryComparedProperties this) as | property |}}{{Property.WriteCompareForElementComparer property ../this}}{{/each}}";

            using (Assert.EnterMultipleScope())
            {
                Assert.That(this.Render(Template, "Property"), Does.Contain("comparisonContext.CompareReference(\"type\", oldElement.Type, newElement.Type);")
                    .And.Contain("comparisonContext.CompareValue(\"isReadOnly\", oldElement.IsReadOnly, newElement.IsReadOnly);")
                    .And.Contain("comparisonContext.CompareOppositeReference(\"association\", \"memberEnd\", oldElement.Association, newElement.Association);"));

                Assert.That(this.Render(Template, "Association"), Does.Contain("comparisonContext.CompareReferences(\"memberEnd\", oldElement.MemberEnd, newElement.MemberEnd, true);"));
                Assert.That(this.Render(Template, "OpaqueExpression"), Does.Contain("comparisonContext.CompareValues(\"body\", oldElement.Body, newElement.Body, true);"));
            }
        }

        [Test]
        public void Verify_that_WriteCompositePropertyForElementComparer_writes_the_statement()
        {
            const string Template = "{{#each (Class.QueryComparedCompositeProperties this) as | property |}}{{Property.WriteCompositePropertyForElementComparer property ../this}}{{/each}}";

            Assert.That(this.Render(Template, "Operation"), Does.Contain("yield return new CompositeProperty(\"precondition\", element.Precondition, false, false, \"ownedRule\");")
                .And.Contain("yield return new CompositeProperty(\"ownedParameter\", element.OwnedParameter, true, false);"));
        }

        [TestCase("{{#each (Class.QueryComparedProperties this)}}{{/each}}")]
        [TestCase("{{#each (Class.QueryComparedCompositeProperties this)}}{{/each}}")]
        [TestCase("{{#each (Class.QueryComparedDerivedProperties this)}}{{/each}}")]
        [TestCase("{{#if (Class.QueryIsMultiplicityElement this)}}{{/if}}")]
        [TestCase("{{Property.WriteCompareForElementComparer this this}}")]
        [TestCase("{{Property.WriteCompositePropertyForElementComparer this this}}")]
        public void Verify_that_an_invalid_context_throws(string template)
        {
            Assert.That(() => this.handlebarsContext.Compile(template)("invalid"), Throws.ArgumentException);
        }

        [TestCase("{{Property.WriteCompareForElementComparer this}}")]
        [TestCase("{{Property.WriteCompositePropertyForElementComparer this}}")]
        public void Verify_that_an_invalid_number_of_arguments_throws(string template)
        {
            Assert.That(() => this.Render(template, "Class"), Throws.InstanceOf<HandlebarsException>());
        }
    }
}
