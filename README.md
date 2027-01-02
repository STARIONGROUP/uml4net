![uml4net](https://raw.githubusercontent.com/STARIONGROUP/uml4net/master/uml4net-logo.png)

# Introduction

Uml4net is a suite of dotnet core libraries and tools that are used to deserialize (read) and serialize (write) a UML version 2.5.1 model in XMI 2.5.1 form. Uml4net is typically used to support opinionated template based code-generation and is a part of `modeltopia`. Uml4net provides a number of libraries that are described in the following sections.

## uml4net

The core library that contains all the class definitions as they appear in the UML 2.5.1 specification. Together with uml4net.xmi it provides the capability to read and write UML models and make them available as an in-memory object graph. The derived properties of the metamodel are implemented, and the owner ends of composite associations are kept in sync with the containment.

## uml4net.Extensions

The **uml4net.Extensions** library provides extensions methods to the uml4net library to support code generation. This library is part of the uml4net ecosystem.

## uml4net.xmi

The **uml4net.xmi** library provides an XMI reader implementation to read UML XMI model files and an XMI writer implementation to write UML models to XMI:

- **Reading**: references to other documents are resolved, also across documents found on disk or through path maps; stereotype applications are resolved against their profile and their tagged values are typed; content uml4net does not model, such as UML Diagram Interchange, is captured. In strict mode (the default) a document that is not valid XMI 2.5.1 is rejected with an exception that names the element, property and line position; otherwise the problem is logged and reading continues.
- **Writing**: a model is written as it was read, including its documentation, MOF tags, stereotype applications and captured content, so that a document survives a read-write cycle. A selected `Package` can be written as well, where references to elements outside the selected package are either written as `href` references to the original document or the containing root packages are included in the written document, resulting in a self-contained XMI file. The writer can also write Canonical XMI (XMI 2.5.1 Annex B).

> To learn more about how to read and write a UML model, read about it [here](https://github.com/STARIONGROUP/uml4net/wiki/uml4net.xmi.project)

## uml4net.xmi.Extensions.EnterpriseArchitect

The **uml4net.xmi.Extensions.EnterpriseArchitect** library is a specific XMI Reader extension to support Enterprise Architect XMI reading.

## uml4net.HandleBars

The **uml4net.HandleBars** library provides [HandleBars](https://github.com/Handlebars-Net/Handlebars.Net) helpers to support code generation. This library is part of the uml4net ecosystem.

## uml4net.Comparison

The **uml4net.Comparison** library compares two UML models on their content and reports what was added, removed, renamed, moved, changed and reordered. Elements are matched on `xmi:id`, on qualified name and on their role in their owner, so that two models are equal when they differ only in their identifiers, the order of elements, the exporting tool or the way in which they are serialized. See [Comparing two UML models](#comparing-two-uml-models).

## uml4net.Reporting

The **uml4net.Reporting** library contains reporting generators. It can also generate a Markdown or HTML report of the changes between two UML models. This library is part of the uml4net ecosystem.

## uml4net.Tools

The **uml4net.Tools** commandline application is used to generate reports on the content of the UML model, and on the changes between two UML models. Find the documentation [here](https://github.com/STARIONGROUP/uml4net/wiki/uml4net.Tools).

It is available as a dotnet tool on NuGet and as a self-contained Windows executable (`uml4net.Tools.exe`) attached to each [GitHub release](https://github.com/STARIONGROUP/uml4net/releases). The executable comes with a signed build provenance attestation, see [Build Provenance](#build-provenance-artifact-attestation).

# Code Quality

[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_uml4net&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_uml4net)
[![Code Smells](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_uml4net&metric=code_smells)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_uml4net)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_uml4net&metric=coverage)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_uml4net)
[![Duplicated Lines (%)](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_uml4net&metric=duplicated_lines_density)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_uml4net)
[![Lines of Code](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_uml4net&metric=ncloc)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_uml4net)
[![Maintainability Rating](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_uml4net&metric=sqale_rating)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_uml4net)
[![Reliability Rating](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_uml4net&metric=reliability_rating)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_uml4net)
[![Security Rating](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_uml4net&metric=security_rating)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_uml4net)
[![Technical Debt](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_uml4net&metric=sqale_index)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_uml4net)
[![Vulnerabilities](https://sonarcloud.io/api/project_badges/measure?project=STARIONGROUP_uml4net&metric=vulnerabilities)](https://sonarcloud.io/summary/new_code?id=STARIONGROUP_uml4net)

# Installation

The packages are available on Nuget at:

  - [uml4net](https://www.nuget.org/packages/uml4net): ![NuGet Version](https://img.shields.io/nuget/v/uml4net)
  - [uml4net.Extensions](https://www.nuget.org/packages/uml4net.Extensions): ![NuGet Version](https://img.shields.io/nuget/v/uml4net.Extensions)
  - [uml4net.xmi](https://www.nuget.org/packages/uml4net.xmi): ![NuGet Version](https://img.shields.io/nuget/v/uml4net.xmi)
  - [uml4net.HandleBars](https://www.nuget.org/packages/uml4net.HandleBars): ![NuGet Version](https://img.shields.io/nuget/v/uml4net.HandleBars)
  - [uml4net.Comparison](https://www.nuget.org/packages/uml4net.Comparison): ![NuGet Version](https://img.shields.io/nuget/v/uml4net.Comparison)
  - [uml4net.Reporting](https://www.nuget.org/packages/uml4net.Reporting): ![NuGet Version](https://img.shields.io/nuget/v/uml4net.Reporting)
  - [uml4net.Tools](https://www.nuget.org/packages/uml4net.Tools): ![NuGet Version](https://img.shields.io/nuget/v/uml4net.Tools)
  - [uml4net.xmi.Extensions.EnterpriseArchitect](https://www.nuget.org/packages/uml4net.xmi.Extensions.EnterpriseArchitect): ![NuGet Version](https://img.shields.io/nuget/v/uml4net.xmi.Extensions.EnterpriseArchitect)

# Reading a UML model

Reading a UML model is straightforward and is done using an `IXmiReader`. An instance of `IXmiReader` is created using the `XmiReaderBuilder`. Once the reader is available, point it to a UML model you want to read and you're off to the races:

```
var reader = XmiReaderBuilder.Create()
    .Build();

var xmiReaderResult = reader.Read("path-to-your-model");

var rootPackage = xmiReaderResult.QueryRoot("<xmi:id-of-the-root-package-you-are-interested-in>");

```

The `IXmiReader` can be configured with an `IXmiReaderSettings`, read more about reading an XMI document [here](https://github.com/STARIONGROUP/uml4net/wiki/uml4net.xmi.project)

The `IXmiReader` is able to read and process **StereoTypes** as they are applied to UML model elements. Read more about that [here](https://github.com/STARIONGROUP/uml4net/wiki/ProfilesAndStereoTypes)

# Writing a UML model

A UML model is written using an `IXmiWriter`, which is created using the `XmiWriterBuilder`. Writing the top-level elements of the document that was read, together with its `XmiRoot`, writes the whole document back:

```
var writer = XmiWriterBuilder.Create()
    .Build();

writer.Write(xmiReaderResult.DocumentRootElements, "path-to-the-written-model", xmiReaderResult.XmiRoot);
```

The `IXmiWriter` can be configured with an `IXmiWriterSettings`, for example to write Canonical XMI; read more about writing an XMI document [here](https://github.com/STARIONGROUP/uml4net/wiki/uml4net.xmi.project)

# Comparing two UML models

Two UML models are compared on their content using an `IUmlComparer`, which is created using the `UmlComparerBuilder`:

```
using var comparer = UmlComparerBuilder.Create()
    .UsingSettings(x => x.IncludeDocumentation = false)
    .Build();

var result = comparer.Compare(oldResult.RootElements.OfType<IElement>(), newResult.RootElements.OfType<IElement>());

foreach (var change in result.Changes)
{
    Console.WriteLine($"{change.Kind} {change.Element.XmiId} {change.PropertyName}");
}
```

Each change holds the uml4net objects of the old and the new model. References that cannot be resolved, and can therefore not be compared, are listed apart. The `compare` command of **uml4net.Tools** reads two model files and writes the changes to a Markdown or HTML report:

```
uml4nettools compare --old-model old.xmi --new-model new.xmi --output-report changes.html
```

# Design Decisions

Some choices in uml4net are deliberate and can look surprising at first, such as single-valued composite properties exposed as `IContainerList<T>`, `UnlimitedNatural` values as `string`, or the order in which the writer writes the properties. They are recorded, with their reasons, in [design-decisions.md](design-decisions.md).

# Build Status

GitHub actions are used to build and test the uml4net libraries

Branch | Build Status
------- | :------------
Master | ![Build Status](https://github.com/STARIONGROUP/uml4net/actions/workflows/CodeQuality.yml/badge.svg?branch=master)
Development | ![Build Status](https://github.com/STARIONGROUP/uml4net/actions/workflows/CodeQuality.yml/badge.svg?branch=development)

# UML Documentation

The Object Management Group (OMG) is an international technology standards consortium. It was founded in 1989 with the goal of creating and maintaining vendor-neutral, interoperable, and portable standards for distributed computing. UML is one of the standards provided by OMG at http://www.omg.org/spec/UML/

# Software Bill of Materials (SBOM)

As part of our commitment to security and transparency, this project includes a Software Bill of Materials (SBOM) in the associated NuGet packages. The SBOM provides a detailed inventory of the components and dependencies included in the package, allowing you to track and verify the software components, their licenses, and versions.

**Why SBOM?**

- **Improved Transparency**: Gain insight into the open-source and third-party components included in this package.
- **Security Assurance**: By providing an SBOM, we enable users to more easily track vulnerabilities associated with the included components.
- **Compliance**: SBOMs help ensure compliance with licensing requirements and make it easier to audit the project's dependencies.

You can find the SBOM in the NuGet package itself (`_manifest/spdx_2.2/manifest.spdx.json`, SPDX), which is automatically generated and embedded during the build process.

Starting with the release after 9.4.0, each [GitHub release](https://github.com/STARIONGROUP/uml4net/releases) also has a CycloneDX SBOM of all packages (`uml4net.<version>.cdx.json`), the packages themselves, and a signed attestation binding every `.nupkg` to that SBOM (see below).

# Build Provenance (Artifact Attestation)

Starting with release 9.3.0, the self-contained `uml4net.Tools.exe` attached to each [GitHub release](https://github.com/STARIONGROUP/uml4net/releases) comes with a signed [SLSA build provenance](https://slsa.dev/spec/v1.0/provenance) attestation. The attestation proves that the executable you downloaded was built by the [release workflow](https://github.com/STARIONGROUP/uml4net/actions/workflows/nuget-release.yml) of this repository from the tagged commit, and that it hasn't been modified since. It is signed through [Sigstore](https://www.sigstore.dev/) and stored with this repository's [attestations](https://github.com/STARIONGROUP/uml4net/attestations).

Verify a downloaded executable with the [GitHub CLI](https://cli.github.com/):

```
gh attestation verify uml4net.Tools.exe --repo STARIONGROUP/uml4net
```

The command fails if the file doesn't match an attestation created by this repository. The SHA256 of the executable is also listed in the release notes.

The NuGet packages attached to a GitHub release (from the release after 9.4.0) have a signed SBOM attestation, binding each package to the CycloneDX SBOM of the release:

```
gh attestation verify uml4net.xmi.x.y.z.nupkg --repo STARIONGROUP/uml4net --predicate-type https://cyclonedx.org/bom
```

nuget.org adds its own repository signature to every package it receives, which changes the file, so verify the `.nupkg` attached to the GitHub release; the integrity of a package downloaded from nuget.org is covered by that NuGet signature. The packages are built deterministically with [Source Link](https://github.com/dotnet/sourcelink), so the sources in the debug symbols map to the exact commit on GitHub.

See [SECURITY.md](SECURITY.md) for how to report a vulnerability.

# License

The uml4net libraries are provided to the community under the Apache License 2.0.

# Contributions

Contributions to the code-base are welcome. However, before we can accept your contributions we ask any contributor to sign the Contributor License Agreement (CLA) and send this digitally signed to s.gerene@stariongroup.eu. You can find the CLA's in the CLA folder.

[Contribution guidelines for this project](.github/CONTRIBUTING.md)