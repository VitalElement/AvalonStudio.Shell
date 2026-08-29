# Codebase Structure

**Analysis Date:** 2026-08-28

## Directory Layout

```text
AvalonStudio.Shell/
├── src/                                  # Main solution and product source
│   ├── AvalonStudio.Shell.Extensibility/ # Public plugin contracts and reusable UI/MVVM APIs
│   ├── AvalonStudio.Shell/               # Concrete shell runtime, controls, docking, themes
│   ├── AvalonStudio.Utils/               # Generic Avalonia behavior helpers
│   ├── ShellExampleApp/                  # Executable sample host and sample contributions
│   ├── AvalonStudio.Shell.sln            # Visual Studio solution
│   ├── Directory.Build.props             # Source-wide compiler settings
│   └── Versions.props                    # Central package versions
├── build/                                # Nuke build project and shared build/version props
├── Numerge/                              # NuGet package merge utility used by the build
├── .nuke/                                # Nuke generated/build parameter metadata
├── azure-pipelines.yml                   # Azure Pipelines definition
└── README.md                             # Project description
```

## Directory Purposes

**`src/AvalonStudio.Shell.Extensibility/`:**

- Purpose: public API surface consumed by host applications and extension assemblies.
- Contains: interfaces, MEF export attributes/metadata, ReactiveUI MVVM bases, controls, settings helpers, menu/command/toolbar services, and platform paths.
- Key files: `src/AvalonStudio.Shell.Extensibility/IoC.cs`, `src/AvalonStudio.Shell.Extensibility/IExtension.cs`, `src/AvalonStudio.Shell.Extensibility/Shell/IShell.cs`, `src/AvalonStudio.Shell.Extensibility/MVVM/ToolViewModel.cs`.

**`src/AvalonStudio.Shell/`:**

- Purpose: concrete implementation of the reusable desktop shell.
- Contains: startup/composition code, MEF extension discovery, shell state, Avalonia XAML, custom controls, Dock.Avalonia adapters, themes, and bundled assets.
- Key files: `src/AvalonStudio.Shell/Shell.cs`, `src/AvalonStudio.Shell/CompositionRoot.cs`, `src/AvalonStudio.Shell/ShellViewModel.cs`, `src/AvalonStudio.Shell/ShellView.paml`.

**`src/AvalonStudio.Shell/Docking/`:**

- Purpose: creates and maintains the Dock.Avalonia layout used by the shell workspace.
- Contains: the default factory, custom document/tool dock types, and Dock sample views.
- Key files: `src/AvalonStudio.Shell/Docking/DefaultLayoutFactory.cs`, `src/AvalonStudio.Shell/Docking/AvalonStudioDocumentDock.cs`, `src/AvalonStudio.Shell/Docking/AvalonStudioToolDock.cs`.

**`src/AvalonStudio.Shell/Controls/`:**

- Purpose: concrete shell controls and their matching XAML/PAML styles and code-behind.
- Contains: `MetroWindow`, `ModalDialog`, `StatusBar`, and `ToolBar` implementations.
- Key files: `src/AvalonStudio.Shell/Controls/MetroWindow.cs`, `src/AvalonStudio.Shell/Controls/MetroWindow.paml`, `src/AvalonStudio.Shell/Controls/StatusBarViewModel.cs`.

**`src/AvalonStudio.Shell.Extensibility/Commands/`, `MainMenu/`, `Menus/`, and `Toolbars/`:**

- Purpose: define metadata attributes and build UI models from MEF-imported feature exports.
- Contains: export attributes, metadata containers, item models, services, and settings types.
- Key files: `src/AvalonStudio.Shell.Extensibility/Commands/CommandService.cs`, `src/AvalonStudio.Shell.Extensibility/MainMenu/MainMenuService.cs`, `src/AvalonStudio.Shell.Extensibility/Toolbars/ToolbarService.cs`.

**`src/AvalonStudio.Shell.Extensibility/MVVM/` and `Documents/`:**

- Purpose: define feature-facing bases for reactive view models, dockable tools, documents, and conventional view lookup.
- Contains: `ViewModel<T>`, `ToolViewModel`, `DocumentTabViewModel<T>`, location enum, collection helpers, and `ViewLocator`.
- Key files: `src/AvalonStudio.Shell.Extensibility/MVVM/GenericViewModel.cs`, `src/AvalonStudio.Shell.Extensibility/MVVM/ViewLocator.cs`, `src/AvalonStudio.Shell.Extensibility/Documents/GenericDocumentTabViewModel.cs`.

**`src/AvalonStudio.Utils/Behaviors/`:**

- Purpose: generic declarative XAML interaction behavior collection.
- Contains: focus, command, modal-window, and pointer-wheel behaviors.
- Key files: `src/AvalonStudio.Utils/Behaviors/OpenCloseWindowBehavior.cs`, `src/AvalonStudio.Utils/Behaviors/CommandBasedBehavior.cs`.

**`src/ShellExampleApp/`:**

- Purpose: executable reference host demonstrating shell bootstrap and feature contribution.
- Contains: `App`, `MainWindow`, paired view/view-model classes, sample settings, sample commands, main-menu items, and toolbar exports.
- Key files: `src/ShellExampleApp/App.paml.cs`, `src/ShellExampleApp/MainWindow.xaml`, `src/ShellExampleApp/ConsoleViewModel.cs`, `src/ShellExampleApp/Commands/ThemeCommands.cs`.

**`build/`:**

- Purpose: Nuke build orchestration, package/version metadata, and CI helpers.
- Contains: C# build targets, shared version props, and build project files.
- Key files: `build/Build.cs`, `build/BuildParameters.cs`, `build/SharedVersion.props`, `build/_build.csproj`.

**`Numerge/`:**

- Purpose: separate NuGet package-merging utility included in the solution.
- Contains: merger library and console project.
- Key files: `Numerge/Numerge/NugetPackageMerger.cs`, `Numerge/Numerge.Console/Program.cs`.

## Key File Locations

**Entry Points:**

- `src/ShellExampleApp/App.paml.cs`: executable `Main`, Avalonia builder, and sample application initialization.
- `src/AvalonStudio.Shell/Shell.cs`: reusable `StartShellApp` extension method for host applications.
- `src/AvalonStudio.Shell.sln`: groups the product, build, and Numerge projects.
- `build/Build.cs`: Nuke build target definition.

**Configuration:**

- `src/Directory.Build.props`: source-wide language and Avalonia build properties.
- `src/Versions.props`: centrally pinned package versions.
- `src/Directory.Build.targets`: source-wide MSBuild targets.
- `src/Packages.targets`: package-related build imports.
- `azure-pipelines.yml`: CI pipeline definition.
- `src/AvalonStudio.Shell/app.config`: legacy assembly binding redirects distributed with the shell project.

**Core Logic:**

- `src/AvalonStudio.Shell/CompositionRoot.cs`: MEF composition and external extension assembly loading.
- `src/AvalonStudio.Shell/ShellViewModel.cs`: document/perspective state, layout initialization, command bindings, and feature activation.
- `src/AvalonStudio.Shell/AvalonStudioPerspective.cs`: tool dock creation and selected-tool behavior.
- `src/AvalonStudio.Shell/DockExtensions.cs`: model-to-dockable adapter.
- `src/AvalonStudio.Shell.Extensibility/IoC.cs`: global MEF resolution facade.

**Testing:**

- Not detected: no dedicated test project or `*.test.*` / `*.spec.*` files are present under `src/`.

## Naming Conventions

**Files:**

- Use PascalCase file names matching their primary C# type: `ShellViewModel.cs`, `CommandService.cs`, and `DefaultLayoutFactory.cs`.
- Pair Avalonia views with code-behind using the same basename: `MainWindow.xaml` with `MainWindow.xaml.cs`, `StatusBar.paml` with `StatusBar.paml.cs`.
- Use `*ViewModel.cs` for view-state classes and a matching `*View.xaml` or `*View.paml` control so `ViewLocator` can discover it: `src/ShellExampleApp/ConsoleViewModel.cs` and `src/ShellExampleApp/ConsoleView.xaml`.
- Use `Generic*.cs` for generic MVVM bases and the shorter conventional name for the non-generic convenience subclass: `src/AvalonStudio.Shell.Extensibility/Documents/GenericDocumentTabViewModel.cs` and `src/AvalonStudio.Shell.Extensibility/Documents/DocumentTabViewModel.cs`.
- Use `*Attribute.cs` for MEF metadata attributes and `*Metadata.cs` for their metadata objects: `src/AvalonStudio.Shell.Extensibility/Commands/ExportCommandDefinitionAttribute.cs`, `src/AvalonStudio.Shell.Extensibility/Commands/CommandDefinitionMetadata.cs`.

**Directories:**

- Group reusable contracts by domain under `src/AvalonStudio.Shell.Extensibility/` rather than by caller: `Commands/`, `Menus/`, `Toolbars/`, `Settings/`, `Shell/`, `Theme/`, and `Platforms/`.
- Group shell implementation by UI/runtime concern under `src/AvalonStudio.Shell/`: `Controls/`, `Docking/`, `Themes/`, `Styles/`, `Converters/`, and `Behaviors/`.
- Put application-level UI contributions in `src/ShellExampleApp/Commands/`, `src/ShellExampleApp/MainMenu/`, and `src/ShellExampleApp/Toolbars/`.

## Where to Add New Code

**New Plugin-Facing Feature Contract:**

- Public interface, base class, export attribute, or metadata: add it to the closest domain folder in `src/AvalonStudio.Shell.Extensibility/`.
- Shell-specific realization: add it to the closest runtime folder in `src/AvalonStudio.Shell/`.
- Do not make the extensibility project reference the shell project; maintain the direction declared in `src/AvalonStudio.Shell.sln` and the `.csproj` project references.

**New Document Feature:**

- Primary code: subclass `DocumentTabViewModel` in the owning application/extension feature directory, as in `src/ShellExampleApp/DocumentViewModel.cs`.
- View: create a matching `*View.xaml` plus `*View.xaml.cs` in the same namespace/directory, as in `src/ShellExampleApp/DocumentView.xaml`.
- Open/select: call `IShell.AddOrSelectDocument` through `src/AvalonStudio.Shell.Extensibility/Shell/IShellExtensions.cs`.

**New Tool Pane:**

- Primary code: subclass `ToolViewModel`, set `DefaultLocation`, implement `IActivatableExtension` when it should appear at startup, and export it with `[ExportToolControl]` in the owning application/extension project.
- Example: `src/ShellExampleApp/SolutionExplorerViewModel.cs`.
- View: co-locate a parameterless matching `SolutionExplorerView.xaml` / `.xaml.cs` type for conventional resolution.

**New Command/Menu/Toolbar Contribution:**

- Command definition: add a MEF-composed provider under the host/extension's `Commands/` directory and use `ExportCommandDefinitionAttribute`; see `src/ShellExampleApp/Commands/ThemeCommands.cs`.
- Main menu item: add an attributed MEF provider under `MainMenu/`; see `src/ShellExampleApp/MainMenu/ThemeMainMenuItem.cs`.
- Toolbar: add its declarative export under `Toolbars/`; see `src/ShellExampleApp/Toolbars/StandardToolbar.cs`.

**New Shell Control or Shared Behavior:**

- Shell-specific custom control: use `src/AvalonStudio.Shell/Controls/` with paired `.paml` and `.paml.cs` files when it has a template/style.
- Contract-layer reusable control: use `src/AvalonStudio.Shell.Extensibility/Controls/`.
- Framework-agnostic shell behavior: use `src/AvalonStudio.Utils/Behaviors/`.

**Utilities:**

- Shell-only helper: place next to its shell domain in `src/AvalonStudio.Shell/` or the existing `Docking/` / `Converters/` folders.
- Plugin-safe helper: place under `src/AvalonStudio.Shell.Extensibility/Utils/` only when it belongs to the public extensibility API.
- Generic Avalonia interaction helper: place under `src/AvalonStudio.Utils/Behaviors/`.

## Special Directories

**`src/AvalonStudio.Shell/Assets/`:**

- Purpose: packaged fonts and image resources consumed by shell XAML and themes.
- Generated: No.
- Committed: Yes.

**`src/AvalonStudio.Shell/Themes/`, `Styles/`, and `Icons/`:**

- Purpose: Avalonia resource dictionaries included by the sample app's `App.paml`.
- Generated: No.
- Committed: Yes.

**`src/**/bin/` and `src/**/obj/`:**

- Purpose: MSBuild output and intermediates.
- Generated: Yes.
- Committed: No; exclude these paths from source changes and exploration.

**`src/.vs/`:**

- Purpose: Visual Studio workspace caches and user-local indexes.
- Generated: Yes.
- Committed: No.

**`.nuke/`:**

- Purpose: Nuke build parameter schema and generated build metadata.
- Generated: Mixed; treat files as build tooling metadata.
- Committed: Yes.

**`Numerge/`:**

- Purpose: separately versioned package-merge code nested with its own repository metadata.
- Generated: No.
- Committed: Yes at the superproject level; preserve its internal `.git` metadata and do not treat it as normal `src/` product code.

---

*Structure analysis: 2026-08-28*
