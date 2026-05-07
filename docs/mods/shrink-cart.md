# Shrink Cart

## Goal

Shrink valuables while they are inside a C.A.R.T so hauling is easier without permanently modifying objects or breaking cart tools.

## Target Features

- Smooth valuable scaling inside C.A.R.T
- Safe minimum and maximum scale limits
- Gradual restoration after leaving cart
- Valuable-only shrinking by default
- Configurable shrink amount, speed, delay, and limits
- Optional mass scaling with clamps
- Per-valuable override support
- Modded valuable support if possible
- Prevent valuables in cart from taking damage or losing value
- Enemy instakill inside cart through the verified `EnemyHealth.Death` flow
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
- `InfiniShrinkCart` smoothly scales valuables detected in `PhysGrabCart.itemsInCart` and restores their original scale after they leave the cart.
- Optional mass scaling is implemented through the game's verified `PhysGrabObject.OverrideMass` and `ResetMass` APIs.
- Enemy instakill is implemented for enemies detected in `PhysGrabCart.itemsInCart` by calling the game's verified `EnemyHealth.Death(Vector3)` method.
