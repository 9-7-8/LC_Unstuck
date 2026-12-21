# Unstuck

![Lethal Company: made for v81](https://img.shields.io/badge/Lethal%20Company-made%20for%20v81-3f9b57?style=flat-square&labelColor=1d1f24)
[![needs: BepInEx 5](https://img.shields.io/badge/needs-BepInEx%205-3f9b57?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
![status: pre-release](https://img.shields.io/badge/status-pre--release-3f9b57?style=flat-square&labelColor=1d1f24)
[![licence: GPL-3.0](https://img.shields.io/badge/licence-GPL--3.0-3f9b57?style=flat-square&labelColor=1d1f24)](https://github.com/9-7-8/LC_Unstuck/blob/HEAD/LICENSE)

**Clipped into a wall? Wedged behind a pipe? Fell through the floor with a full bag of scrap?** Type `/stuck` in chat
and you're put back on the nearest solid ground you can walk from. No restarting the round, no leaving your loot behind.

## Why install it

- **One chat command.** `/stuck` (or `/unstuck`). Nobody else sees the line.
- **Smart about where you land.** The nearest spot with a floor, room to stand and a walkable way to an entrance (or the
  ship), so you never end up on a roof or in another sealed pocket.
- **Your side stays your side.** Stuck inside the facility, you stay inside; outside, you stay outside. Lighting, sound
  and the inside/outside state stay right.
- **In the ship too.** Stuck in the furniture on a moon? You're put back on your spawn spot. (Not in orbit.)
- **Fair.** The host checks every request: dead players, players a monster has hold of, and players in a vehicle can't use
  it, it's off in orbit, and there's a cooldown (30 s by default). No fall damage from the move.

## Problems this fixes

Stuck in a wall, clipped into the floor, fell under the map, stuck in geometry, stuck behind furniture, stuck in the
ship, unstuck command, can't move, trapped in an interior, lost loot to a glitch.

## Settings

All in LethalConfig, changeable in game. Only the host's count, except `Enabled`.

- `Enabled`: on your game, whether `/stuck` works when you type it; on the host, whether the host accepts it.
- `CooldownSeconds` (30): the wait between two moves, per player.
- `SearchRadius` (20 m): how far to look for solid ground.
- `MainEntranceIfNoGround` (on): no ground nearby, so you're moved to the main entrance on your side.
- `AllowInShip` (on): `/stuck` in the landed ship moves you to your spawn spot. In orbit it's always off.

## Playing together

**The host needs it.** Players who want to type `/stuck` need it too. Players without it still see a moved player
arrive (they glide there instead of jumping).

## Testing

Built for v81 and checked in code. Not yet played in a game: this is a pre-release.

Found a bug? Open an issue on [GitHub](https://github.com/9-7-8/LC_Unstuck/issues).
