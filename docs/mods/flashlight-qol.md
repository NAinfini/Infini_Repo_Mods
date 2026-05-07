# Flashlight QoL

## Goal

Improve flashlight usefulness with configurable lighting behavior while keeping state handling multiplayer-safe.

## Features

- Configurable flashlight brightness
- Configurable flashlight range
- Configurable flashlight intensity
- Optional battery or usage behavior if the game supports it
- Multiplayer-safe state handling

## Core Dependencies

- Player registry
- Host config sync
- Network sync helpers, if flashlight state needs syncing
- Suite logger

## Design Rules

- Lighting changes should be local unless gameplay state needs sync.
- Do not create unnecessary network traffic for purely visual settings.
- Battery or usage changes must be explicit and configurable.
- Log unsupported flashlight hooks clearly.
