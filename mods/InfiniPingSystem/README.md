# InfiniPingSystem

Configurable visibility for R.E.P.O.'s built-in item ping.

This package patches the verified `ItemEquippable.SendPing` path, clamps configured visual amount/frequency/duration with explicit safety caps, and adds typed networked world pings through Photon events. Hold the ping key to open the radial wheel; release to send the selected ping type. Photon-backed targets can be followed by the ping label until the marker expires.

Requires `InfiniCore`.
