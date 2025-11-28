# GameLangCSharp — Template for a Game Language + Engine (C#)

This repository is a **template** for a custom game scripting language and engine written in C#.
It includes:
- a minimal lexer, parser, bytecode VM,
- a simple WinForms renderer (tilemap + entities + HUD),
- example game script (`examples/example.gsx`),
- GitHub Actions workflow to build a self-contained Windows x64 EXE.

Usage:
1. Click **Use this template** on GitHub to create a repo.
2. Edit `examples/example.gsx` with your game script.
3. Push changes and run the GitHub Actions workflow to produce an EXE.
4. Or build locally with `dotnet publish`.

Requirements to build locally:
- .NET 6.0 SDK or newer

To build locally:
```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The workflow `.github/workflows/build.yml` will build the project on `windows-latest` and upload the EXE as an artifact.

This template is intentionally minimal and readable so you can extend:
- add more AST nodes and instructions,
- improve renderer (MonoGame, SFML, SDL2),
- add asset pipeline and editor,
- add unit tests and coverage.
