# Codebase Concerns

**Analysis Date:** 2026-08-28

## Tech Debt

**Unimplemented collection-change cases:**
- Issue: `BindCollections` throws for `NotifyCollectionChangedAction.Move` and `Replace`, so a bound source collection cannot safely reorder or replace entries.
- Files: `src/AvalonStudio.Shell.Extensibility/MVVM/ObservableCollectionExtensions.cs:33`
- Impact: UI code using this helper fails at runtime when a source collection performs either standard `ObservableCollection<T>` operation.
- Fix approach: Implement move and replace propagation, retain the event subscription in a disposable return value, and add tests covering add, move, replace, remove, reset, and disposal.

**Disabled persistence features:**
- Issue: layout serialization is entirely commented out and `MenuSettingsService` always constructs new settings instead of reading its declared JSON file.
- Files: `src/AvalonStudio.Shell/ShellViewModel.cs:147`, `src/AvalonStudio.Shell/ShellViewModel.cs:183`, `src/AvalonStudio.Shell.Extensibility/Menus/Settings/MenuSettingsService.cs:34`
- Impact: dock layout and menu customizations do not survive an application restart, although save APIs and settings locations imply that they do.
- Fix approach: restore load/save paths with schema/version handling, validate deserialized data, and exercise restart persistence in integration tests.

**Global service locators and mutable process state:**
- Issue: composition, shell access, settings, themes, platform configuration, and extension discovery depend on static mutable state.
- Files: `src/AvalonStudio.Shell.Extensibility/IoC.cs:10`, `src/AvalonStudio.Shell/ShellViewModel.cs:31`, `src/AvalonStudio.Shell.Extensibility/GlobalSettings/GlobalSettings.cs:32`, `src/AvalonStudio.Shell.Extensibility/Theme/ColorTheme.cs:22`, `src/AvalonStudio.Shell.Extensibility/Platforms/Platform.cs:10`, `src/AvalonStudio.Shell/ExtensionManager.cs:16`
- Impact: startup order is implicit, tests cannot isolate application state, and multiple shell instances in one process share stale configuration and extension lists.
- Fix approach: pass dependencies through constructors, expose a scoped application host, and inject file-system/platform abstractions into services that currently reach static state.

**Synchronous, unguarded settings I/O:**
- Issue: settings load occurs in the static `Settings` initializer and all settings save operations truncate and rewrite the target file directly without validation, recovery, synchronization, or atomic replacement.
- Files: `src/AvalonStudio.Shell.Extensibility/GlobalSettings/GlobalSettings.cs:34`, `src/AvalonStudio.Shell.Extensibility/Utils/SerializedObject.cs:80`, `src/AvalonStudio.Shell.Extensibility/Commands/Settings/CommandSettingsService.cs:25`, `src/AvalonStudio.Shell.Extensibility/Menus/Settings/MenuSettingsService.cs:45`
- Impact: corrupt or partially written JSON can prevent startup or settings access; concurrent saves can lose updates; UI-thread saves can block on slow storage.
- Fix approach: load through exception-aware validation/migration, write to a same-directory temporary file then atomically replace, serialize access, and move I/O off the UI thread.

**Unfinished Dock layout hooks:**
- Issue: the default layout factory subscribes to `VisibleDockables` and collection changes but both handlers contain no behavior; its dockable locator is also empty.
- Files: `src/AvalonStudio.Shell/Docking/DefaultLayoutFactory.cs:82`, `src/AvalonStudio.Shell/Docking/DefaultLayoutFactory.cs:91`, `src/AvalonStudio.Shell/Docking/DefaultLayoutFactory.cs:137`
- Impact: Dock lifecycle behavior and restoration points are opaque, and a future persistence/restore implementation has no registered dockable factories.
- Fix approach: remove inert subscriptions or implement explicit lifecycle/persistence responsibilities with a tested registry of supported dockables.

**Incomplete platform support:**
- Issue: custom title-bar support relies on a Windows `user32.dll` class-style mutation, while macOS behavior contains an explicitly unimplemented native title-bar path.
- Files: `src/AvalonStudio.Shell/Controls/MetroWindow.cs:32`, `src/AvalonStudio.Shell/Controls/MetroWindow.cs:74`, `src/AvalonStudio.Shell/Controls/MetroWindow.cs:94`
- Impact: window chrome behavior depends on Avalonia template internals and platform-specific native calls, increasing regression risk across Windows, Linux, macOS, and Avalonia upgrades.
- Fix approach: isolate platform-specific window APIs behind per-platform implementations and run UI smoke tests on all supported desktop targets.

## Known Bugs

**Dock view clone operation is not functional:**
- Symptoms: calling `HomeView.Clone()` throws `NotImplementedException`.
- Files: `src/AvalonStudio.Shell/Docking/Views/HomeView.cs:10`
- Trigger: any Dock operation that requests cloning of the `HomeView` dockable.
- Workaround: avoid clone-based Dock flows for `HomeView` until it returns a fully initialized dockable.

**Document removal assumes an existing view mapping:**
- Symptoms: `RemoveDocument` indexes `_documentViews[document]` without checking for a mapping.
- Files: `src/AvalonStudio.Shell/ShellViewModel.cs:293`
- Trigger: remove a document that was not added successfully, was removed twice, or has a view-map inconsistency.
- Workaround: callers must only remove a document once after a successful `AddDocument`.

**Command gesture access has an initialization-order failure:**
- Symptoms: `GetGesture` dereferences `_keyGestures` before `GetKeyGesture` initializes it.
- Files: `src/AvalonStudio.Shell.Extensibility/Commands/CommandService.cs:45`, `src/AvalonStudio.Shell.Extensibility/Commands/CommandService.cs:55`
- Trigger: an extension asks for a command gesture before shell initialization calls `GetKeyGesture`.
- Workaround: initialize command gestures before calling `GetGesture`.

**Menu and command registration reject duplicate metadata at runtime:**
- Symptoms: immutable-dictionary builders use `Add`, which throws on duplicate command names; command activation also parses stored gesture strings without validation.
- Files: `src/AvalonStudio.Shell.Extensibility/Commands/CommandService.cs:104`, `src/AvalonStudio.Shell.Extensibility/Commands/CommandService.cs:117`, `src/AvalonStudio.Shell/ShellViewModel.cs:126`
- Trigger: installed extensions export duplicate command metadata names or a persisted command setting has an invalid key-gesture string.
- Workaround: maintain globally unique command names and repair the settings file before startup.

**Declared `temporary` document behavior is ignored:**
- Symptoms: `AddDocument` accepts `temporary` but never reads it.
- Files: `src/AvalonStudio.Shell/ShellViewModel.cs:272`
- Trigger: callers supply `temporary: true` expecting preview/temporary-tab behavior.
- Workaround: do not rely on the parameter; model temporary state in the document implementation until the shell implements the lifecycle.

## Security Considerations

**Extension manifests can select arbitrary load paths:**
- Risk: a discovered extension manifest converts asset values to absolute paths without ensuring they remain under its extension directory, then MEF loads every declared component with `Assembly.LoadFrom`.
- Files: `src/AvalonStudio.Shell/ExtensionManifest.cs:54`, `src/AvalonStudio.Shell.Extensibility/ExtensionManifestExtensions.cs:9`, `src/AvalonStudio.Shell/CompositionRoot.cs:37`, `src/AvalonStudio.Shell.Extensibility/Platforms/Platform.cs:56`
- Current mitigation: extension folders are discovered only under `Extensions` beside the entry assembly, and individual load exceptions are caught.
- Recommendations: establish a trusted-extension policy; reject rooted and escaping paths after canonicalization; restrict loads to an allowed directory; verify publisher/signature or hashes before executing extension assemblies; log failures through the application logger rather than only standard output.

**Package merger accepts unbounded archive input:**
- Risk: package bytes, every ZIP entry, and parsed XML are loaded into memory without entry-count, compressed-size, decompressed-size, or XML-complexity limits.
- Files: `Numerge/Numerge/LoadedPackage.cs:26`, `Numerge/Numerge/LoadedPackage.cs:50`, `Numerge/Numerge/LoadedPackage.cs:209`, `Numerge/Numerge/NugetPackageMerger.cs:26`
- Current mitigation: `NugetPackageMerger` reports only `MergeAbortedException` failures.
- Recommendations: preflight archive metadata, enforce configurable size/count/expansion limits, stream entries where possible, reject malformed package layouts, and convert expected ZIP/XML/I/O failures into reported merge errors.

**Deserialization consumes user-writable files without containment or recovery controls:**
- Risk: global, command, menu, and extension configuration files are read directly from filesystem locations and malformed input is allowed to escape the loading paths.
- Files: `src/AvalonStudio.Shell.Extensibility/GlobalSettings/GlobalSettings.cs:43`, `src/AvalonStudio.Shell.Extensibility/Commands/Settings/CommandSettingsService.cs:28`, `src/AvalonStudio.Shell/ExtensionManifest.cs:40`, `src/AvalonStudio.Shell.Extensibility/Utils/SerializedObject.cs:93`
- Current mitigation: default JSON settings omit null/default values and extension loading skips manifests that throw.
- Recommendations: treat persisted files as untrusted input, validate schema and maximum size, catch parse failures at every public load boundary, and back up/quarantine invalid settings instead of failing startup silently or globally.

## Performance Bottlenecks

**Unbounded in-memory package merge:**
- Problem: every `.nupkg` or `.snupkg` in the input directory is loaded as a full byte array, then every archive entry is copied into another byte array before merging.
- Files: `Numerge/Numerge/NugetPackageMerger.cs:26`, `Numerge/Numerge/LoadedPackage.cs:29`, `Numerge/Numerge/LoadedPackage.cs:34`
- Cause: the merge model uses `Dictionary<string, byte[]>` for all package content and keeps all packages resident until output writing completes.
- Improvement path: use temporary streams/files for large entries, process one merge group at a time, retain only metadata and selected binaries in memory, and impose package size limits.

**Forced full garbage collection after each document removal:**
- Problem: document removal forces a process-wide `GC.Collect()`.
- Files: `src/AvalonStudio.Shell/ShellViewModel.cs:293`, `src/AvalonStudio.Shell/ShellViewModel.cs:314`
- Cause: reclamation is requested synchronously rather than allowing the runtime to schedule collection.
- Improvement path: remove the forced collection, identify retained Dock/event references with memory profiling, and dispose subscriptions or clear mappings explicitly when ownership ends.

**Asynchronous collection mutations hide ordering and completion:**
- Problem: every mutation queues work with `Dispatcher.UIThread.InvokeAsync` and returns immediately, including range operations that enumerate caller-provided sequences later.
- Files: `src/AvalonStudio.Shell.Extensibility/MVVM/BindableCollection.cs:58`, `src/AvalonStudio.Shell.Extensibility/MVVM/BindableCollection.cs:166`, `src/AvalonStudio.Shell.Extensibility/MVVM/BindableCollection.cs:191`
- Cause: dispatch operations are not awaited or exposed to callers.
- Improvement path: expose task-returning mutation APIs or dispatch synchronously when already on the UI thread; snapshot input ranges before queueing; test ordering under background producers.

## Fragile Areas

**Template-part dependent window chrome:**
- Files: `src/AvalonStudio.Shell/Controls/MetroWindow.cs:139`, `src/AvalonStudio.Shell/Controls/MetroWindow.cs:213`, `src/AvalonStudio.Shell/Controls/MetroWindowTheme.paml.cs`
- Why fragile: pointer handling dereferences many template parts without null checks, and each template application adds new event handlers without detaching previous handlers.
- Safe modification: keep all required named parts synchronized with the window theme, guard optional parts, and attach/detach handlers through explicit lifecycle methods.
- Test coverage: no repository test project covers template reapplication, pointer resize paths, or platform-specific window chrome.

**Shell/Dock state synchronization:**
- Files: `src/AvalonStudio.Shell/ShellViewModel.cs:147`, `src/AvalonStudio.Shell/ShellViewModel.cs:272`, `src/AvalonStudio.Shell/ShellViewModel.cs:323`, `src/AvalonStudio.Shell/Docking/DefaultLayoutFactory.cs:19`
- Why fragile: documents are tracked in separate lists/dictionaries and Dock collections, perspectives are mutable, and navigation relies on casts and hard-coded dock IDs such as `DocumentsPane`.
- Safe modification: make one owner responsible for document lifecycle, validate required docks at layout initialization, and update all state stores atomically through tested commands.
- Test coverage: no repository test project exercises add, select, remove, perspective switch, or missing-dock failure paths.

**NuGet package layout parser:**
- Files: `Numerge/Numerge/LoadedPackage.cs:40`, `Numerge/Numerge/LoadedPackage.cs:82`, `Numerge/Numerge/LoadedPackage.cs:212`, `Numerge/Numerge/LoadedPackage.cs:407`
- Why fragile: the parser assumes a `.nuspec`, `[Content_Types].xml`, grouped dependency XML, and `lib/<tfm>/<file>` paths; malformed or valid alternative package layouts result in indexing, `First`, or attribute dereference exceptions.
- Safe modification: create a package-format validation layer, support direct `<dependency>` nodes and content-type overrides, and return diagnostic errors instead of raw exceptions.
- Test coverage: no repository test project supplies package fixtures for valid, malformed, empty, multi-target, or symbol-package inputs.

## Scaling Limits

**Extension composition startup:**
- Current capacity: extension discovery scans every first-level directory and composition loads every MEF component assembly in the selected manifests during startup.
- Limit: startup time and memory grow with extension count and assembly dependency graphs; a failing component is reported only to standard output.
- Scaling path: cache validated manifests, load extensions lazily or in isolated load contexts, record structured diagnostics, and add startup telemetry around `src/AvalonStudio.Shell/ExtensionManager.cs:24` and `src/AvalonStudio.Shell/CompositionRoot.cs:31`.

**Package-merger working set:**
- Current capacity: `Numerge` retains all discovered package contents in dictionaries until the merge finishes.
- Limit: the process working set scales with the combined uncompressed size of the input packages, not just the current output package.
- Scaling path: redesign `Numerge/Numerge/NugetPackageMerger.cs:21` and `Numerge/Numerge/LoadedPackage.cs:21` around bounded streaming and temporary storage.

## Dependencies at Risk

**Dual target framework maintenance:**
- Risk: every core project targets both `net8.0` and `net10.0`, while CI installs both SDKs and the build configuration has no test stage.
- Impact: incompatible dependency or Avalonia behavior can enter one target without automated runtime coverage.
- Migration plan: retain both targets only with a target-matrix test/build stage; otherwise define a supported LTS target policy in `src/AvalonStudio.Shell/AvalonStudio.Shell.csproj`, `src/AvalonStudio.Shell.Extensibility/AvalonStudio.Shell.Extensibility.csproj`, and `azure-pipelines.yml`.

**NuGet v2 package source:**
- Risk: restore configuration points to the NuGet v2 endpoint.
- Impact: package restore remains dependent on the legacy protocol endpoint and lacks a repository-level locked-mode policy.
- Migration plan: move to the v3 service index and add lock files or a centrally enforced restore policy in `src/nuget.config` and the project build configuration.

## Missing Critical Features

**Extension lifecycle isolation and diagnostics:**
- Problem: extension discovery swallows manifest errors and extension component load failures only write to standard output; loaded extensions execute inside the host process with no version compatibility or trust checks.
- Blocks: reliable support triage, safe third-party extension distribution, and predictable recovery from extension faults.
- Files: `src/AvalonStudio.Shell/ExtensionManager.cs:20`, `src/AvalonStudio.Shell/CompositionRoot.cs:31`, `src/AvalonStudio.Shell.Extensibility/Utils/AppDomain.cs:18`

**Package merger format compatibility layer:**
- Problem: the merger implements only narrow `netstandard2.0` fallback handling and preserves only simplified content-type/dependency structures.
- Blocks: dependable merging of modern multi-target NuGet packages and clear compatibility diagnostics.
- Files: `Numerge/Numerge/LoadedPackage.cs:95`, `Numerge/Numerge/LoadedPackage.cs:125`, `Numerge/Numerge/LoadedPackage.cs:403`

## Test Coverage Gaps

**Repository-wide automated tests:**
- What's not tested: no committed test project, test source files, or test-runner package references cover the shell, extensibility library, utilities, or `Numerge`.
- Files: `src/AvalonStudio.Shell.sln`, `src/AvalonStudio.Shell/AvalonStudio.Shell.csproj`, `Numerge/Numerge.sln`, `azure-pipelines.yml`
- Risk: regressions in desktop behavior, settings migrations, extension loading, and NuGet package output are detected only through manual builds or consumers.
- Priority: High.

**Persistence and malformed-input recovery:**
- What's not tested: corrupted JSON, concurrent writes, partial writes, invalid key gestures, invalid extension manifests, malformed ZIP/XML, and unsupported package layouts.
- Files: `src/AvalonStudio.Shell.Extensibility/Utils/SerializedObject.cs`, `src/AvalonStudio.Shell.Extensibility/GlobalSettings/GlobalSettings.cs`, `src/AvalonStudio.Shell/ExtensionManifest.cs`, `Numerge/Numerge/LoadedPackage.cs`
- Risk: startup and package processing can fail with unhandled exceptions or silently discard diagnostics.
- Priority: High.

**Cross-platform desktop behavior:**
- What's not tested: title-bar template resolution, resize/move gestures, Windows native-handle behavior, macOS decoration behavior, and Linux shell startup.
- Files: `src/AvalonStudio.Shell/Controls/MetroWindow.cs`, `src/AvalonStudio.Shell/Shell.cs`, `azure-pipelines.yml`
- Risk: platform-specific regressions can ship because CI runs only `windows-latest`.
- Priority: High.

---

*Concerns audit: 2026-08-28*
