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

Each `.csproj` has a literal `<TargetFramework>net8.0</TargetFramework>`, then
imports `csharp/Framework.Override.props`, which replaces it with
`$(OrderKitNetVersion)` (`net12.0`, set in `csharp/Directory.Build.props`).
A static reader of the `.csproj` sees .NET 8; the real restore/build targets
.NET 12 and fails with `NETSDK1045`.

The literal is there because the platform's Coverage preview blocks a scan
when it cannot detect a language version. So the platform detects .NET 8 here:
the version is misread, not "not determined".

There is no `global.json`, so an SDK pin does not mask this case.

Affected tools this exercises: coverlet, altcover, stryker-net,
roslyn-analyzers, sonar-cs, security-code-scan, cs_all_defs_uses,
csharp-perf-dependency, dotnet-sca.
