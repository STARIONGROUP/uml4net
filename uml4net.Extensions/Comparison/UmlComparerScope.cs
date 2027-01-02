// -------------------------------------------------------------------------------------------------
// <copyright file="UmlComparerScope.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison
{
    using System;

    using Autofac;

    using Microsoft.Extensions.Logging;

    using uml4net.Extensions.Comparison.Comparers;
    using uml4net.Extensions.Comparison.Matching;
    using uml4net.Extensions.Comparison.Settings;

    /// <summary>
    /// Represents the scope for configuring and managing services used by the UML comparer.
    /// </summary>
    public class UmlComparerScope : IUmlComparerScope
    {
        /// <summary>
        /// Gets the Autofac container builder for configuring services.
        /// </summary>
        internal ContainerBuilder ContainerBuilder { get; } = new();

        /// <summary>
        /// Gets the Autofac container for resolving services.
        /// </summary>
        internal IContainer Container { get; private set; }

        /// <summary>
        /// Gets the service scope which provides a scoped lifetime for services.
        /// </summary>
        internal ILifetimeScope Scope { get; private set; }

        /// <summary>
        /// Builds the service provider and service scope from the configured service collection.
        /// </summary>
        internal void CreateScope()
        {
            this.Container = this.ContainerBuilder.Build();
            this.Scope = this.Container.BeginLifetimeScope();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UmlComparerScope"/> class and configures default services.
        /// </summary>
        internal UmlComparerScope()
        {
            // Overridable services
            this.ContainerBuilder.RegisterType<DefaultComparerSettings>().As<IUmlComparerSettings>().SingleInstance();
            this.ContainerBuilder.RegisterType<ElementMatcher>().As<IElementMatcher>().SingleInstance();

            // Required services
            this.ContainerBuilder.RegisterGeneric(typeof(Logger<>)).As(typeof(ILogger<>));
            this.ContainerBuilder.RegisterInstance(this).As<IUmlComparerScope>().SingleInstance();

            this.ContainerBuilder.RegisterType<ElementKeyCalculator>().As<IElementKeyCalculator>().SingleInstance();

            // Matching strategies, in the order in which they are tried
            this.ContainerBuilder.RegisterType<RootPackageMatchingStrategy>().As<IMatchingStrategy>().SingleInstance();
            this.ContainerBuilder.RegisterType<XmiIdMatchingStrategy>().As<IMatchingStrategy>().SingleInstance();
            this.ContainerBuilder.RegisterType<QualifiedNameMatchingStrategy>().As<IMatchingStrategy>().SingleInstance();
            this.ContainerBuilder.RegisterType<RoleMatchingStrategy>().As<IMatchingStrategy>().SingleInstance();
            this.ContainerBuilder.RegisterType<SimilarityMatchingStrategy>().As<IMatchingStrategy>().SingleInstance();

            // Comparers
            this.ContainerBuilder.RegisterType<ElementComparerFacade>().As<IElementComparerFacade>().SingleInstance();
            this.ContainerBuilder.RegisterType<StereoTypeApplicationComparer>().As<IStereoTypeApplicationComparer>().SingleInstance();
            this.ContainerBuilder.RegisterType<UmlComparer>().As<IUmlComparer>();
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        /// <param name="disposing">
        /// A value indicating whether this class is being disposed of
        /// </param>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.Container?.Dispose();
            }
        }

        /// <summary>
        /// Finalizer
        /// </summary>
        ~UmlComparerScope()
        {
            this.Dispose(false);
        }
    }
}
