# REPO Suite Module Runtime Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Make every planned mod a first-class runtime module with shared config state, diagnostics, and plugin registration.

**Architecture:** Add a catalog in `REPOSuite.Core` that owns all module descriptors and default config state. The plugin should register modules from this catalog instead of hardcoding them inline, keeping gameplay hooks disabled until each R.E.P.O. 0.4 hook is verified against `Assembly-CSharp.dll`.

**Tech Stack:** C#, `netstandard2.0` core, `net472` BepInEx plugin, xUnit on `net8.0`.

---

### Task 1: Module Catalog

**Files:**
- Test: `tests/REPOSuite.Core.Tests/Modules/SuiteModuleCatalogTests.cs`
- Create: `src/REPOSuite.Core/Modules/SuiteModuleCatalog.cs`

**Steps:**

1. Write failing tests that the catalog exposes all planned modules exactly once.
2. Run the tests and verify they fail because the catalog does not exist.
3. Implement the catalog with one descriptor per planned module.
4. Run the tests and verify they pass.

---

### Task 2: Module Config Snapshot

**Files:**
- Test: `tests/REPOSuite.Core.Tests/Configuration/ModuleConfigSnapshotTests.cs`
- Create: `src/REPOSuite.Core/Configuration/ModuleConfigSnapshot.cs`
- Create: `src/REPOSuite.Core/Configuration/SuiteConfigSnapshot.cs`

**Steps:**

1. Write failing tests for enabled/disabled module state and safe default config.
2. Run the tests and verify they fail because config types do not exist.
3. Implement immutable config snapshot types.
4. Run the tests and verify they pass.

---

### Task 3: Plugin Catalog Wiring

**Files:**
- Modify: `src/REPOSuite.Plugin/SuitePlugin.cs`

**Steps:**

1. Replace inline module registration with catalog-driven registration.
2. Keep all gameplay modules disabled by default until hooks are verified.
3. Build the plugin.

---

### Task 4: Development Notes

**Files:**
- Modify: `README.md`

**Steps:**

1. Document the verified R.E.P.O. 0.4 assembly path.
2. Document that gameplay patches must be implemented one verified hook at a time.
3. Run `dotnet test REPOSuite.sln`.
4. Run `dotnet build REPOSuite.sln`.
