# EVO AUTO PORTER — Development Status

Developer: TONZENITH
Organization: EVOSERVICES
Current branch: evo/phase-1-foundation

## Repository assessment
The repository began as a WinUI 3 / .NET 8 UFMT fork. Existing functionality includes outfit, pickaxe and emote asset generation, Blender conversion scripts, Unreal Engine automation, AssetRegistry generation, a Pak bundler, version-specific raw asset data, and the UAssetAPI source project.

## Migration strategy
The original UFMT implementation is retained unchanged. The EVO application is being introduced as a separate WPF solution so legacy workflows remain available while the new modular architecture is built and validated.

## Current milestone — Phase 1
- [x] Repository inspected
- [x] Separate development branch created
- [x] New .NET 8 WPF solution scaffolded
- [x] Core domain models and adapter contracts added
- [x] Version registry added
- [x] SQLite asset-library persistence added
- [x] Structured file logging configured
- [x] EVO navigation shell added
- [x] Local asset-folder indexing service implemented
- [x] Asset Library folder-import UI connected to SQLite
- [x] Windows .NET 8 build workflow added
- [ ] Build and runtime verification
- [ ] Automated unit and integration tests
- [ ] Duplicate detection and richer asset metadata

## Compatibility policy
No real Fortnite/OGFN version is marked supported or fully tested by this foundation. A profile declaration is not a compatibility test. Asset conversion and PAK output remain disabled until target-specific integrations and validation exist.

## Known limitations
- The asset indexer catalogs supported file-bearing directories; it does not parse Unreal package internals or prove an asset is convertible.
- Version profiles currently contain only an Unknown / Custom placeholder.
- Cosmetic, emote, pickaxe, map conversion, and PAK creation have not been migrated into the new EVO pipeline.
- Build and runtime verification must be completed by the Windows CI runner or a local Windows development environment.

## Next milestone
Add duplicate-aware indexing, file-level dependency scanning, and automated tests. Then create explicit adapter capabilities and integrate verified portions of the retained UFMT processing components.
