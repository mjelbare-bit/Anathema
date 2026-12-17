
# Anathema of Ancients

An original 2D fantasy MMORPG developed with Godot and C#.

## Development Status

Phase 0 — Development Environment Setup

## Technology Stack

- Godot 4.8 (.NET Edition)
- .NET 10 SDK
- C#
- Visual Studio Code
- Git and GitHub
- Compatibility renderer (OpenGL)

## Repository Structure

- `Anathema.Client/` — Godot game client.

Additional server-side and shared projects will be introduced
as the architecture develops.

## Development Prerequisites

- Godot 4.8 .NET Edition (x64)
- .NET 10 SDK (initial baseline: 10.0.405)
- Visual Studio Code
- C# Dev Kit extension
- Git

## Environment Configuration

Define a user environment variable named `GODOT4` containing
the full path to the Godot .NET executable.

Restart VS Code after creating or modifying this variable.

## Getting Started

1. Clone the repository.
2. Open the `Anathema.Client` directory in VS Code.
3. Trust the workspace if prompted.
4. Import `project.godot` into the Godot Project Manager.
5. Configure Godot to use VS Code as its external .NET editor.

## Building and Debugging

- Ctrl+Shift+B: Build the C# project.
- F5: Build and launch the game with the .NET debugger.
- Shift+F5: Stop debugging.

VS Code build and launch configurations are located in
`Anathema.Client/.vscode/`.

## Development Verification

The temporary `setup_test.tscn` scene verifies that the Godot
engine and C# debugging environment function correctly.

Successful execution produces:

    Anathema initialized successfully.
