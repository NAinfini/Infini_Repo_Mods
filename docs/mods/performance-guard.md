# Performance Guard

## Goal

Detect risky mod behavior, duplicate modules, failed hooks, and compatibility problems before they become hard-to-debug performance issues.

## Features

- Detect duplicate suite modules
- Detect known conflicting mods
- Warn on failed hooks
- Warn on expensive fallback behavior
- Copyable debug report with suite/game/BepInEx versions, module state, and recent logs
- Detect installed BepInEx plugins and compare local plugins against the host's published plugin manifest
- Report lobby join failures and stuck lobby joins with copyable diagnostics
- Debug overlay for players, carts, valuables, upgrades, pings, and network sync
- Clear errors instead of silent degradation

## Core Dependencies

- Suite logger
- Hook registry
- Compatibility checker
- Debug overlay

## Design Rules

- Warnings must be actionable.
- Debug tools should be easy to disable.
- Do not run expensive diagnostics continuously.
- Prefer startup checks and on-demand debug reports.

## Implemented Slice

- `Enabled`: toggles startup diagnostics and debug report copy support.
- `CopyDebugReportKey`: copies the current debug report to the system clipboard. Default: `F8`.
- `JoinWatchdogSeconds`: reports a stuck lobby join if `NetworkConnect.OnJoinedRoom()` is not reached in time. Default: `30`.
- Debug reports include enabled modules, disabled modules with reasons, recent logs, and warning/error counts.
- Hosts publish their installed BepInEx plugin manifest to Photon room properties.
- Clients compare their local plugin manifest against the host manifest and show explicit mismatch errors.
- Join failures from `NetworkConnect.OnJoinRoomFailed()` and `OnJoinRandomFailed()` are logged and shown with a reminder to copy diagnostics.
