# End Screen Summary

## Goal

Show a level-end summary with reliable per-player stats and no guessed attribution.

## Target Features

- Time spent in level
- Enemies killed per player
- Enemy damage per player
- Valuables extracted per player once reliable attribution is verified
- Value lost per player
- Deaths per player
- Damage taken per player
- Valuable count per player or team, depending on attribution reliability
- Extraction history
- Remaining extractable value, if detectable
- Optional team totals for value lost or extracted value if useful

## Core Dependencies

- Player registry
- Valuable tracker
- Enemy damage attribution hooks
- Death/damage hooks
- Extraction state tracking
- Suite logger

## Design Rules

- Do not guess player attribution.
- If a stat cannot be attributed reliably, show it as team-level or mark it unsupported during development.
- Reset stats at level start.
- Finalize stats at extraction or level completion.
- Remaining extractable value must be marked as estimated or known-only unless the game exposes a reliable total.
- Log missing hooks clearly.

## Implemented Slice

- Core per-player summary tracker for enemy damage, enemies killed, valuables extracted, extracted value, value lost, deaths, damage taken, and time spent.
- Plain-text formatter shows per-player `Enemy Damage` and `Valuables Extracted` without team totals.
- `InfiniEndScreenSummary` tracks verified R.E.P.O. 0.4 hooks for enemy damage, enemy kills, player damage taken, player deaths, and value lost.
- `InfiniEndScreenSummary` records valuable extraction from `ValuableObject.AddToDollarHaulList` and allocates current value by the game's stored grabber contribution snapshots.
- The summary is logged through `InfiniCore` and displayed in an IMGUI modal when `RunManager.ChangeLevel` completes or fails a level.
- The modal can be disabled, auto-hidden after a configured duration, closed manually, and reopened with the configured key.
