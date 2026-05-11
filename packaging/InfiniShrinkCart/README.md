# InfiniShrinkCart

Smoothly shrink valuables in the C.A.R.T., protect their value, and crush enemies nearby.

## Overview

InfiniShrinkCart automatically scales down valuables placed in the C.A.R.T. based on their game-defined size category, freeing up space for more loot. Items restore to full size when removed, and Cart Guard blocks all impact-related value loss while items sit inside. An optional enemy instakill feature eliminates any enemy that wanders too close to the cart.

## Features

- Smooth per-frame scaling animation for valuables placed in the cart
- Per-tier scale targets: Tiny, Small, Medium, Big, Wide, Tall, and Very Tall
- Items restore to their original size when removed from the cart
- Cart Guard blocks value loss from Break, BreakRPC, and DollarValueSetRPC while items are in the cart
- Configurable cart mass multiplier -- make the loaded cart easier or harder to push
- Enemy instakill with a configurable kill radius around the cart
- C.A.R.T. Cannon and C.A.R.T. Laser are excluded from scaling

## Configuration

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `Enabled` | `true` | -- | Master toggle for the mod |
| `CartGuard` | `true` | -- | Prevent value loss for items inside the cart |
| `ScaleTiny` | `0.90` | 0.1 - 1 | Scale target for Tiny valuables |
| `ScaleSmall` | `0.80` | 0.1 - 1 | Scale target for Small valuables |
| `ScaleMedium` | `0.55` | 0.1 - 1 | Scale target for Medium valuables |
| `ScaleBig` | `0.20` | 0.1 - 1 | Scale target for Big valuables |
| `ScaleWide` | `0.25` | 0.1 - 1 | Scale target for Wide valuables |
| `ScaleTall` | `0.20` | 0.1 - 1 | Scale target for Tall valuables |
| `ScaleVeryTall` | `0.15` | 0.1 - 1 | Scale target for Very Tall valuables |
| `ScaleFallback` | `0.60` | 0.1 - 1 | Scale target for uncategorized valuables |
| `ScaleSpeedPerSecond` | `0.45` | 0.1 - 20 | How fast objects scale down and restore |
| `CartMassMultiplier` | `1.0` | 0.1 - 3 | Mass multiplier for items in the cart |
| `EnemyInstakill` | `true` | -- | Kill enemies in or near the cart |
| `EnemyKillRadius` | `3.0` | 0 - 15 | Radius around the cart for enemy instakill |

## How It Works

When a valuable enters `PhysGrabCart.itemsInCart`, the mod resolves its size category from the game's `ValuablePresets` (Tiny through Very Tall) and smoothly lerps its local scale toward the configured target at `ScaleSpeedPerSecond`. Removing the item from the cart reverses the animation back to its original scale. Cart Guard patches `Break`, `BreakRPC`, and `DollarValueSetRPC` to no-op while `PhysGrabObjectImpactDetector.inCart` is true, preventing any value loss from impacts. Enemy instakill checks for enemies within `EnemyKillRadius` of the cart and sets their health to zero, triggering the full death sequence including orb drops.

## Compatibility

- **Scaling** is client-side -- each player sees the shrink animation locally
- **Enemy instakill** is host-only -- the host's game instance handles enemy health
- **Cart Guard** runs on every client to block local value-loss calls
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [InfiniCore](https://thunderstore.io/c/repo/p/NAinfini/InfiniCore/)
