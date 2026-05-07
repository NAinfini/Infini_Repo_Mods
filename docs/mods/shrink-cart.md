# Shrink Cart

## Goal

Shrink valuables while they are inside a C.A.R.T so hauling is easier without permanently modifying objects or breaking cart tools.

## Features

- Smooth valuable scaling inside C.A.R.T
- Safe minimum and maximum scale limits
- Gradual restoration after leaving cart
- Valuable-only shrinking by default
- Configurable shrink amount, speed, delay, and limits
- Optional mass scaling with clamps
- Per-valuable override support
- Modded valuable support if possible
- Prevent valuables in cart from taking damage or losing value
- Enemy instakill inside cart
- Proper enemy death flow with orb drops
- Late-join cart and scale state sync
- Host-authoritative config

## Core Dependencies

- Cart tracker
- Valuable tracker
- Network sync helpers
- Suite logger
- Host config sync

## Design Rules

- Do not shrink non-valuables by default.
- Do not permanently modify scale or mass.
- Damage protection applies only while a valuable is detected inside the cart.
- Normal damage and value loss return after the valuable leaves the cart.
- Enemy kills must use the game's normal death flow so drops and rewards still happen.
- Avoid full-scene scans every frame.

## Implemented Slice

- `InfiniShrinkCart` implements Cart Guard by blocking verified value-loss breaks for valuables while `PhysGrabObjectImpactDetector.inCart` is true.
- Smooth shrinking, mass scaling, restoration, and enemy instakill are not implemented yet because they need a verified transform/state sync path and enemy death flow.
