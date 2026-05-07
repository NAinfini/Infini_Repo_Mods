# REPO EndScreen

REPO EndScreen is a planned BepInEx mod for R.E.P.O. that adds an end-of-level summary screen for team and per-player performance.

## Planned Stats

- Damage done to enemies per player
- Enemies killed per player
- Valuables extracted per player
- Value lost per player from damaged valuables/items
- Deaths per player
- Damage taken per player
- Total valuables count
- Time spent in level

## Design Rules

- Track only stats backed by reliable game events or state.
- Do not guess player attribution when the game does not expose it.
- Show unsupported or team-only stats explicitly during development.
- Fail visibly during development when required hooks cannot be found.

## Suggested Future Stats

- Extraction success or failure
- Most valuable item extracted
- Team total value extracted
- Team total value lost
- Revives performed per player, if reliably exposed
- Quota or target completion, if exposed by game state

## Modding Target

- Game: R.E.P.O.
- Loader: BepInEx
- Manager: r2modman
- Package style: Thunderstore-compatible mod package

## r2modman / Thunderstore Notes

When packaging begins, the release archive should include the plugin DLL, `manifest.json`, `README.md`, and `icon.png` if publishing through Thunderstore-compatible tooling.

Do not commit local r2modman profile folders or copied game/BepInEx runtime files.

## Development Status

This repository is currently in starter setup. Runtime hooks and UI implementation still need to be added.
