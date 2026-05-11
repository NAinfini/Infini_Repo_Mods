# More Players

Increases the maximum player count for lobbies.

## Configuration

| Key | Description |
|-----|-------------|
| `Enabled` | Toggle the mod on/off |
| `MaxPlayers` | Maximum player count for lobbies |

## Behavior

- Patches `GameManager.Awake` and `GameManager.SetMaxPlayers` to override the max player cap.
- Updates Photon room `MaxPlayers` when in a room as master client.
- Patches `MenuPageLobby.Update` to display the resolved lobby count beside the room name.
- All players need the mod installed for correct behavior.

## Not Included

No join failure diagnostics, no compatibility warnings for other lobby-size mods.
