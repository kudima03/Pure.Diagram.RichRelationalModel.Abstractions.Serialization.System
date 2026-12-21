# Pure.Diagram.RichRelationalModel.Abstractions.Serialization.System

`System.Text.Json` converters for the **Pure.Diagram** rich relational model abstractions.

[![.NET build & test](https://github.com/kudima03/Pure.Diagram.RichRelationalModel.Abstractions.Serialization.System/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Diagram.RichRelationalModel.Abstractions.Serialization.System/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.Diagram.RichRelationalModel.Abstractions.Serialization.System/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Diagram.RichRelationalModel.Abstractions.Serialization.System/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.Diagram.RichRelationalModel.Abstractions.Serialization.System)](https://www.nuget.org/packages/Pure.Diagram.RichRelationalModel.Abstractions.Serialization.System)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

`Pure.Diagram.RichRelationalModel.Abstractions.Serialization.System` provides `System.Text.Json` converters that enable serialization and deserialization of the `IDiagram*RichRelationalModel` interfaces defined in [`Pure.Diagram.RichRelationalModel.Abstractions`](https://github.com/kudima03/Pure.Diagram.RichRelationalModel.Abstractions). Each converter maps between JSON and the corresponding interface by using an internal record type that implements the interface.

## Converters

| Type | Converts |
|---|---|
| `DiagramRichRelationalModelConverter` | `IDiagramRichRelationalModel` |
| `DiagramTypeRichRelationalModelConverter` | `IDiagramTypeRichRelationalModel` |
| `DiagramSeriesRichRelationalModelConverter` | `IDiagramSeriesRichRelationalModel` |
| `DiagramRichRelationalModelAbstractionsConverters` | `IEnumerable<JsonConverter>` containing all three converters above |

`DiagramRichRelationalModelConverter` also writes a diagram whose `Type` is a plain `IDiagramType` (for example `PieDiagramType` from `Pure.Diagram.Model`): the type is written as a rich one whose `Id` is the diagram's `TypeId`, and it is read back as an `IDiagramTypeRichRelationalModel`. Every series must be an `IDiagramSeriesRichRelationalModel`, because a plain `IDiagramSeries` has no `Id`; writing one throws a `JsonException`.

## Dependencies

- [`Pure.Diagram.RichRelationalModel.Abstractions`](https://github.com/kudima03/Pure.Diagram.RichRelationalModel.Abstractions) — composite `IDiagram*RichRelationalModel` interfaces
