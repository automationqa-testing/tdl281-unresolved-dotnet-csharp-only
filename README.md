# TDL-281 repro: unresolvable .NET target version (C# only)

Minimal, single-language reproduction for TDL-281 ("C# tools other than
dotnet-sca fail when the project's .NET version is newer than the SDK,
instead of not applicable").

Extracted from `automationqa-testing/tdl281-unresolved-dotnet-framework`
(itself derived from `automationqa-testing/twoLanguageRepos @ TS22_CS_V8`),
keeping only the `csharp/` project and dropping the `typescript/`,
`infra/`, `integration/` and `security-fixtures/` folders. Those added
~1.8MB / 64 TS files that made the platform also run the full JS/TS tool
set, slowing down a scan that only needs to exercise the C# code path.

`csharp/Directory.Build.props` defines `<OrderKitNetVersion>net12.0</OrderKitNetVersion>`,
and `csharp/src/OrderKit.csproj` / `csharp/tests/OrderKit.Tests/OrderKit.Tests.csproj`
target `$(OrderKitNetVersion)`. This is an MSBuild variable, not a literal
version string, so the platform's static `.csproj` parser cannot determine
the target framework ahead of time — the tool is planned and actually
runs restore/build, which fails with `NETSDK1045` (confirmed locally:
`dotnet restore src/OrderKit.csproj` under `csharp/` produces exactly
that error, since no installed SDK supports .NET 12 yet).

No `global.json` (removed, so SDK-pin mismatch doesn't mask this case).

Affected tools this exercises: coverlet, altcover, stryker-net,
roslyn-analyzers, sonar-cs, security-code-scan, cs_all_defs_uses,
csharp-perf-dependency, dotnet-sca.
