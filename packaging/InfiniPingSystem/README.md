# InfiniPingSystem

Configurable visibility for R.E.P.O.'s built-in item ping.

This package patches the verified `ItemEquippable.SendPing` path and clamps configured visual amount, frequency, and duration with explicit safety caps. Ground, enemy, door, cart, extraction, radial wheel, and custom networked ping UI are reserved until safe target detection and network events are verified.

Requires `InfiniCore`.
