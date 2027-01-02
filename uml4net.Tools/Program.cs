// -------------------------------------------------------------------------------------------------
// <copyright file="Program.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Tools
{
    using System.CommandLine;
    using System.Diagnostics.CodeAnalysis;
    using System.Threading.Tasks;

    using Autofac.Extensions.DependencyInjection;

    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;

    using Serilog;
    using Serilog.Core;
    using Serilog.Events;

    using uml4net.Extensions.Comparison.Comparers;
    using uml4net.Reporting.Drawing;
    using uml4net.Reporting.Generators;
    using uml4net.Reporting.Loaders;
    using uml4net.Tools.Commands;
    using uml4net.Tools.Services;

    /// <summary>
    /// Main entry point for the command line application
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class Program
    {
        /// <summary>
        /// Runtime-adjustable Serilog minimum level.
        /// </summary>
        private static readonly LoggingLevelSwitch LoggingLevelSwitch = new();

        /// <summary>
        /// Main entry point for the command line application
        /// </summary>
        /// <param name="args">
        /// command line arguments
        /// </param>
        public static async Task<int> Main(string[] args)
        {
            using var host = CreateHostBuilder(args).Build();

            var rootCommand = CreateCommandChain(host);

            var parseResult = rootCommand.Parse(args);

            var result = await parseResult.InvokeAsync();

            return result;
        }

        /// <summary>
        /// Creates the <see cref="IHostBuilder"/>
        /// </summary>
        /// <param name="args">
        /// the command line arguments
        /// </param>
        /// <returns>
        /// a configured instance of <see cref="IHostBuilder"/>
        /// </returns>
        private static IHostBuilder CreateHostBuilder(string[] args)
        {
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureLogging(loggingBuilder =>
                {
                    loggingBuilder.ClearProviders();
                    var template = "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] ({SourceContext}) {Message:lj}{NewLine}{Exception}";
                    var loggerConfig = new LoggerConfiguration()
                        .Enrich.FromLogContext()
                        .MinimumLevel.ControlledBy(LoggingLevelSwitch)
                        .WriteTo.File("uml4net.logs",
                            rollingInterval: RollingInterval.Day,
                            outputTemplate: template);

                    var serilogLogger = loggerConfig.CreateLogger();
                    loggingBuilder.AddSerilog(serilogLogger, dispose: true);

                    loggingBuilder.SetMinimumLevel(LogLevel.Information);
                })
                .UseServiceProviderFactory(new AutofacServiceProviderFactory())
                .ConfigureServices(services =>
                {
                    services.AddHttpClient();

                    services.AddSingleton<IVersionChecker, VersionChecker>();
                    services.AddSingleton<IInheritanceDiagramRenderer, InheritanceDiagramRenderer>();
                    services.AddSingleton<IAssociationDiagramRenderer, AssociationDiagramRenderer>();
                    services.AddSingleton<IXlReportGenerator, XlReportGenerator>();
                    services.AddSingleton<IModelInspector, ModelInspector>();
                    services.AddSingleton<IHtmlReportGenerator, HtmlReportGenerator>();
                    services.AddSingleton<IMarkdownReportGenerator, MarkdownReportGenerator>();
                    services.AddSingleton<IModelLoader, ModelLoader>();
                    services.AddSingleton<IIdenticalFilesChecker, IdenticalFilesChecker>();
                    services.AddSingleton<IElementComparerFacade, ElementComparerFacade>();
                    services.AddSingleton<IHtmlComparisonReportGenerator, HtmlComparisonReportGenerator>();
                    services.AddSingleton<IMarkdownComparisonReportGenerator, MarkdownComparisonReportGenerator>();
                });

            return host;
        }

        /// <summary>
        /// Creates the root and sub commands
        /// </summary>
        /// <returns>
        /// returns an instance of <see cref="RootCommand"/>
        /// </returns>
        private static RootCommand CreateCommandChain(IHost host)
        {
            var root = new RootCommand("uml4net Tools");

            var reportCommand = new XlReportCommand();

            reportCommand.SetAction((parseResult, cancellationToken) =>
            {
                ApplyLogLevel(parseResult);

                using var scope = host.Services.CreateScope();
                var generator = scope.ServiceProvider.GetService<IXlReportGenerator>();
                var versionChecker = scope.ServiceProvider.GetService<IVersionChecker>();
                var handler = new XlReportCommand.Handler(generator, versionChecker);
                return handler.InvokeAsync(parseResult, cancellationToken);
            });
            root.Add(reportCommand);

            var modelInspectionCommand = new ModelInspectionCommand();
            modelInspectionCommand.SetAction((parseResult, cancellationToken) =>
            {
                ApplyLogLevel(parseResult);

                using var scope = host.Services.CreateScope();
                var generator = scope.ServiceProvider.GetService<IModelInspector>();
                var versionChecker = scope.ServiceProvider.GetService<IVersionChecker>();
                var handler = new ModelInspectionCommand.Handler(generator, versionChecker);
                return handler.InvokeAsync(parseResult, cancellationToken);
            });
            root.Add(modelInspectionCommand);

            var htmlReportCommand = new HtmlReportCommand();
            htmlReportCommand.SetAction((parseResult, cancellationToken) =>
            {
                ApplyLogLevel(parseResult);

                using var scope = host.Services.CreateScope();
                var generator = scope.ServiceProvider.GetService<IHtmlReportGenerator>();
                var versionChecker = scope.ServiceProvider.GetService<IVersionChecker>();
                var handler = new HtmlReportCommand.Handler(generator, versionChecker);
                return handler.InvokeAsync(parseResult, cancellationToken);
            });
            root.Add(htmlReportCommand);

            var markdownReportCommand = new MarkdownReportCommand();
            markdownReportCommand.SetAction((parseResult, cancellationToken) =>
            {
                ApplyLogLevel(parseResult);

                using var scope = host.Services.CreateScope();
                var generator = scope.ServiceProvider.GetService<IMarkdownReportGenerator>();
                var versionChecker = scope.ServiceProvider.GetService<IVersionChecker>();
                var handler = new MarkdownReportCommand.Handler(generator, versionChecker);
                return handler.InvokeAsync(parseResult, cancellationToken);
            });
            root.Add(markdownReportCommand);

            var compareCommand = new CompareCommand();
            compareCommand.SetAction((parseResult, cancellationToken) =>
            {
                ApplyLogLevel(parseResult);

                using var scope = host.Services.CreateScope();
                var markdownGenerator = scope.ServiceProvider.GetService<IMarkdownComparisonReportGenerator>();
                var htmlGenerator = scope.ServiceProvider.GetService<IHtmlComparisonReportGenerator>();
                var modelLoader = scope.ServiceProvider.GetService<IModelLoader>();
                var identicalFilesChecker = scope.ServiceProvider.GetService<IIdenticalFilesChecker>();
                var elementComparerFacade = scope.ServiceProvider.GetService<IElementComparerFacade>();
                var versionChecker = scope.ServiceProvider.GetService<IVersionChecker>();
                var loggerFactory = scope.ServiceProvider.GetService<ILoggerFactory>();
                var handler = new CompareCommand.Handler(markdownGenerator, htmlGenerator, modelLoader, identicalFilesChecker, elementComparerFacade, versionChecker, loggerFactory);
                return handler.InvokeAsync(parseResult, cancellationToken);
            });
            root.Add(compareCommand);

            return root;
        }

        /// <summary>
        /// Reads the log level from the parse result and updates the Serilog <see cref="LoggingLevelSwitch"/>>.
        /// </summary>
        private static void ApplyLogLevel(ParseResult parseResult)
        {
            LoggingLevelSwitch.MinimumLevel = parseResult.GetValue<LogEventLevel>("--log-level");
        }
    }
}
