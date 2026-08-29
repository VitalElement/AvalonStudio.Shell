# Technology Stack

**Analysis Date:** 2026-08-28

## Languages

**Primary:**
- C# (`LangVersion` `Latest`) - application libraries, the `ShellExampleApp` desktop executable, and the NUKE build code in `src/` and `build/`.
- Avalonia XAML markup - desktop views and resources in `src/AvalonStudio.Shell/**/*.xaml`, `src/AvalonStudio.Shell.Extensibility/**/*.xaml`, and `src/ShellExampleApp/**/*.xaml`.

**Secondary:**
- MSBuild XML - project, dependency, and version configuration in `src/*.csproj`, `src/Directory.Build.props`, `src/Versions.props`, `src/Packages.targets`, and `build/SharedVersion.props`.
- JSON - NUKE build metadata in `.nuke/parameters.json` and local extension/settings payloads managed by `src/AvalonStudio.Shell/ExtensionManifest.cs` and `src/AvalonStudio.Shell.Extensibility/Utils/SerializedObject.cs`.
- YAML - Azure Pipelines CI definition in `azure-pipelines.yml`.
- PowerShell and Bash - cross-platform build bootstrap scripts in `src/build.ps1` and `src/build.sh`; Linux launcher in `src/AvalonStudio.Shell/avalonstudio.sh`.

## Runtime

**Environment:**
- .NET SDK 8.0 and 10.0 - explicitly installed by `azure-pipelines.yml`.
- .NET targets - the reusable shell projects and sample app target `net8.0;net10.0` in `src/AvalonStudio.Shell/AvalonStudio.Shell.csproj`, `src/AvalonStudio.Shell.Extensibility/AvalonStudio.Shell.Extensibility.csproj`, `src/AvalonStudio.Utils/AvalonStudio.Utils.csproj`, and `src/ShellExampleApp/ShellExampleApp.csproj`.
- Build tooling targets `net8.0` in `build/_build.csproj`; its bundled `Numerge` utility targets `netstandard2.0` in `Numerge/Numerge/Numerge.csproj`.
- Desktop runtime - Avalonia platform detection is started by `src/ShellExampleApp/App.paml.cs`; Windows, Linux, and macOS are handled in `src/AvalonStudio.Shell.Extensibility/Platforms/Platform.cs`.

**Package Manager:**
- NuGet through the .NET SDK/MSBuild. The repository source is defined in `src/nuget.config` as `nuget.org`.
- Lockfile: missing (`packages.lock.json` is not present); restore resolves dependencies from project and central MSBuild version files.

## Frameworks

**Core:**
- Avalonia 12.1.1 - cross-platform desktop UI, resources, and platform integration. Version is centralized in `src/Versions.props`; desktop references are in `src/AvalonStudio.Shell/AvalonStudio.Shell.csproj` and `src/ShellExampleApp/ShellExampleApp.csproj`.
- ReactiveUI 24.1.0 and ReactiveUI.Avalonia 12.1.1 - reactive MVVM support in the shell and extensibility projects; versions are centralized in `src/Versions.props`.
- Dock.Avalonia 12.1.0 - docking layout model and UI in `src/AvalonStudio.Shell/AvalonStudio.Shell.csproj`; the sample app uses the Fluent docking theme in `src/ShellExampleApp/ShellExampleApp.csproj`.
- System.Composition 10.0.11 - MEF-style extension discovery and composition in `src/AvalonStudio.Shell/CompositionRoot.cs` and export attributes throughout `src/AvalonStudio.Shell.Extensibility/`.

**Testing:**
- Not detected. No test projects, test-framework references, or test configuration files are present.

**Build/Dev:**
- MSBuild/.NET SDK - project compilation and packaging, with common properties imported by `src/Directory.Build.props` and package versions applied by `src/Directory.Build.targets`.
- NUKE 8.1.4 - build orchestration in `build/_build.csproj` and `build/Build.cs`.
- GitVersion.Tool 6.8.2 - build-time version metadata downloaded by `build/_build.csproj` and consumed by `build/Build.cs`.
- Numerge - repository-local NuGet package merger referenced by `build/_build.csproj` and configured by `build/numerge.config`.

## Key Dependencies

**Critical:**
- `Avalonia`, `Avalonia.Desktop`, and `Avalonia.Themes.Fluent` 12.1.1 - UI framework, desktop host, and Fluent styling; version declarations are in `src/Versions.props` and package use is in the `src/*.csproj` files.
- `ReactiveUI` 24.1.0 and `ReactiveUI.Avalonia` 12.1.1 - bindings and view-model behavior used across `src/AvalonStudio.Shell/` and `src/AvalonStudio.Shell.Extensibility/`.
- `Dock.Avalonia`, `Dock.Model.ReactiveUI`, and Dock theme packages 12.1.0 - docking UI, models, and themes configured through `src/Packages.targets`.
- `Newtonsoft.Json` 13.0.3 - extension manifest and settings serialization in `src/AvalonStudio.Shell/ExtensionManifest.cs` and `src/AvalonStudio.Shell.Extensibility/Utils/SerializedObject.cs`.
- `Microsoft.Extensions.DependencyModel` 10.0.11 - runtime dependency inspection for MEF assembly loading in `src/AvalonStudio.Shell.Extensibility/Utils/AppDomain.cs`.

**Infrastructure:**
- `System.Composition` and `System.Composition.AttributedModel` 10.0.11 - plugin exports and the composition host in `src/AvalonStudio.Shell/CompositionRoot.cs`.
- `System.Reactive` 7.0.0 and `System.Collections.Immutable` 9.0.0 - reactive streams and immutable collections referenced by the shell projects.
- `Xaml.Behaviors.Avalonia` 12.0.7 - reusable UI behaviors in `src/AvalonStudio.Shell/Behaviors/` and `src/AvalonStudio.Utils/Behaviors/`.

## Configuration

**Environment:**
- No `.env` files or application secret configuration were detected.
- `AVALON_CACHE_PATH` is an optional runtime override for the application base directory in `src/AvalonStudio.Shell.Extensibility/Platforms/Platform.cs`. Without it, the desktop host uses `%UserProfile%/{AppName}` on Windows or `$HOME/{AppName}` on Unix-like platforms.
- `BUILD_BUILDID` is read only while an Azure build derives a CI prerelease version in `build/BuildParameters.cs`.
- Local configuration is JSON persisted under the platform settings directory by `src/AvalonStudio.Shell.Extensibility/GlobalSettings/GlobalSettings.cs` and `src/AvalonStudio.Shell.Extensibility/Commands/Settings/CommandSettingsService.cs`.

**Build:**
- Central language and deterministic-build configuration: `src/Directory.Build.props`.
- Central dependency versions: `src/Versions.props`; common package-version updates: `src/Packages.targets` imported by `src/Directory.Build.targets`.
- Product metadata and package version baseline: `build/SharedVersion.props`.
- NUKE build parameters and selected solution: `.nuke/parameters.json`; build targets: `build/Build.cs`.
- CI configuration: `azure-pipelines.yml`; NuGet source configuration: `src/nuget.config`.

## Platform Requirements

**Development:**
- Install .NET SDK 8 and .NET SDK 10 to match `azure-pipelines.yml`, then restore/build `src/AvalonStudio.Shell.sln` with `dotnet`.
- Use `dotnet run --project build/_build.csproj -- --target CiAzureWindows` to execute the CI-equivalent NUKE target, as defined in `azure-pipelines.yml`.
- Windows, Linux, and macOS desktop development are supported by Avalonia platform detection in `src/ShellExampleApp/App.paml.cs`; the Linux launcher invokes Mono/Skia in `src/AvalonStudio.Shell/avalonstudio.sh`.

**Production:**
- Distributable output is reusable `net8.0`/`net10.0` .NET libraries plus the `ShellExampleApp` desktop example. `build/Build.cs` packages the solution and merges NuGet outputs into `artifacts/nuget`.
- No server, container, or web-host deployment target is configured.

---

*Stack analysis: 2026-08-28*
