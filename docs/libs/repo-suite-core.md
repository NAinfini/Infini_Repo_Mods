# InfiniCore

Shared library dependency for the Infini mod suite.

## Components

- **InfiniLog**: Logging wrapper with per-module tags.
- **InfiniRuntimeHost**: Update/GUI callback registration and coroutine runner.
- **GameState**: Game state detection (current scene type).
- **SafeAccessTools**: Safe `FieldRef` creation that avoids exceptions on missing fields.
- **InfiniCorePlugin**: BepInEx plugin entry point that bootstraps the core systems.

## Usage

All Infini mods depend on `InfiniCore`. It provides logging, runtime callbacks, and safe reflection helpers so individual mods do not reimplement these.
