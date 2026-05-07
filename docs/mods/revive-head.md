# Revive Head

## Goal

Revive players when their head reaches the truck or extraction zone, depending on config.

## Features

- Revive when head reaches truck
- Revive when head reaches extraction zone
- Configurable revive health
- Optional revive cost or penalty
- Optional revive limit per level
- Clear behavior for late joiners and spectators

## Core Dependencies

- Player registry
- Cart/extraction zone detection if reusable
- Network sync helpers
- Host config sync
- Suite logger

## Design Rules

- Revival must use the game's normal revive flow where possible.
- Do not revive repeatedly from the same trigger.
- Revive limits reset at level start.
- Log failed revive attempts and missing player references.
