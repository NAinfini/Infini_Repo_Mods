# InfiniLateJoin

Multiplayer-compatible late join support for R.E.P.O.

Hosts publish verified run state, manage Photon room openness across level transitions, force Photon scene sync, and run the game's verified spawn flow after late joiners finish loading.

Late joiners start with empty inventory by default. The mod clears vanilla inventory slots after spawn/sync instead of replaying copied item state. Broad enemy/valuable replay is not part of the safe default path.

Requires `InfiniCore`.
