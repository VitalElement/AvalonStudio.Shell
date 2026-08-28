# External Integrations

**Analysis Date:** 2026-08-28

## APIs & External Services

**Package distribution:**
- NuGet.org - package restore source for the .NET solution.
  - SDK/Client: .NET SDK/NuGet invoked by `DotNetRestore` in `build/Build.cs`.
  - Auth: not configured in `src/nuget.config`; it contains only the public `nuget.org` source.

**Source control and versioning:**
- Git/GitHub repository metadata - NUKE identifies the canonical repository and uses GitVersion metadata during builds.
  - SDK/Client: `Nuke.Common` 8.1.4 and `GitVersion.Tool` 6.8.2 in `build/_build.csproj`.
  - Auth: not handled by application code; CI checkout credentials are platform-managed.

**CI service:**
- Azure Pipelines - builds every branch/tag on `windows-latest`, installs .NET SDK 8 and 10, runs the NUKE target, and publishes NuGet artifacts.
  - SDK/Client: Azure Pipelines YAML tasks in `azure-pipelines.yml`; CI-state detection via `Nuke.Common.CI.AzurePipelines` in `build/BuildParameters.cs`.
  - Auth: Azure Pipelines managed identity/token configuration is not defined in this repository.

**Desktop extension boundary:**
- Local MEF extensions - the application discovers `extension.json` manifests under the executable's `Extensions` directory, then loads declared `mefComponents` assemblies.
  - SDK/Client: `System.Composition` in `src/AvalonStudio.Shell/CompositionRoot.cs` and `src/AvalonStudio.Shell/ExtensionManager.cs`.
  - Auth: none; extensions are filesystem-local rather than a remote API.

No HTTP clients, third-party SaaS SDKs, payment services, messaging providers, or outbound application API calls are detected in `src/`.

## Data Storage

**Databases:**
- Not detected. No ORM, database client, connection string, or database configuration is present in `src/`.

**File Storage:**
- Local filesystem only. The platform initialises a per-application base directory, `Settings` directory, and executable-relative `Extensions` directory in `src/AvalonStudio.Shell.Extensibility/Platforms/Platform.cs`.
- `GlobalSettings.json` is read and written via `src/AvalonStudio.Shell.Extensibility/GlobalSettings/GlobalSettings.cs`.
- `CommandSettings.json` is read and written via `src/AvalonStudio.Shell.Extensibility/Commands/Settings/CommandSettingsService.cs`.
- Extension manifests are parsed from local `extension.json` files by `src/AvalonStudio.Shell/ExtensionManifest.cs`.
- Client: `Newtonsoft.Json` 13.0.3 through the shared serializer in `src/AvalonStudio.Shell.Extensibility/Utils/SerializedObject.cs`.

**Caching:**
- Local application storage only. `AVALON_CACHE_PATH` can relocate the base directory; no distributed cache is configured.

## Authentication & Identity

**Auth Provider:**
- Not detected. `src/` contains no authentication, authorization, OAuth/OpenID, JWT, or identity-provider integration.
  - Implementation: not applicable.

## Monitoring & Observability

**Error Tracking:**
- None detected. No error-tracking SDK or telemetry service is referenced by the project files or source.

**Logs:**
- The extension loader writes component-load failures to standard console output in `src/AvalonStudio.Shell/CompositionRoot.cs`.
- NUKE writes build diagnostics through its logging API in `build/Build.cs`; no structured or remote log sink is configured.

## CI/CD & Deployment

**Hosting:**
- Not applicable. This is a desktop-library and NuGet-package repository, not a hosted service.

**CI Pipeline:**
- Azure Pipelines configuration in `azure-pipelines.yml` executes `CiAzureWindows` from `build/Build.cs` and uploads `artifacts/nuget` as a pipeline artifact.
- Packaging is local to the build agent: `build/Build.cs` restores, compiles, packs, and merges packages. No NuGet feed push/publish task is configured.

## Environment Configuration

**Required env vars:**
- None for normal application startup.
- Optional `AVALON_CACHE_PATH` overrides the runtime settings base path in `src/AvalonStudio.Shell.Extensibility/Platforms/Platform.cs`.
- Azure builds expect the non-secret `BUILD_BUILDID` CI variable when generating CI prerelease versions in `build/BuildParameters.cs`.

**Secrets location:**
- No repository-managed secret file or secret-store integration is detected. No `.env` file is present.
- CI and source-control authentication, if needed, remain external to repository code and configuration.

## Webhooks & Callbacks

**Incoming:**
- None detected. The repository contains no web server, endpoint, or webhook handler.

**Outgoing:**
- None detected from application code. The CI pipeline publishes artifacts to Azure Pipelines; it does not define application callbacks.

---

*Integration audit: 2026-08-28*
