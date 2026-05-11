# Shrink Cart

Shrinks objects placed in the C.A.R.T based on their game size category, with configurable mass scaling and enemy instakill.

## Configuration

| Key | Description |
|-----|-------------|
| `Enabled` | Toggle the mod on/off |
| `CartGuard` | Block value-loss breaks for valuables while in cart |
| `OnlyValuables` | Only shrink valuables (skip non-valuable objects) |
| `ScaleTiny` | Scale multiplier for Tiny valuables |
| `ScaleSmall` | Scale multiplier for Small valuables |
| `ScaleMedium` | Scale multiplier for Medium valuables |
| `ScaleBig` | Scale multiplier for Big valuables |
| `ScaleWide` | Scale multiplier for Wide valuables |
| `ScaleTall` | Scale multiplier for Tall valuables |
| `ScaleVeryTall` | Scale multiplier for Very Tall valuables |
| `ScaleFallback` | Scale multiplier for uncategorized items |
| `ScaleSpeedPerSecond` | How fast objects scale down/up |
| `CartMassMultiplier` | Mass multiplier for all items in cart |
| `EnemyInstakill` | Kill enemies placed in the cart |
| `EnemyKillCooldownSeconds` | Cooldown between enemy kills |

## Behavior

- Resolves item size category from the game's `LevelValuables` presets (Tiny, Small, Medium, Big, Wide, Tall, VeryTall).
- Tracks objects in `PhysGrabCart.itemsInCart` and smoothly scales them toward the configured multiplier for their category.
- Restores original scale after objects leave the cart.
- Cart Guard blocks verified value-loss breaks while `PhysGrabObjectImpactDetector.inCart` is true.
- Cart mass multiplier uses `PhysGrabObject.OverrideMass` and `ResetMass` when the multiplier differs from 1.
- Enemy instakill sets health to zero and calls `EnemyHealth.Death()` for enemies detected in cart, triggering the full death sequence including orb drops.
