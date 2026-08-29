<!-- refreshed: 2026-08-28 -->
# Architecture

**Analysis Date:** 2026-08-28

## System Overview

```text
┌─────────────────────────────────────────────────────────────────────────┐
│ Host application: `src/ShellExampleApp`                                  │
│ `App.paml.cs` → `MainWindow.xaml` → `ShellView.paml`                     │
├─────────────────────────┬───────────────────────────┬───────────────────┤
│ Extensibility contract  │ Shell implementation      │ Shared UI helpers │
│ `AvalonStudio.Shell.    │ `AvalonStudio.Shell`      │ `AvalonStudio.    │
│  Extensibility`         │                           │  Utils`           │
└────────────┬────────────┴──────────────┬────────────┴───────────────────┘
             │                           │
             ▼                           ▼
┌─────────────────────────────────────────────────────────────────────────┐
│ MEF composition and extensibility                                        │
│ `CompositionRoot.cs`, `ExtensionManager.cs`, external `Extensions/`     │
└──────────────────────────────┬──────────────────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────────────────┐
│ Avalonia / ReactiveUI / Dock.Avalonia runtime and user settings          │
│ Application resources, Dock layout, `${BaseDirectory}/Settings/*.json`   │
└─────────────────────────────────────────────────────────────────────────┘
```

## Component Responsibilities

| Component | Responsibility | File |
|-----------|----------------|------|
| Desktop host | Creates the Avalonia application and supplies the main window/sample features. | `src/ShellExampleApp/App.paml.cs` |
| Shell bootstrap | Sets platform paths, builds MEF composition, initializes `IoC`, initializes the singleton shell, then starts the desktop lifetime. | `src/AvalonStudio.Shell/Shell.cs` |
| Extension contracts | Defines the public interfaces, metadata attributes, MVVM bases, UI controls, and cross-plugin service contracts. | `src/AvalonStudio.Shell.Extensibility/` |
| Shell workspace | Owns documents, perspectives, docking layout, key bindings, menu/toolbar view models, and modal-dialog state. | `src/AvalonStudio.Shell/ShellViewModel.cs` |
| Composition root | Combines already-loaded assemblies with assemblies declared in extension manifests into a MEF container. | `src/AvalonStudio.Shell/CompositionRoot.cs` |
| Extension discovery | Reads manifest files from the executable-relative `Extensions` directory. | `src/AvalonStudio.Shell/ExtensionManager.cs` |
| Docking adapter | Bridges domain document/tool view models to `Dock.Model` dockables and builds the default layout. | `src/AvalonStudio.Shell/DockExtensions.cs`, `src/AvalonStudio.Shell/Docking/` |
| Menus, toolbars, commands | Materializes MEF metadata exports into ordered UI models and Avalonia key bindings. | `src/AvalonStudio.Shell.Extensibility/MainMenu/MainMenuService.cs`, `src/AvalonStudio.Shell.Extensibility/Toolbars/ToolbarService.cs`, `src/AvalonStudio.Shell.Extensibility/Commands/CommandService.cs` |

## Pattern Overview

**Overall:** plugin-oriented desktop shell using Avalonia MVVM, MEF attribute composition, ReactiveUI state, and Dock.Avalonia workspace layout.

**Key Characteristics:**

- Put reusable, plugin-facing interfaces and attributes in `src/AvalonStudio.Shell.Extensibility`; keep concrete shell behavior in `src/AvalonStudio.Shell`.
- Use `[Export]`, `[Export(typeof(...))]`, `[ImportingConstructor]`, `[ImportMany]`, and `[Shared]` for service and feature discovery rather than manually constructing integrated features.
- Model document and tool content as `IDocumentTabViewModel` and `IToolViewModel`; adapt it to Dock.Avalonia only through `DockExtensions.Dock`.
- Resolve each view model's default view by replacing `ViewModel` with `View` in its fully-qualified type name through `ViewLocator.Build`.
- Keep application-specific sample features in `src/ShellExampleApp`; that project references the shell and extensibility projects rather than being referenced by them.

## Layers

**Host application layer:**

- Purpose: starts Avalonia and selects the main window/application resources.
- Location: `src/ShellExampleApp/`.
- Contains: `App.paml.cs`, `MainWindow.xaml`, concrete document/tool view models, matching views, and sample command/menu/toolbar exports.
- Depends on: `AvalonStudio.Shell`, `AvalonStudio.Shell.Extensibility`, Avalonia desktop packages.
- Used by: end users running the `ShellExampleApp` executable.

**Shell runtime layer:**

- Purpose: orchestrates startup, MEF discovery, shell state, dock layout, shell controls, themes, and local extension-manifest parsing.
- Location: `src/AvalonStudio.Shell/`.
- Contains: `Shell.cs`, `ShellViewModel.cs`, `CompositionRoot.cs`, `Docking/`, `Controls/`, `Themes/`, and `Assets/`.
- Depends on: `AvalonStudio.Shell.Extensibility`, `AvalonStudio.Utils`, Avalonia, ReactiveUI, Dock.Avalonia, MEF.
- Used by: host applications and loaded extensions.

**Extensibility layer:**

- Purpose: provides stable contracts and base implementations for features loaded into a shell.
- Location: `src/AvalonStudio.Shell.Extensibility/`.
- Contains: `IExtension.cs`, `IoC.cs`, `Shell/IShell.cs`, `MVVM/`, `Documents/`, `Commands/`, `MainMenu/`, `Menus/`, `Toolbars/`, `Settings/`, and `Theme/`.
- Depends on: Avalonia, ReactiveUI, Dock.Avalonia, MEF, JSON serialization.
- Used by: the shell and application/third-party extensions.

**Shared presentation utility layer:**

- Purpose: supplies reusable Avalonia interaction behaviors that are not specific to the shell domain.
- Location: `src/AvalonStudio.Utils/Behaviors/`.
- Contains: focus, command, modal-window, and pointer-wheel behaviors.
- Depends on: Avalonia and Xaml.Behaviors.
- Used by: XAML in `src/AvalonStudio.Shell/` and `src/ShellExampleApp/`.

## Data Flow

### Primary startup and composition path

1. `App.Main` invokes `BuildAvaloniaApp().StartShellApp(...)` (`src/ShellExampleApp/App.paml.cs:15`).
2. `Shell.StartShellApp` configures ReactiveUI, sets `Platform.AppName`, creates platform directories, discovers manifests, builds a MEF `CompositionHost`, and calls `IoC.Initialise` (`src/AvalonStudio.Shell/Shell.cs:14`).
3. `CompositionRoot.CreateContainer` composes all loaded assemblies plus each manifest's `mefComponents` assets (`src/AvalonStudio.Shell/CompositionRoot.cs:13`).
4. The shell resolves and initializes the MEF-exported `ShellViewModel`, activates `IActivatableExtension` implementations, and converts exported command gestures into `KeyBinding` objects (`src/AvalonStudio.Shell/ShellViewModel.cs:75`).
5. Avalonia creates `MainWindow`, whose view model resolves `IShell` from `IoC`, and `MainWindow.xaml` embeds `ShellView` and `StatusBar` (`src/ShellExampleApp/MainWindowViewModel.cs:8`, `src/ShellExampleApp/MainWindow.xaml`).

### Extension discovery path

1. `Platform.Initialise` ensures executable-relative `Extensions/` and user settings directories exist (`src/AvalonStudio.Shell.Extensibility/Platforms/Platform.cs:15`).
2. `ExtensionManager` enumerates direct child directories and loads each present `extension.json` manifest (`src/AvalonStudio.Shell/ExtensionManager.cs:22`).
3. `ExtensionManifest` exposes manifest asset groups, and `GetMefComponents` selects the `mefComponents` group (`src/AvalonStudio.Shell/ExtensionManifest.cs:42`, `src/AvalonStudio.Shell.Extensibility/ExtensionManifestExtensions.cs:7`).
4. The composition root loads those assemblies and MEF makes their exported services, tools, commands, and menu items available (`src/AvalonStudio.Shell/CompositionRoot.cs:29`).

### Tool/document workspace path

1. A feature resolves `IShell` and calls `AddOrSelectDocument` or `MainPerspective.AddOrSelectTool`; the extension helpers supply reuse-by-type behavior (`src/AvalonStudio.Shell.Extensibility/Shell/IShellExtensions.cs:9`).
2. `ShellViewModel.AddDocument` wraps document models as dockables using `DockExtensions.Dock`; `AvalonStudioPerspective.AddTool` creates or reuses location-specific tool docks (`src/AvalonStudio.Shell/ShellViewModel.cs:194`, `src/AvalonStudio.Shell/AvalonStudioPerspective.cs:55`).
3. `DefaultLayoutFactory` initializes the root layout and its `DocumentsPane`; `ShellView.paml` binds that layout to `DockControl` (`src/AvalonStudio.Shell/Docking/DefaultLayoutFactory.cs:37`, `src/AvalonStudio.Shell/ShellView.paml`).
4. Dock selection propagates to `SelectedDocument` and document/tool lifecycle hooks through `ShellViewModel` and the MVVM base classes (`src/AvalonStudio.Shell/ShellViewModel.cs:166`, `src/AvalonStudio.Shell.Extensibility/Documents/GenericDocumentTabViewModel.cs:92`).

### View resolution path

1. Dock tab context is a `IDockableViewModel` (`src/AvalonStudio.Shell/DockExtensions.cs:18`).
2. `ShellExampleApp/App.paml` maps `IDockable` to `ViewModelViewHost` (`src/ShellExampleApp/App.paml`).
3. `ViewModelViewHost` calls `ViewLocator.Build(DataContext)` after its data context updates (`src/AvalonStudio.Shell.Extensibility/Controls/ViewModelViewHost.cs:68`).
4. `ViewLocator` converts a fully-qualified `*ViewModel` name to `*View`, looks in loaded assemblies, and creates a parameterless Avalonia `Control` (`src/AvalonStudio.Shell.Extensibility/MVVM/ViewLocator.cs:9`).

**State Management:**

- ReactiveUI properties (`RaiseAndSetIfChanged`, `WhenAnyValue`) back shell, document, tool, menu, and status state.
- `ShellViewModel.Instance` stores the initialized shell globally; `IoC` stores the MEF `CompositionHost` globally (`src/AvalonStudio.Shell/ShellViewModel.cs:31`, `src/AvalonStudio.Shell.Extensibility/IoC.cs:10`).
- Runtime preferences are serialized under `Platform.SettingsDirectory`; global settings are handled by `Settings`, while command and menu services expose their own settings models (`src/AvalonStudio.Shell.Extensibility/GlobalSettings/GlobalSettings.cs:25`).

## Key Abstractions

**MEF extension:**

- Purpose: a discoverable contribution to the host that may participate in pre-activation and activation.
- Examples: `src/AvalonStudio.Shell.Extensibility/IExtension.cs`, `src/ShellExampleApp/ConsoleViewModel.cs`.
- Pattern: export a type implementing `IExtension`; implement `IActivatableExtension` to add tools or perform setup during shell initialization.

**Shell service:**

- Purpose: feature-facing API for documents, perspectives, current selection, overlay, and modal dialogs.
- Examples: `src/AvalonStudio.Shell.Extensibility/Shell/IShell.cs`, `src/AvalonStudio.Shell/ShellViewModel.cs`.
- Pattern: resolve `IShell` through `IoC.Get<IShell>()`; do not instantiate `ShellViewModel` directly.

**Dockable view model:**

- Purpose: domain-level content that participates in tabbed documents or edge tool panes.
- Examples: `src/AvalonStudio.Shell.Extensibility/Documents/GenericDocumentTabViewModel.cs`, `src/AvalonStudio.Shell.Extensibility/MVVM/ToolViewModel.cs`.
- Pattern: subclass `DocumentTabViewModel` for central documents or `ToolViewModel` for an edge pane; give tools a `DefaultLocation` and pair the class with a parameterless `*View` control.

**Metadata-driven UI contribution:**

- Purpose: lets extensions declare commands and placement without the shell knowing feature types.
- Examples: `src/AvalonStudio.Shell.Extensibility/Commands/ExportCommandDefinitionAttribute.cs`, `src/AvalonStudio.Shell.Extensibility/MainMenu/ExportMainMenuItemAttribute.cs`, `src/AvalonStudio.Shell.Extensibility/Toolbars/ExportToolbarItemAttribute.cs`.
- Pattern: decorate MEF-exported members with export and ordering/group metadata; services materialize a deterministic view model.

## Entry Points

**Desktop executable:**

- Location: `src/ShellExampleApp/App.paml.cs`.
- Triggers: operating-system process launch.
- Responsibilities: configures Avalonia, invokes the reusable shell bootstrap, restores theme settings, and creates `MainWindow`.

**Reusable shell bootstrap:**

- Location: `src/AvalonStudio.Shell/Shell.cs`.
- Triggers: host application's `App.Main`.
- Responsibilities: composes extensions and starts `StartWithClassicDesktopLifetime`.

**Build and solution entry points:**

- Location: `src/AvalonStudio.Shell.sln`, `build/Build.cs`, `src/build.ps1`, and `src/build.sh`.
- Triggers: developer and CI builds.
- Responsibilities: define solution projects, Nuke build targets, and platform-specific build entry scripts.

## Architectural Constraints

- **Threading:** Avalonia runs on a desktop UI thread; the sample defers theme resource changes through `Dispatcher.UIThread.InvokeAsync` in `src/ShellExampleApp/App.paml.cs`.
- **Global state:** `IoC` retains one `CompositionHost`; `ShellViewModel.Instance` retains one initialized shell; `Platform` caches the base directory; `Settings.Instance` caches global settings (`src/AvalonStudio.Shell.Extensibility/IoC.cs`, `src/AvalonStudio.Shell/ShellViewModel.cs`, `src/AvalonStudio.Shell.Extensibility/Platforms/Platform.cs`, `src/AvalonStudio.Shell.Extensibility/GlobalSettings/GlobalSettings.cs`).
- **Assembly boundary:** dependency direction is `ShellExampleApp` → `AvalonStudio.Shell` → `AvalonStudio.Shell.Extensibility`/`AvalonStudio.Utils`; do not add references from the extensibility project to the concrete shell or app projects.
- **Circular imports:** no project-reference cycle is defined in `src/AvalonStudio.Shell.sln`; dynamic MEF loading can make runtime dependencies less explicit.
- **View naming:** dynamic view lookup requires the same namespace and a `ViewModel` → `View` name substitution plus a public parameterless `Control` constructor (`src/AvalonStudio.Shell.Extensibility/MVVM/ViewLocator.cs`).
- **Plugin location:** external manifests must be located in an immediate subdirectory of `Path.Combine(ExecutionPath, "Extensions")`, and declared assemblies must be in their manifest `mefComponents` asset group (`src/AvalonStudio.Shell.Extensibility/Platforms/Platform.cs:42`, `src/AvalonStudio.Shell/ExtensionManager.cs:25`).

## Anti-Patterns

### Direct shell construction

**What happens:** A feature creates `ShellViewModel`, a dock layout, or a menu service itself.
**Why it's wrong:** It bypasses the initialized MEF composition, shared shell document list, key bindings, and current perspective.
**Do this instead:** Export the feature and resolve `IShell` through `IoC.Get<IShell>()`, as in `src/ShellExampleApp/ConsoleViewModel.cs`.

### Manually binding a dock tab to a view

**What happens:** Feature code creates a Dock.Avalonia tab directly and separately assigns content.
**Why it's wrong:** Document/tool lifecycle hooks, selected-state synchronization, and type-based reuse stay outside shell tracking.
**Do this instead:** Create an `IDocumentTabViewModel` or `IToolViewModel` and use the `IShell`/`IPerspective` extension helpers in `src/AvalonStudio.Shell.Extensibility/Shell/IShellExtensions.cs`.

### Placing reusable plugin contracts in the shell project

**What happens:** New plugin interfaces, attributes, or generic view-model bases are added under `src/AvalonStudio.Shell/`.
**Why it's wrong:** External features would need a dependency on concrete runtime internals rather than the contract assembly.
**Do this instead:** Place public extension contracts under the relevant domain folder in `src/AvalonStudio.Shell.Extensibility/`.

## Error Handling

**Strategy:** plugin discovery and assembly loading isolate failures per extension; settings loading generally falls back to a default settings object.

**Patterns:**

- `ExtensionManager.LoadExtensions` catches malformed-manifest failures so one extension does not prevent enumeration (`src/AvalonStudio.Shell/ExtensionManager.cs:33`).
- `CompositionRoot.LoadMefComponents` catches individual assembly-load failures and writes the failure to standard output (`src/AvalonStudio.Shell/CompositionRoot.cs:39`).
- `IoC.Get<T>` returns `default` when an export is unavailable; callers must treat a missing optional export as possible (`src/AvalonStudio.Shell.Extensibility/IoC.cs:35`).
- `Settings.Load` creates and saves default global settings when a persisted file is absent or cannot deserialize (`src/AvalonStudio.Shell.Extensibility/GlobalSettings/GlobalSettings.cs:35`).

## Cross-Cutting Concerns

**Logging:** extension assembly failures use `System.Console.WriteLine` in `src/AvalonStudio.Shell/CompositionRoot.cs`; no centralized logging abstraction is present.

**Validation:** manifest JSON requires `Name`, `Version`, and `Assets` through Newtonsoft.Json `JsonProperty(Required = Required.Always)` annotations in `src/AvalonStudio.Shell/ExtensionManifest.cs`.

**Authentication:** not applicable; this is a local desktop shell with no authentication subsystem.

---

*Architecture analysis: 2026-08-28*
