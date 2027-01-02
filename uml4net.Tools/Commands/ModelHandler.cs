// -------------------------------------------------------------------------------------------------
// <copyright file="ModelHandler.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Tools.Commands
{
    using System;
    using System.Collections.Generic;
    using System.CommandLine;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml;

    using Spectre.Console;

    using uml4net.Extensions.Comparison.Settings;
    using uml4net.Tools.Resources;
    using uml4net.Tools.Services;

    /// <summary>
    /// Abstract super class from which the handlers of all <see cref="ModelCommand"/>s need to derive
    /// </summary>
    public abstract class ModelHandler
    {
        /// <summary>
        /// Gets the PathMap dictionary from which path maps can be resolved
        /// </summary>
        protected Dictionary<string, string> PathMap { get; } = [];

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelHandler"/>
        /// </summary>
        /// <param name="versionChecker">
        /// The <see cref="IVersionChecker"/> used to check the github version
        /// </param>
        protected ModelHandler(IVersionChecker versionChecker)
        {
            this.VersionChecker = versionChecker;
        }

        /// <summary>
        /// The <see cref="IVersionChecker"/> used to check the github version
        /// </summary>
        public IVersionChecker VersionChecker { get; private set; }

        /// <summary>
        /// The value indicating whether the logo should be shown or not
        /// </summary>
        private bool noLogo;

        /// <summary>
        /// The pathmap string
        /// </summary>
        private string[] pathMaps = [];

        /// <summary>
        /// Gets the <see cref="FileInfo"/> where the report is to be generated
        /// </summary>
        protected FileInfo OutputReport { get; private set; }

        /// <summary>
        /// The value indicating whether the generated report needs to be automatically be
        /// opened once generated.
        /// </summary>
        private bool autoOpenReport;

        /// <summary>
        /// Gets a value indicating whether to use strict reading.
        /// </summary>
        /// <remarks>
        /// When Strict Reading is set to true the reader will throw an exception if it encounters an unknown element or attribute.
        /// Otherwise, it will ignore the unknown element or attribute and log a warning.
        /// </remarks>
        protected bool UseStrictReading { get; private set; }

        /// <summary>
        /// Asynchronously invokes the <see cref="ModelHandler"/>
        /// </summary>
        /// <param name="parseResult">
        /// The <see cref="ParseResult"/> that carries the parsed command line arguments
        /// </param>
        /// <param name="cancellationToken">
        /// The <see cref="CancellationToken"/> used to cancel the operation
        /// </param>
        /// <returns>
        /// 0 when successful, another if not
        /// </returns>
        public async Task<int> InvokeAsync(ParseResult parseResult, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }

            await this.VersionChecker.ExecuteAsync(cancellationToken);

            this.ProcessParseResult(parseResult);

            if (!this.InputValidation())
            {
                return -1;
            }

            var isValidExtension = this.IsValidReportExtension();
            if (!isValidExtension.Item1)
            {
                AnsiConsole.WriteLine("");
                AnsiConsole.MarkupLine($"[red] {Markup.Escape(isValidExtension.Item2)} [/]");
                AnsiConsole.MarkupLine($"[purple]{Markup.Escape(this.OutputReport.FullName)}[/]");
                AnsiConsole.WriteLine("");
                return -1;
            }
            
            try
            {
                await AnsiConsole.Status()
                    .AutoRefresh(true)
                    .SpinnerStyle(Style.Parse("green bold"))
                    .StartAsync($"Preparing Warp Engines for {this.QueryReportType()} reporting...", async ctx =>
                    {
                        AnsiConsole.WriteLine();
                        AnsiConsole.MarkupLine("[yellow]Initializing report parameters...[/]");
                        AnsiConsole.WriteLine();
                        AnsiConsole.MarkupLine($"[green] --no-logo: {Markup.Escape(this.noLogo.ToString(CultureInfo.CurrentCulture))}[/]");

                        foreach (var (option, inputModel) in this.QueryInputModels())
                        {
                            AnsiConsole.MarkupLine($"[green] {option}: {Markup.Escape(inputModel.Name)}[/]");
                        }

                        AnsiConsole.MarkupLine($"[green] --auto-open-report: {Markup.Escape(this.autoOpenReport.ToString(CultureInfo.CurrentCulture))}[/]");
                        AnsiConsole.MarkupLine($"[green] --use-strict-reading: {Markup.Escape(this.UseStrictReading.ToString(CultureInfo.CurrentCulture))}[/]");
                        AnsiConsole.WriteLine();
                        await Task.Delay(500, cancellationToken);

                        ctx.Status("[yellow]Generating UML Model report...[/]");
                        AnsiConsole.WriteLine();
                        await Task.Delay(1000, cancellationToken);

                        this.GenerateReport();

                        AnsiConsole.MarkupLine($"[grey]LOG:[/] UML {this.QueryReportType()} report generated at [bold]{Markup.Escape(this.OutputReport.FullName)}[/]");
                        AnsiConsole.WriteLine();

                        this.ExecuteAutoOpen(ctx);

                        ctx.Status("[green]Dropping to impulse speed[/]");
                        await Task.Delay(500, cancellationToken);

                        return 0;
                    });
            }
            catch (OperationCanceledException)
            {
                // now that the cancellationToken is passed to the awaited delays, cancellation surfaces
                // from within the status block; it is not a failure to report, so it is rethrown to keep
                // the cancellation contract of InvokeAsync rather than being swallowed as a generic error
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine("[yellow]The operation was cancelled[/]");
                AnsiConsole.WriteLine();

                throw;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine("[red]The report file could not be generated or opened. Make sure the file is not open and try again.[/]");
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(ex.Message)}[/]");
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine("[green]Dropping to impulse speed[/]");
                AnsiConsole.WriteLine();

                return -1;
            }
            catch (Exception ex) when (ex is InvalidComparisonSettingsException or InvalidDataException or XmlException)
            {
                // the value of an option is wrong or the file is not a UML model, which is not an issue to report
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(ex.Message)}[/]");
                AnsiConsole.WriteLine();

                return -1;
            }
            catch (Exception ex)
            {
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine("[red]An exception occurred[/]");
                AnsiConsole.MarkupLine("[green]Dropping to impulse speed[/]");
                AnsiConsole.MarkupLine("[red]please report an issue at[/]");
                AnsiConsole.MarkupLine("[link] https://github.com/STARIONGROUP/uml4net/issues [/]");
                AnsiConsole.WriteLine();
                AnsiConsole.WriteException(ex);

                return -1;
            }

            return 0;
        }

        /// <summary>
        /// Queries the models that are read
        /// </summary>
        /// <returns>
        /// The name of the command line option and the <see cref="FileInfo"/> of each model
        /// </returns>
        protected abstract IEnumerable<(string Option, FileInfo InputModel)> QueryInputModels();

        /// <summary>
        /// Queries the name of the type of report that is generated
        /// </summary>
        /// <returns>
        /// human-readable name of the report type
        /// </returns>
        protected abstract string QueryReportType();

        /// <summary>
        /// Verifies whether the extension of the <see cref="OutputReport"/> is valid or not
        /// </summary>
        /// <returns>
        /// A Tuple of bool and string, where the string contains a description of the verification.
        /// Either stating that the extension is valid or not.
        /// </returns>
        protected abstract Tuple<bool, string> IsValidReportExtension();

        /// <summary>
        /// Generates the report and writes it to the <see cref="OutputReport"/>
        /// </summary>
        protected abstract void GenerateReport();

        /// <summary>
        /// Process the <see cref="ParseResult"/> and set to the associated properties
        /// </summary>
        /// <param name="parseResult">
        /// The instance of <see cref="ParseResult"/> that contains the parsed commandline arguments
        /// </param>
        protected virtual void ProcessParseResult(ParseResult parseResult)
        {
            this.noLogo = parseResult.GetValue<bool>("--no-logo");
            this.pathMaps = parseResult.GetValue<string[]>("--pathmaps");
            this.autoOpenReport = parseResult.GetValue<bool>("--auto-open-report");
            this.UseStrictReading = parseResult.GetValue<bool>("--use-strict-reading");
            this.OutputReport = parseResult.GetValue<FileInfo>("--output-report");
        }

        /// <summary>
        /// validates the options
        /// </summary>
        /// <returns>
        /// true when the options are valid, false when not
        /// </returns>
        protected virtual bool InputValidation()
        {
            if (!this.noLogo)
            {
                AnsiConsole.Markup($"[blue]{ResourceLoader.QueryLogo()}[/]");
            }

            foreach (var (_, inputModel) in this.QueryInputModels())
            {
                if (!inputModel.Exists)
                {
                    AnsiConsole.WriteLine("");
                    AnsiConsole.MarkupLine($"[red]The specified input UML model does not exist[/]");
                    AnsiConsole.MarkupLine($"[purple]{Markup.Escape(inputModel.FullName)}[/]");
                    AnsiConsole.WriteLine("");
                    return false;
                }
            }

            foreach (var pair in this.pathMaps)
            {
                var parts = pair.Split('=', 2);
                if (parts.Length != 2)
                {
                    continue;
                }

                if (!Path.Exists(parts[1]))
                {
                    AnsiConsole.WriteLine("");
                    AnsiConsole.MarkupLine($"[red]The specified Path Map does not exist[/]");
                    AnsiConsole.MarkupLine($"[purple]{Markup.Escape(pair)}[/]");
                    AnsiConsole.WriteLine("");
                    return false;
                }

                this.PathMap[parts[0]] = parts[1];
            }

            return true;
        }

        /// <summary>
        /// Automatically opens the generated report
        /// </summary>
        /// <param name="ctx">
        /// Spectre Console <see cref="StatusContext"/>
        /// </param>
        protected void ExecuteAutoOpen(StatusContext ctx)
        {
            if (this.autoOpenReport)
            {
                this.OpenGeneratedReport(status => ctx.Status(status));
            }
        }

        /// <summary>
        /// Opens the generated report on a best-effort basis, reporting progress through the provided
        /// <paramref name="updateStatus"/> callback. When opening fails, the reason and the report path are
        /// written to the console so the report can still be opened manually.
        /// </summary>
        /// <param name="updateStatus">
        /// Callback used to surface progress to the user (e.g. the Spectre <see cref="StatusContext"/> status)
        /// </param>
        protected void OpenGeneratedReport(Action<string> updateStatus)
        {
            updateStatus("Opening generated report");
            Thread.Sleep(1500);

            if (this.TryOpenReport(out var failureReason))
            {
                updateStatus("Generated report opened");
                return;
            }

            updateStatus("Opening of generated report failed, please open manually");
            Thread.Sleep(1500);

            AnsiConsole.MarkupLine($"[yellow]The generated report could not be opened automatically: {Markup.Escape(failureReason)}[/]");
            AnsiConsole.MarkupLine($"[yellow]Please open it manually at [bold]{Markup.Escape(this.OutputReport?.FullName ?? string.Empty)}[/][/]");
        }

        /// <summary>
        /// Attempts to open the generated report on a best-effort basis
        /// </summary>
        /// <param name="failureReason">
        /// When the report could not be opened, contains a short reason describing why; otherwise <c>null</c>
        /// </param>
        /// <returns>
        /// true when the report was opened, false when opening failed
        /// </returns>
        protected bool TryOpenReport(out string failureReason)
        {
            try
            {
                this.OpenReport();
                failureReason = null;
                return true;
            }
            catch (Exception exception) when (exception is Win32Exception or InvalidOperationException or FileNotFoundException or ObjectDisposedException or PlatformNotSupportedException)
            {
                // these are the exceptions Process.Start can raise (e.g. no associated application,
                // access denied, missing file); surface the reason rather than swallowing it silently
                failureReason = exception.Message;
                return false;
            }
        }

        /// <summary>
        /// Opens the generated report using the operating system's default application
        /// </summary>
        protected virtual void OpenReport()
        {
            Process.Start(new ProcessStartInfo(this.OutputReport.FullName) { UseShellExecute = true });
        }
    }
}
