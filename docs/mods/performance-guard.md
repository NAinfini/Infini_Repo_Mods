# Performance Guard

## Goal

Detect risky mod behavior, duplicate modules, failed hooks, and compatibility problems before they become hard-to-debug performance issues.

## Features

- Detect duplicate suite modules
- Detect known conflicting mods
- Warn on failed hooks
- Warn on expensive fallback behavior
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
