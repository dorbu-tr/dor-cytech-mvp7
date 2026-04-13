# Quickstart: User Profile Lookup (planning)

**Branch**: `001-user-profile-lookup`

## Prerequisites

- .NET 8 SDK
- Solution builds: `dor-ctyech-mvp7.Api.sln`
- CCM/bootstrap configuration per team (local dev typically uses `appsettings.Development.json` overrides where allowed)

## After implementation (expected flow)

1. **Restore & build** (from repo root):

   ```bash
   dotnet build src/dor-ctyech-mvp7.Api/dor-ctyech-mvp7.Api.csproj
   ```

2. **Run API** (example):

   ```bash
   dotnet run --project src/dor-ctyech-mvp7.Api/dor-ctyech-mvp7.Api.csproj
   ```

   Default dev URL in template: `http://localhost:5000` (see `Properties/launchSettings.json`).

3. **Call the endpoint** (once implemented):

   ```http
   GET /api/v1/user/{id}/profile
   ```

   No `Authorization` header required for MVP (FR-003).

4. **Component tests** (mandatory local gate):

   ```bash
   dotnet test --filter "Category=ComponentTests"
   ```

5. **System tests**: do **not** run locally; CI/CD only.

## Configuration (planned)

- Upstream profile API: base URL, auth to dependency (service identity / client credentials per upstream contract), timeouts, and Polly settings via **CCM** / `IConfigurationProvider` — exact keys added during implementation.

## API contract reference

- OpenAPI sketch: [contracts/openapi.yaml](./contracts/openapi.yaml)
