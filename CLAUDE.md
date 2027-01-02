# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

uml4net is a suite of .NET libraries for deserializing UML 2.5.1 models from XMI format and supporting template-based code generation. Licensed under Apache 2.0 by Starion Group S.A.

## Build & Test Commands

```bash
# Restore, build, test
dotnet restore uml4net.sln
dotnet build uml4net.sln
dotnet test uml4net.sln --no-restore --no-build --verbosity normal

# Run a single test project
dotnet test uml4net.xmi.Tests/uml4net.xmi.Tests.csproj --no-restore --no-build --verbosity normal

# Run a single test by name
dotnet test uml4net.sln --no-restore --no-build --filter "FullyQualifiedName~TestClassName.TestMethodName"

# Build with CI flag (used in GitHub Actions)
dotnet build --no-restore /p:ContinuousIntegrationBuild=true

# Test with coverage
dotnet test uml4net.sln --no-restore --no-build --verbosity normal /p:CollectCoverage=true /p:CoverletOutput="../CoverageResults/" /p:MergeWith="../CoverageResults/coverage.json" /p:CoverletOutputFormat=\"opencover,json\"
```

**Test framework**: NUnit 5.x (central package management in `Directory.Packages.props`). Target: .NET 10.0 for test and tool projects; libraries target .NET Standard 2.0. CI uses the .NET 10 SDK.

**NuGetAudit**: `Directory.Build.props` makes `dotnet restore` fail on high and critical vulnerabilities (NU1903/NU1904) in any package, transitive included, locally too. Fix one by overriding the transitive package: its version in `Directory.Packages.props`, a `PackageReference` in the project that brings it in. See `SECURITY.md`.

## Architecture

### Project Structure

| Project | Purpose |
|---------|---------|
| **uml4net** | Core UML 2.5.1 class/interface definitions (mostly auto-generated) |
| **uml4net.xmi** | XMI reader: deserializes UML models from XMI files |
| **uml4net.Extensions** | Extension methods for code generation support |
| **uml4net.xmi.Extensions.EnterpriseArchitect** | Enterprise Architect-specific XMI handling |
| **uml4net.HandleBars** | Handlebars template helpers for code generation |
| **uml4net.Comparison** | Compares two UML models on their content (comparers mostly auto-generated) |
| **uml4net.CodeGenerator** | Code generation engine (uses Roslyn) |
| **uml4net.Reporting** | Report generation (HTML, Excel, SVG; Markdown and HTML for comparisons) |
| **uml4net.Tools** | CLI application (uses System.CommandLine) |

### Auto-Generated Code

The `uml4net` core project is predominantly auto-generated from the UML 2.5.1 specification metamodel. These directories contain generated files and **should not be manually edited**:

- `uml4net/AutoGenClasses/` — concrete UML element classes
- `uml4net/AutoGenInterfaces/` — UML element interfaces
- `uml4net/AutoGenEnumeration/` — UML enumerations
- `uml4net.xmi/AutoGenXmiReaders/` — XMI element reader classes
- `uml4net.xmi/AutoGenXmiWriters/` — XMI element writer classes (regenerate via the `[Explicit]` test `XmiWriterGeneratorTestFixture.Regenerate_AutoGenXmiWriters_of_uml4net_xmi`)
- `uml4net.Comparison/AutoGenComparers/` — property comparer classes (regenerate via the `[Explicit]` test `ElementComparerGeneratorTestFixture.Regenerate_AutoGenComparers_of_uml4net_Comparison`)

Generated files contain the marker: `THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!`

### Key Types & Patterns

- **Entry point (reading)**: `XmiReaderBuilder.Create().Build()` returns an `IXmiReader`
- **Entry point (writing)**: `XmiWriterBuilder.Create().Build()` returns an `IXmiWriter`; `IXmiWriterSettings.ExternalReferenceResolution` selects href vs include handling of external references; `IXmiWriterSettings.UseCanonicalXmi` writes Canonical XMI (XMI 2.5.1 Annex B: element form, canonical order, B.6 ids derived from the model, two-pass write in `XmiWriter`), otherwise ids are written as read
- **Entry point (comparing)**: `UmlComparerBuilder.Create().Build()` returns an `IUmlComparer`; `IUmlComparerSettings` selects what is compared; `WithMatchingStrategy<T>` adds an `IMatchingStrategy`, `WithElementMatcher<T>` replaces the matching
- **IElement** is the root interface for all UML elements
- **IContainerList\<T\>** manages owned element collections
- **IXmiElementCache** provides element lookup by XMI ID
- **Dependency injection**: Autofac containers configured via `XmiReaderBuilder`
- **Decorators**: Custom attributes (`[Class]`, `[Property]`, `[SubsettedProperty]`) annotate generated code with UML metamodel metadata
- Namespaces mirror UML 2.5.1 packages: `uml4net.CommonStructure`, `uml4net.Classification`, `uml4net.StructuredClassifiers`, `uml4net.Packages`, `uml4net.StateMachines`, etc.

## Code Style

- 4 spaces indentation, no tabs
- No `_` prefix on member names; use `this.` for instance members
- Use `var` unless the type is ambiguous
- Use C# type aliases (`int`, `string`, not `Int32`, `String`)
- Always wrap blocks in curly braces, even single-line
- `using` statements go inside the namespace
- `System.*` namespaces go first, then other namespaces shall be sorted alphabeticaly
- **No `#region` directives**
- All public members require XML documentation (`///`)

## Code Quality

- We use SonarQube with a quality gate that expects **at least 80% code coverage on new code**.
- When writing new code, always add or update unit tests to meet this coverage threshold.
- Run coverage locally with the `dotnet test` coverage command in Build & Test Commands above.

### File Header

Every `.cs` file must have the SPDX copyright header (the repository is [REUSE](https://reuse.software) compliant; `LICENSES/Apache-2.0.txt` holds the license text):
<!-- REUSE-IgnoreStart -->
```csharp
// -------------------------------------------------------------------------------------------------
// <copyright file="FileName.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------
```
<!-- REUSE-IgnoreEnd -->

Files that can't carry a header (test data, images, project and solution files) are covered by `REUSE.toml`. Third-party files (OMG metamodels in `resources/` and `uml4net.xmi/Resources/UML.xmi`, MagicDraw and Enterprise Architect files) must be listed there with their own copyright holder, never as Starion/Apache-2.0. Check with `reuse lint`.

## Git Workflow

- Default branch: `development` (never work directly on master)
- Create feature branches from `development`
- Rebase before submitting PRs

## Local do's and dont's

- This is a C# codebase, refrain from using Python to verify the correctness of the implementation.