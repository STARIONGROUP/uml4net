// -------------------------------------------------------------------------------------------------
// <copyright file="UmlComparerBuilder.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison
{
    using Autofac;

    using Microsoft.Extensions.Logging;

    using uml4net.Extensions.Comparison.Matching;
    using uml4net.Extensions.Comparison.Settings;

    /// <summary>
    /// Provides builder methods to configure and create an instance of <see cref="IUmlComparer" />.
    /// </summary>
    public static class UmlComparerBuilder
    {
        /// <summary>
        /// Delegate for configuring IUmlComparerSettings.
        /// </summary>
        /// <param name="settings">The settings instance to configure.</param>
        public delegate void ConfigureUmlComparerSettings(IUmlComparerSettings settings);

        /// <summary>
        /// Creates a new instance of <see cref="UmlComparerScope" /> used to configure services for a UML comparer.
        /// </summary>
        /// <returns>
        /// A new <see cref="UmlComparerScope" /> to configure and build the UML comparer.
        /// </returns>
        public static UmlComparerScope Create()
        {
            return new UmlComparerScope();
        }

        /// <summary>
        /// Configures the <see cref="UmlComparerScope" /> using a builder delegate to set properties of the
        /// <see cref="IUmlComparerSettings" /> instance.
        /// </summary>
        /// <param name="scope">The <see cref="UmlComparerScope" /> being configured.</param>
        /// <param name="configure">The delegate to configure the <see cref="IUmlComparerSettings" />.</param>
        /// <returns>
        /// The configured <see cref="UmlComparerScope" /> instance.
        /// </returns>
        public static UmlComparerScope UsingSettings(this UmlComparerScope scope, ConfigureUmlComparerSettings configure)
        {
            var settings = new DefaultComparerSettings();
            configure(settings);
            scope.ContainerBuilder.RegisterInstance(settings).As<IUmlComparerSettings>();
            return scope;
        }

        /// <summary>
        /// Configures the <see cref="UmlComparerScope" /> to use the provided <see cref="IUmlComparerSettings" /> instance.
        /// </summary>
        /// <param name="scope">The <see cref="UmlComparerScope" /> being configured.</param>
        /// <param name="settings">The <see cref="IUmlComparerSettings" /> to be used by the UML comparer.</param>
        /// <returns>
        /// The configured <see cref="UmlComparerScope" /> instance.
        /// </returns>
        public static UmlComparerScope UsingSettings(this UmlComparerScope scope, IUmlComparerSettings settings)
        {
            scope.ContainerBuilder.RegisterInstance(settings).As<IUmlComparerSettings>();
            return scope;
        }

        /// <summary>
        /// Configures the <see cref="UmlComparerScope" /> to use the provided <see cref="ILoggerFactory" /> for logging.
        /// </summary>
        /// <param name="scope">The <see cref="UmlComparerScope" /> being configured.</param>
        /// <param name="loggerFactory">The <see cref="ILoggerFactory" /> to be used for logging.</param>
        /// <returns>
        /// The configured <see cref="UmlComparerScope" /> instance.
        /// </returns>
        public static UmlComparerScope WithLogger(this UmlComparerScope scope, ILoggerFactory loggerFactory)
        {
            // the logger factory belongs to the caller, it may not be disposed with the scope
            scope.ContainerBuilder.RegisterInstance(loggerFactory).As<ILoggerFactory>().SingleInstance().ExternallyOwned();
            return scope;
        }

        /// <summary>
        /// Adds an <see cref="IMatchingStrategy" />, which is tried after the default ones. A strategy whose
        /// <see cref="IMatchingStrategy.IsLikely" /> is false is tried before the matching on similarity.
        /// </summary>
        /// <typeparam name="TMatchingStrategy">The type of the <see cref="IMatchingStrategy" /></typeparam>
        /// <param name="scope">The <see cref="UmlComparerScope" /> being configured.</param>
        /// <returns>
        /// The configured <see cref="UmlComparerScope" /> instance.
        /// </returns>
        public static UmlComparerScope WithMatchingStrategy<TMatchingStrategy>(this UmlComparerScope scope) where TMatchingStrategy : IMatchingStrategy
        {
            scope.ContainerBuilder.RegisterType<TMatchingStrategy>().As<IMatchingStrategy>().SingleInstance();
            return scope;
        }

        /// <summary>
        /// Replaces the <see cref="IElementMatcher" />, and with it the way in which elements are matched.
        /// </summary>
        /// <typeparam name="TElementMatcher">The type of the <see cref="IElementMatcher" /></typeparam>
        /// <param name="scope">The <see cref="UmlComparerScope" /> being configured.</param>
        /// <returns>
        /// The configured <see cref="UmlComparerScope" /> instance.
        /// </returns>
        public static UmlComparerScope WithElementMatcher<TElementMatcher>(this UmlComparerScope scope) where TElementMatcher : IElementMatcher
        {
            scope.ContainerBuilder.RegisterType<TElementMatcher>().As<IElementMatcher>().SingleInstance();
            return scope;
        }

        /// <summary>
        /// Builds and configures the <see cref="IUmlComparer" /> based on the services added to the <see cref="UmlComparerScope" />.
        /// </summary>
        /// <param name="scope">The <see cref="UmlComparerScope" /> being used to build the UML comparer.</param>
        /// <returns>
        /// A fully configured instance of <see cref="IUmlComparer" />.
        /// </returns>
        public static IUmlComparer Build(this UmlComparerScope scope)
        {
            scope.CreateScope();
            return scope.Scope.Resolve<IUmlComparer>();
        }
    }
}
