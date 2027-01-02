// -------------------------------------------------------------------------------------------------
// <copyright file="ElementComparerFacadeTestFixture.cs" company="Starion Group S.A.">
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
    using System.Reflection;

    using NUnit.Framework;

    using uml4net.Actions;
    using uml4net.Classification;
    using uml4net.CommonStructure;
    using uml4net.Extensions.Comparison.Comparers;
    using uml4net.StructuredClassifiers;

    /// <summary>
    /// Suite of tests for the generated <see cref="ElementComparerFacade"/> and the generated comparers
    /// </summary>
    [TestFixture]
    public class ElementComparerFacadeTestFixture
    {
        /// <summary>
        /// The concrete metaclasses, which are the classes that implement <see cref="IElement"/>
        /// </summary>
        private static readonly Type[] Metaclasses = typeof(Class).Assembly.GetTypes()
            .Where(x => x is { IsClass: true, IsAbstract: false } && typeof(IElement).IsAssignableFrom(x))
            .OrderBy(x => x.Name, StringComparer.Ordinal)
            .ToArray();

        private ElementComparerFacade elementComparerFacade;

        [SetUp]
        public void SetUp()
        {
            this.elementComparerFacade = new ElementComparerFacade();
        }

        [Test]
        public void Verify_that_every_concrete_metaclass_has_a_comparer()
        {
            Assert.That(this.elementComparerFacade.Metaclasses, Is.EquivalentTo(Metaclasses.Select(x => x.Name)));
        }

        [TestCaseSource(nameof(Metaclasses))]
        public void Verify_that_every_comparer_compares_the_properties_of_its_metaclass(Type metaclass)
        {
            var oldElement = (IElement)Activator.CreateInstance(metaclass);
            var newElement = (IElement)Activator.CreateInstance(metaclass);
            var context = new RecordingContext();

            this.elementComparerFacade.Compare(metaclass.Name, oldElement, newElement, context);

            // the names of the properties of the metaclass, other than the derived and redefined ones
            var compositeProperties = this.elementComparerFacade.QueryCompositeProperties(newElement).ToList();
            var names = metaclass.GetProperties().Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

            var comparer = typeof(ElementComparerFacade).Assembly.GetType($"uml4net.Extensions.Comparison.Comparers.{metaclass.Name}Comparer", true);
            var instance = Activator.CreateInstance(comparer!);
            var compare = comparer.GetMethod("Compare");
            var queryCompositeProperties = comparer.GetMethod("QueryCompositeProperties");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(context.PropertyNames, Is.Unique);
                Assert.That(context.PropertyNames.Concat(compositeProperties.Select(x => x.Name)), Is.SubsetOf(names).Using((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase));
                Assert.That(compositeProperties.Select(x => x.Name), Is.Unique);
                Assert.That(compositeProperties.SelectMany(x => x.Elements), Is.Empty);

                Assert.That(() => compare!.Invoke(instance, [null, newElement, context]), Throws.InstanceOf<TargetInvocationException>().With.InnerException.InstanceOf<ArgumentNullException>());
                Assert.That(() => compare!.Invoke(instance, [oldElement, null, context]), Throws.InstanceOf<TargetInvocationException>().With.InnerException.InstanceOf<ArgumentNullException>());
                Assert.That(() => compare!.Invoke(instance, [oldElement, newElement, null]), Throws.InstanceOf<TargetInvocationException>().With.InnerException.InstanceOf<ArgumentNullException>());
                Assert.That(() => ((IEnumerable<CompositeProperty>)queryCompositeProperties!.Invoke(instance, [null]))!.ToList(), Throws.InstanceOf<Exception>());
            }
        }

        [Test]
        public void Verify_that_owner_ends_and_redefined_properties_are_left_out()
        {
            var context = new RecordingContext { IncludeDerived = false };

            this.elementComparerFacade.Compare("Property", new Property { Association = new Association() }, new Property(), context);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(context.PropertyNames, Does.Contain("type").And.Contain("isReadOnly").And.Contain("lower").And.Contain("upper").And.Contain("subsettedProperty"));
                Assert.That(context.PropertyNames, Does.Not.Contain("class").And.Not.Contain("owningAssociation").And.Not.Contain("association").And.Not.Contain("opposite"));
                Assert.That(context.OppositePropertyNames, Does.Contain("memberEnd"));
            }
        }

        [Test]
        public void Verify_that_an_unknown_metaclass_is_not_supported()
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(() => this.elementComparerFacade.Compare("Unknown", new Class(), new Class(), new RecordingContext()), Throws.InvalidOperationException);
                Assert.That(() => this.elementComparerFacade.QueryCompositeProperties(new UnknownElement()).ToList(), Throws.InvalidOperationException);
            }
        }

        [Test]
        public void Verify_that_a_context_can_ignore_everything()
        {
            Assert.That(() => this.elementComparerFacade.Compare("OpaqueAction", new OpaqueAction(), new OpaqueAction(), new EmptyContext()), Throws.Nothing);
        }

        /// <summary>
        /// A metaclass that is not part of UML
        /// </summary>
        private sealed class UnknownElement : Class;

        /// <summary>
        /// A <see cref="ComparisonContext"/> that overrides nothing
        /// </summary>
        private sealed class EmptyContext : ComparisonContext;

        /// <summary>
        /// A <see cref="ComparisonContext"/> that records the names of the properties that are compared
        /// </summary>
        private sealed class RecordingContext : ComparisonContext
        {
            public bool IncludeDerived { get; init; } = true;

            public List<string> PropertyNames { get; } = [];

            public List<string> OppositePropertyNames { get; } = [];

            public override bool IncludeDerivedProperties => this.IncludeDerived;

            public override void CompareValue<TValue>(string propertyName, TValue oldValue, TValue newValue)
            {
                this.PropertyNames.Add(propertyName);
            }

            public override void CompareValues<TValue>(string propertyName, IEnumerable<TValue> oldValues, IEnumerable<TValue> newValues, bool isOrdered)
            {
                this.PropertyNames.Add(propertyName);
            }

            public override void CompareReference(string propertyName, IElement oldValue, IElement newValue, params string[] subsettedPropertyNames)
            {
                this.PropertyNames.Add(propertyName);
            }

            public override void CompareReferences(string propertyName, IEnumerable<IElement> oldValues, IEnumerable<IElement> newValues, bool isOrdered, params string[] subsettedPropertyNames)
            {
                this.PropertyNames.Add(propertyName);
            }

            public override void CompareOppositeReferences(string propertyName, string oppositePropertyName, IEnumerable<IElement> oldValues, IEnumerable<IElement> newValues)
            {
                this.OppositePropertyNames.Add(oppositePropertyName);
            }
        }
    }
}
