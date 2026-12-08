# Contributing

Thank you for helping improve CadBlockOptimizer.

## Reporting issues

Please include the AutoCAD version, the command and options used, the
command line output, and if possible a small drawing that shows the
problem. Remove any confidential content from drawings before attaching
them.

## Building and testing

Requirements: Windows, the .NET SDK 9.0.200 or later (for the `.slnx` solution
file; the projects target .NET 8), and AutoCAD 2025 or later for manual
testing. The AutoCAD API comes from the `AutoCAD.NET` NuGet package, so the
solution builds without AutoCAD installed.

```powershell
dotnet build
dotnet test
```

Load `src/CadBlockOptimizer.Plugin.AutoCad/bin/Debug/net8.0-windows/CadBlockOptimizer.Plugin.AutoCad.dll`
with `NETLOAD` and work through the relevant items of the
[manual test checklist](docs/pages/testing.md). A loaded plug-in locks its
DLL; close AutoCAD before rebuilding the same configuration.

## Coding conventions

- Follow the layering described in [Architecture](docs/pages/architecture.md):
  the domain and application layers have no AutoCAD dependency; AutoCAD code
  lives in adapters behind the ports in `Application.Abstractions`.
- Warnings are errors, and every public member needs XML documentation.
- New behavior in the domain or application layer comes with unit tests;
  `FakeDrawing` implements every port for use case tests.
- User-facing text is written in plain, professional English and kept in
  `ResultMessages` and the dialog.
- Update the pages in `docs/pages` when behavior changes, and check that
  `./docs/build-docs.ps1` reports no warnings.

## Pull requests

- Keep each pull request focused on one change.
- Describe what changed and how it was tested, including the AutoCAD
  checklist items you ran.
- Add an entry to [CHANGELOG.md](CHANGELOG.md) under an *Unreleased* heading.

By contributing, you agree that your contributions are licensed under the
[MIT License](LICENSE).
