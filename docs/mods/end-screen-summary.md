# End Screen Summary

Level-end summary with per-player stats tracked from verified game hooks.

## Tracked Stats

- Enemy damage dealt per player
- Enemies killed per player
- Valuables extracted per player (attributed via grabber contribution snapshots)
- Extracted value per player
- Value lost per player
- Deaths per player
- Damage taken per player
- Time spent in level

## Behavior

- Hooks verified R.E.P.O. 0.4 events for enemy damage, enemy kills, player damage taken, player deaths, and value lost.
- Records valuable extraction from `ValuableObject.AddToDollarHaulList` and allocates value by the game's stored grabber contribution snapshots.
- Summary is logged through InfiniCore and displayed in an IMGUI modal when `RunManager.ChangeLevel` completes or fails a level.
- Modal can be disabled, auto-hidden after a configured duration, closed manually, and reopened with a configured key.
