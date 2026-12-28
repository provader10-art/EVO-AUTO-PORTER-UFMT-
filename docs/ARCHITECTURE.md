# EVO AUTO PORTER Architecture

## Projects
- EVO.AutoPorter.App: WPF presentation layer.
- EVO.AutoPorter.Core: domain models and processing contracts.
- EVO.AutoPorter.Infrastructure: SQLite persistence, version registry, logging and local storage integrations.
- Existing UFMT and UAssetAPI projects: retained legacy processing implementation and third-party asset parsing code.

## Boundaries
UI code must not parse Unreal packages or perform conversion directly. Engines consume Core contracts. Version adapters own target-specific serialization, asset layout, registry and packaging capabilities. A capability must not be inferred from a chapter label or engine version alone.

## Safety and integrity
All source files are treated as read-only. Processing uses isolated staging directories. Exports require a manifest and validation report. A package extension is never considered proof of package validity.

## Compatibility status
FullyTested requires recorded automated and in-game integration evidence for the exact target profile. Experimental and UnknownVersion are the defaults for unverified targets.