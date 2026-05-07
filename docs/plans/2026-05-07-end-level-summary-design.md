# End-Level Summary Design

## Goal

Create a BepInEx mod for R.E.P.O. that shows an end-of-level summary with reliable team and per-player stats.

## Target

- Game: R.E.P.O.
- Mod loader: BepInEx
- Mod manager/package flow: r2modman / Thunderstore-style packaging

## Summary Stats

The summary should show:

- Total damage done to enemies
- Enemies killed per player
- Valuables extracted per player
- Value lost per player from damaged valuables/items
- Deaths per player
- Damage taken per player
- Total valuables count
- Time spent in level

## Attribution Rules

The mod must only display stats that can be backed by reliable game events or state.

- Enemy damage should be attributed to the player who caused the damage when the damage source is available.
- Enemy kills should be attributed to the player responsible for the final hit when available.
- Extracted valuables should be attributed to the player who carried, deposited, or otherwise caused extraction when available.
- Value lost should be attributed to the player who caused the valuable damage when available.
- If the game does not expose reliable player attribution for a stat, the mod should track it as a team-level stat or mark it as unsupported during development.
- The mod should not guess ownership or silently show fake per-player data.

## Proposed Display

```text
Level Summary
Time: 12:43
Valuables Extracted: 18
Enemy Damage: 2,450

Player        Kills  Enemy Dmg  Value  Value Lost  Deaths  Dmg Taken
Player 1      8      1,200      $4,100 $35         1       72
Player 2      5      900        $2,750 $10         0       44
```

## Initial Scope

The first repo setup should include:

- `README.md` describing the mod goal, planned stats, setup assumptions, and packaging target.
- `.gitignore` for C#, BepInEx, Unity/Thunderstore packaging output, IDE files, and local r2modman artifacts.
- A future implementation plan for the initial BepInEx plugin structure.

## Risks

- R.E.P.O. internal method names and network ownership behavior may change between game versions.
- Some stats may not expose reliable player attribution.
- Multiplayer host/client behavior must be verified before trusting per-player summaries.
- Patching game methods should fail loudly during development if a required hook cannot be found.
