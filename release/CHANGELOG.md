# Changelog

## 0.1.1
- `/stuck` is turned down in orbit, with the tip "Not in orbit. /stuck works once the ship has landed." In the landed ship it still moves you to your spawn spot.
- `AllowInShip` now covers only the landed ship (orbit is always off). Same key and default, so existing cfg files need no change.

## 0.1.0
- First version: type `/stuck` (or `/unstuck`) in chat and the host moves you to the nearest solid ground you can walk from: a navmesh spot near you with a floor and room to stand, on your own side (outside, or inside the facility), with a walkable path to an entrance on that side (or the ship). The line isn't sent to chat.
- In the ship (landed or in orbit): you're moved to your own spawn spot in the ship.
- No ground within `SearchRadius` (20 m): you're moved to the main entrance on your side (setting `MainEntranceIfNoGround`).
- The host checks every request: not for dead players, players a monster has hold of, players in a vehicle, or while the ship is landing or taking off; a 30 s cooldown per player (`CooldownSeconds`).
- Inside/outside, lighting, reverb and voice effects stay right; no fall damage from the move.
- LethalConfig and LobbyCompatibility support (soft). An API for other mods: `UnstuckMod.Api` (Moved event, vetoes, Request).
