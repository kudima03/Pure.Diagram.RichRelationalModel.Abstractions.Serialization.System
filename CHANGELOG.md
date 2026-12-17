# Changelog

All notable changes to Pure.Diagram.RichRelationalModel.Abstractions.Serialization.System
are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.2.0.0] — 2026-12-17

### Changed

- **Breaking:** `DiagramSeriesRichRelationalModelConverter` now reads and writes a
  `Color` property (a `#RRGGBB` hex string) right after `Source`, matching the new
  `IString Color` member on `IDiagramSeriesRichRelationalModel`. Series nested in
  `DiagramRichRelationalModelConverter` output carry `Color` too.
- Updated the `Pure.Diagram.RichRelationalModel.Abstractions` dependency to
  `0.1.0-preview.2.0.0`.

## [0.1.0-preview.1.1.0] — 2026-11-11

### Added

- `net11.0` target framework (all existing targets kept).

### Changed

- Updated the `Pure.Diagram.RichRelationalModel.Abstractions` dependency to
  `0.1.0-preview.1.1.0`.

## [0.1.0-preview.1.0.1] — 2026-06-07

- Maintenance release: dependency and build updates.

## [0.1.0-preview.1.0.0] — 2026-04-20

### Changed

- **Breaking:** `SeriesRichRelationalModelConverter` renamed to
  `DiagramSeriesRichRelationalModelConverter`, matching the
  `ISeriesRichRelationalModel` → `IDiagramSeriesRichRelationalModel` rename in
  `Pure.Diagram.RichRelationalModel.Abstractions` `0.1.0-preview.1.0.0`.
- Updated the `Pure.Diagram.RichRelationalModel.Abstractions`,
  `Pure.Diagram.RichRelationalModel`, and
  `Pure.Diagram.RichRelationalModel.HashCodes` dependencies to
  `0.1.0-preview.1.0.0`.

## [0.1.0-preview.0.1.0] — 2026-04-02

### Added

Initial release. `System.Text.Json` converters for the
`Pure.Diagram.RichRelationalModel.Abstractions` types:

- **`DiagramTypeRichRelationalModelConverter`** — converts
  `IDiagramTypeRichRelationalModel`.
- **`SeriesRichRelationalModelConverter`** — converts
  `ISeriesRichRelationalModel`.
- **`DiagramRichRelationalModelConverter`** — converts
  `IDiagramRichRelationalModel`, including its nested `Type` and `Series`.
- **`DiagramRichRelationalModelAbstractionsConverters`** — an
  `IEnumerable<JsonConverter>` bundling all three converters above for
  registration with `JsonSerializerOptions`.
