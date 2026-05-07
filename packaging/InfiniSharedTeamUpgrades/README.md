# InfiniSharedTeamUpgrades

Tracks and syncs shared team upgrade state.

Records verified player upgrade events, publishes host snapshots to Photon room properties, merges existing host snapshots on startup, applies missing vanilla upgrade levels through the game's verified upgrade RPC, and syncs late joiners to the team's highest known vanilla upgrade levels.

Requires `InfiniCore`.
