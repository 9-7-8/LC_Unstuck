# Unstuck

![Lethal Company: made for v81](https://img.shields.io/badge/Lethal%20Company-made%20for%20v81-3f9b57?style=flat-square&labelColor=1d1f24)
[![needs: BepInEx 5](https://img.shields.io/badge/needs-BepInEx%205-3f9b57?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
![status: pre-release](https://img.shields.io/badge/status-pre--release-3f9b57?style=flat-square&labelColor=1d1f24)
[![licence: GPL-3.0](https://img.shields.io/badge/licence-GPL--3.0-3f9b57?style=flat-square&labelColor=1d1f24)](https://github.com/9-7-8/LC_Unstuck/blob/HEAD/LICENSE)

**Clipped into a wall? Wedged behind a pipe? Fell through the floor with a full bag of scrap?** Type `/stuck` in chat
and you are put back on the nearest solid ground you can walk from. No restarting the round, no leaving your loot behind.

## What you get

- **One chat command.** `/stuck` (or `/unstuck`). Nobody else sees the line.
- **Smart about where you land.** The nearest spot with a floor, room to stand and a walkable way to an entrance (or the
  ship), so you don't end up on a roof or in another sealed pocket.
- **Your side stays your side.** Stuck inside the facility, you stay inside; outside, you stay outside. Lighting and
  sound stay right.
- **In the ship too.** Stuck in the furniture on a moon? You are put back on your spawn spot.
- **Fair.** The host checks every request. Dead players, players a monster has hold of and players in a vehicle can't
  use it, it is off in orbit and while the ship lands or leaves, and there is a cooldown (30 seconds by default). The
  move causes no fall damage.

Fixes: stuck in a wall, clipped into the floor, fell under the map, stuck in geometry, stuck behind furniture, stuck in
the ship, can't move, trapped in an interior, lost loot to a glitch.

## What it needs

- Lethal Company v81 and BepInEx 5.
- **The host needs it.** Players who want to type `/stuck` need it too. Players without it still see a moved player
  arrive.
- Works with [LethalConfig](https://thunderstore.io/c/lethal-company/p/AinaVT/LethalConfig/) (settings in game) and
  LobbyCompatibility. Neither is required.

## Settings

In `BepInEx/config/nine78.unstuck.cfg`, or in LethalConfig's menu in game. Only the host's count, except `Enabled`.

- `Enabled` (on): on your game, whether `/stuck` works when you type it; on the host, whether the host accepts it.
- `CooldownSeconds` (30): the wait between two moves, per player.
- `SearchRadius` (20): how far to look for solid ground, in metres.
- `MainEntranceIfNoGround` (on): with no ground nearby, you are moved to the main entrance on your side.
- `AllowInShip` (on): `/stuck` in the landed ship moves you to your spawn spot. In orbit it is always off.

## Install

With a mod manager, or unzip the release into the game folder so the DLL lands in `BepInEx/plugins/Unstuck`.

## Known limits

- A spot next to a hazard (water, a mine) can still be chosen.
- On a modded moon or interior with no walkable map for monsters, you go to the main entrance instead.

## Testing

Built for v81 and checked in code. It has not been played in a game yet, alone or with a second player.

## Licence

GPL-3.0 ([LICENSE](https://github.com/9-7-8/LC_Unstuck/blob/HEAD/LICENSE)). Found a bug? Open an issue on
[GitHub](https://github.com/9-7-8/LC_Unstuck/issues).

Developer notes (how it works, the API for other mods): [DEVELOPERS.md](https://github.com/9-7-8/LC_Unstuck/blob/HEAD/DEVELOPERS.md).
