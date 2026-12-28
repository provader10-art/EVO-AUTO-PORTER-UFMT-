# EVO AUTO PORTER — Development Status

Developer: TONZENITH
Organization: EVOSERVICES
Current branch: evo/phase-1-foundation

## Repository assessment
The repository began as a WinUI 3 / .NET 8 UFMT fork. Existing functionality includes outfit, pickaxe and emote asset generation, Blender conversion scripts, Unreal Engine automation, AssetRegistry generation, a Pak bundler, version-specific raw asset data, and the UAssetAPI source project.

## Migration strategy
The original UFMT implementation is retained unchanged. The EVO application is being introduced as a separate WPF solution so legacy workflows remain available while the new modular architecture is built and validated.

## Current milestone
Phase 1 foundation:
- [x] Repository inspected
- [x] Separate development branch created
- [x] New .NET 8 WPF solution scaffolded
- [x] Core domain models and adapter contracts added
- [x] Version registry added
- [x] SQLite asset-library persistence added
- [x] Structured file logging configured
- [x] EVO navigation shell added
- [ ] Build and runtime verification
- [ ] Asset folder import/indexing workflow
- [ ] Automated tests

## Compatibility policy
No real Fortnite/OGFN version is marked supported or fully tested by this foundation. A profile declaration is not a compatibility test. Asset conversion and PAK output remain disabled until target-specific integrations and validation exist.

## Next milestone
Implement asset-folder indexing, dependency scanning contracts, and unit/integration tests. Then add verified target adapters and connect retained UFMT processing components through explicit integration boundaries.