# Late Join

## Goal

Allow players to join safely while a level is already in progress.

## Target Features

- Join while level is in progress
- Safe spawn handling for late joiners
- Current level state sync
- Player health and stamina state sync
- Extraction and truck state sync where possible
- Active config sync
- Duplicate spawn and duplicate inventory prevention
- Empty inventory for late joiners instead of unsafe item replay

## Core Dependencies

- Player registry
- Network sync helpers
- Host config sync
- Suite logger

## Design Rules

- Host state is authoritative.
- Late joiners should receive state once, then transition to normal sync.
- Missing state must be logged clearly.
- Do not guess inventory, upgrade, or level state.
- Do not replay inventory items; late joiners start with empty inventory.

## Implemented Slice

- `InfiniLateJoin` is buildable as an individual package.
- Hosts publish verified run state to Photon room properties: current level name, completed levels, game-over state, and save-level state.
- Clients read and log the host state after joining, giving late-join diagnostics a real host-authoritative handoff path.
- Photon scene sync is forced while joining multiplayer rooms.
- Host closes the room during level transitions, then reopens it after `GameDirector.SetStart` if config allows the current scene type.
- Host can allow joins in truck, shop, normal levels, and arena independently.
- Host handles late joiner loading completion through the verified `PlayerAvatar.LoadingLevelAnimationCompletedRPC` path.
- Host runs the game's verified `LevelGenerator.PlayerSpawn()` flow for late joiners after a configurable delay, with duplicate-spawn prevention on `PlayerAvatar.Spawn`.
- Host can revive a late joiner if the game marks the joining avatar disabled after spawn sync.
- Host clears the late joiner's vanilla inventory after spawn/sync by forcing unequip and emptying occupied inventory spots when the joining player's `Inventory` component is available.
- `EmptyInventoryForLateJoiners` is enabled by default so late joiners do not receive copied or guessed items.
- Inventory reconstruction is intentionally not used; vanilla exposes only three synced inventory slots, and copying active items mid-level is riskier than starting empty.

## Replay Meaning

Replay means reconstructing state that already happened before the player joined: spawned enemies, valuables, doors, carts, player state, buffered RPCs, and inventory. `InfiniLateJoin` does bounded spawn/run-state sync and empty inventory handling; it does not attempt broad enemy, valuable, or inventory replay.
