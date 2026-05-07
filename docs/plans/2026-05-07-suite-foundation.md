# REPO Suite Foundation Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Create the initial C# solution, shared core library, test project, and suite plugin shell for the R.E.P.O. mod suite.

**Architecture:** Build `REPOSuite.Core` as a testable library that contains module metadata, config snapshots, suite logging, and copyable debug report primitives. Build `REPOSuite.Plugin` as a thin BepInEx/Harmony shell that will later load gameplay modules, but do not add R.E.P.O. 0.4 gameplay hooks until method names and network state are verified.

**Tech Stack:** C#, .NET SDK 8, `netstandard2.0` for the shared core library, `net472` for the BepInEx plugin, xUnit tests on `net8.0`, BepInEx/HarmonyX through the R.E.P.O. modding SDK path.

---

### Task 1: Solution Structure

**Files:**
- Create: `REPOSuite.sln`
- Create: `src/REPOSuite.Core/REPOSuite.Core.csproj`
- Create: `src/REPOSuite.Plugin/REPOSuite.Plugin.csproj`
- Create: `tests/REPOSuite.Core.Tests/REPOSuite.Core.Tests.csproj`

**Steps:**

1. Create a solution.
2. Create a `netstandard2.0` class library for `REPOSuite.Core`.
3. Create a `net472` class library for `REPOSuite.Plugin`.
4. Create a `net8.0` xUnit test project for core tests.
5. Add all projects to the solution.
6. Reference `REPOSuite.Core` from the plugin and test projects.
7. Run `dotnet build`.

Expected: solution builds before behavior is added.

---

### Task 2: Core Module Metadata

**Files:**
- Test: `tests/REPOSuite.Core.Tests/Modules/ModuleDescriptorTests.cs`
- Create: `src/REPOSuite.Core/Modules/ModuleDescriptor.cs`
- Create: `src/REPOSuite.Core/Modules/SuiteModuleId.cs`

**Steps:**

1. Write failing tests for module descriptor validation and stable IDs.
2. Run tests and verify they fail because the production types do not exist.
3. Implement minimal module descriptor and module ID enum.
4. Run tests and verify they pass.

Expected: module names/IDs are stable and invalid descriptors are rejected.

---

### Task 3: Suite Logger and Debug Report

**Files:**
- Test: `tests/REPOSuite.Core.Tests/Logging/SuiteLoggerTests.cs`
- Create: `src/REPOSuite.Core/Logging/SuiteLogLevel.cs`
- Create: `src/REPOSuite.Core/Logging/SuiteLogEntry.cs`
- Create: `src/REPOSuite.Core/Logging/SuiteLogger.cs`
- Create: `src/REPOSuite.Core/Diagnostics/DebugReportBuilder.cs`

**Steps:**

1. Write failing tests for log level filtering, module tags, recent entry limits, and copyable debug reports.
2. Run tests and verify they fail because the production types do not exist.
3. Implement minimal logger and report builder.
4. Run tests and verify they pass.

Expected: every module can emit tagged logs and build a support report without every-frame spam by default.

---

### Task 4: Module Registry

**Files:**
- Test: `tests/REPOSuite.Core.Tests/Modules/ModuleRegistryTests.cs`
- Create: `src/REPOSuite.Core/Modules/SuiteModuleRegistration.cs`
- Create: `src/REPOSuite.Core/Modules/SuiteModuleRegistry.cs`

**Steps:**

1. Write failing tests for duplicate module detection and enabled-module reporting.
2. Run tests and verify they fail because the production types do not exist.
3. Implement minimal registry.
4. Run tests and verify they pass.

Expected: duplicate suite modules are detectable before gameplay hooks are installed.

---

### Task 5: Plugin Shell

**Files:**
- Create: `src/REPOSuite.Plugin/SuitePlugin.cs`

**Steps:**

1. Add BepInEx/HarmonyX references through the R.E.P.O. SDK package path.
2. Implement a BepInEx plugin shell that initializes the suite logger and module registry.
3. Keep gameplay hooks disabled until R.E.P.O. 0.4 internals are inspected.
4. Run `dotnet build`.

Expected: plugin shell builds and logs startup without changing gameplay.

---

### Task 6: Verification and Documentation

**Files:**
- Modify: `README.md`

**Steps:**

1. Add development/build instructions.
2. Run `dotnet test`.
3. Run `dotnet build`.
4. Run `git status --short`.

Expected: tests pass, build passes, and only intentional files are changed.
