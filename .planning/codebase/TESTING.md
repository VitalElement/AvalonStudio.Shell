# Testing Patterns

**Analysis Date:** 2026-08-28

## Test Framework

**Runner:**
- Not detected. No test project, test SDK package, runner configuration, or `*.test.*` / `*.spec.*` source is present in the repository.
- The production solution at `src/AvalonStudio.Shell.sln` contains `AvalonStudio.Shell.Extensibility`, `AvalonStudio.Shell`, `AvalonStudio.Utils`, `ShellExampleApp`, `_build`, and Numerge; it contains no test project. `Numerge/Numerge.sln` likewise contains only the Numerge library and console project.
- Config: Not applicable; no `xunit.runner.json`, `nunit`, MSTest, NUnit, xUnit, or Playwright configuration file is detected.

**Assertion Library:**
- Not detected. No assertions or test-framework imports are present in tracked C# source.

**Run Commands:**
```powershell
# No test command is configured.
# `azure-pipelines.yml` invokes `dotnet run --project build/_build.csproj --configuration Release -- --target CiAzureWindows`.
# That Nuke target builds and packs; `build/Build.cs` defines no test target or DotNetTest invocation.
```

## Test File Organization

**Location:**
- Not applicable. There is no `tests/` directory despite `TestsDirectory => RootDirectory / "tests"` being declared in `build/Build.cs`.

**Naming:**
- Not established. Do not infer a `*.Tests` project naming convention from this repository.

**Structure:**
```text
AvalonStudio.Shell/
├── src/                         # Production projects only
├── Numerge/                     # Package-merger library and console projects
└── build/                       # Nuke build project; no test target
```

## Test Structure

**Suite Organization:**
```csharp
// Not applicable: no test classes, fixtures, or suites are present.
// Production verification currently occurs by building the solutions through `build/Build.cs`.
```

**Patterns:**
- Setup pattern: Not detected.
- Teardown pattern: Not detected.
- Assertion pattern: Not detected.
- The codebase relies on framework integration points that need isolation if tests are introduced: MEF composition in `src/AvalonStudio.Shell/CompositionRoot.cs`, the static IoC host in `src/AvalonStudio.Shell.Extensibility/IoC.cs`, Avalonia UI-thread dispatch in `src/AvalonStudio.Shell.Extensibility/MVVM/BindableCollection.cs`, and ReactiveUI notifications in `src/AvalonStudio.Shell/Controls/StatusBarViewModel.cs`.

## Mocking

**Framework:**
- Not detected. No mocking library package or mock calls are present.

**Patterns:**
```csharp
// Not applicable: no mocks, fakes, or stubs are defined in this repository.
```

**What to Mock:**
- No repository-established rule exists. If a test suite is added, isolate the MEF/extension boundary consumed by `src/AvalonStudio.Shell.Extensibility/Commands/CommandService.cs` and `src/AvalonStudio.Shell.Extensibility/MainMenu/MainMenuService.cs` rather than requiring installed extensions.
- For merge logic, `Numerge/Numerge/NugetPackageMerger.cs` already accepts `INumergeLogger`; supply a test logger through that interface instead of intercepting console output.

**What NOT to Mock:**
- No repository-established rule exists. Preserve actual pure collection and model behavior when testing `src/AvalonStudio.Shell.Extensibility/Menus/MenuPath.cs`, `src/AvalonStudio.Shell.Extensibility/GlobalSettings/Mapper.cs`, and similar deterministic classes.

## Fixtures and Factories

**Test Data:**
```csharp
// Not applicable: no fixtures, builders, factories, or test-data directories exist.
```

**Location:**
- Not applicable. No fixture location is established.

## Coverage

**Requirements:** No coverage target or coverage collection configuration is detected in `azure-pipelines.yml`, `build/Build.cs`, the solution files, or project files.

**View Coverage:**
```powershell
# Not configured. No coverage collector or reporting command exists.
```

## Test Types

**Unit Tests:**
- Not used. No unit-test sources or unit-test project are detected.

**Integration Tests:**
- Not used. The CI workflow in `azure-pipelines.yml` invokes the `CiAzureWindows` target in `build/Build.cs`, which compiles and packages the project but does not execute a test command.

**E2E Tests:**
- Not used. No UI automation framework or E2E configuration is detected for the Avalonia example app in `src/ShellExampleApp/`.

## Common Patterns

**Async Testing:**
```csharp
// Not applicable: no async test method exists.
// Production async UI work appears in `src/AvalonStudio.Shell.Extensibility/Dialogs/ModalDialogViewModelBase.cs`
// and UI-dispatched collection operations in `src/AvalonStudio.Shell.Extensibility/MVVM/BindableCollection.cs`.
```

**Error Testing:**
```csharp
// Not applicable: no exception or failure-result assertions exist.
// `Numerge/Numerge/NugetPackageMerger.cs` returns false for MergeAbortedException;
// `src/AvalonStudio.Shell/CompositionRoot.cs` logs and continues after a component load failure.
```

---

*Testing analysis: 2026-08-28*
