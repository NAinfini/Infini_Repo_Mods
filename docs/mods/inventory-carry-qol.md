# Inventory / Carry QoL

## Goal

Add configurable carry and inventory quality-of-life features without breaking multiplayer state.

## Target Features

- Configurable inventory slots
- Optional head-in-inventory support
- Configurable carry restrictions
- Multiplayer-safe inventory sync rules
- Late-join inventory state handling where possible

## Core Dependencies

- Player registry
- Network sync helpers
- Host config sync
- Suite logger

## Design Rules

- Inventory changes must be authoritative and synced.
- Do not guess inventory state for late joiners.
- Balance-changing options must be configurable.
- Log inventory sync mismatches in debug mode.

## Implemented Slice

- Core policy resolves configured inventory slot count.
- Core policy gates death-head inventory support behind an explicit toggle.
- Core policy emits a clear runtime report with enabled state, resolved slot count, and head-inventory status.
- `InfiniInventoryCarryQol` is buildable as an individual package and logs the configured policy preview.
- Live inventory slot and sync patches are not implemented yet.
