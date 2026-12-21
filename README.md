# Unstuck

A Lethal Company (v81) BepInEx mod: a `/stuck` chat command anyone can use. The host moves the player who typed it to the
nearest solid ground they can walk from: a navmesh point near them, outside or inside the facility, or their spawn spot
when they're in the ship.

- **Status:** 0.1.1, GitHub pre-release (2026-12-20; 0.1.0 the same day). Builds; not yet run in the game. Not on Thunderstore.
- **Store page text:** [`release/README.md`](release/README.md).
- **Licence:** GPL-3.0.
- **Install:** the host needs it; every player who wants to type `/stuck` needs it.

## What happens on `/stuck`

1. **Chat** (`Chat.cs`): a prefix on `HUDManager.SubmitChat_performed` sees `/stuck` or `/unstuck` (any case), empties the
   chat box before the game sends it (the game sends nothing for an empty line and just closes the chat), and asks the
   host. Dead players: the chat is closed and a tip says they can't (the game itself won't let dead players open chat,
   so this only happens when they died while typing).
2. **Ask** (`Net.cs`): a guest sends the named message `nine78.unstuck.ask` with its own position of its player (more exact
   than the host's copy). The host's own request is handled directly. If nothing comes back in 5 s, a tip says the host
   needs Unstuck.
3. **Host check** (`Host.cs`), in order: the host's `Enabled`; the player is alive and controlled; no monster has hold of
   them (`inAnimationWithEnemy`); not in a vehicle (`inVehicleAnimation`); the ship isn't landing or taking off
   (`shipIsLeaving`, or neither `inShipPhase` nor `shipHasLanded`); not in orbit (`inShipPhase`: always turned down, `InOrbit`); `AllowInShip` when in the landed ship; vetoes from other
   mods (`Api.AddVeto`); the per-player cooldown (`CooldownSeconds`, real time, counted from the last move; a turned-down
   request doesn't start it). The asking game's position is used if it's within 10 m of the host's copy, otherwise the
   host's copy. A turned-down request gets `nine78.unstuck.no` with the reason (and the seconds left on a cooldown).
4. **Where to** (`Finder.cs`):
   - **In the landed ship** (`isInHangarShipRoom`, or `isInElevator` inside `shipInnerRoomBounds`; orbit never gets here): the game's
     own `StartOfRound.GetPlayerSpawnPosition(player)`, which picks a free spawn spot.
   - **Elsewhere:** navmesh points around the player (`NavMesh.SamplePosition` at the player, above and below, and in
     8 directions on rings out to `SearchRadius`), nearest first. A point wins when it's standable (a ray down from 1 m
     above hits a floor no steeper than about 53 degrees, on `collidersAndRoomMaskAndDefault`, and the player's capsule fits
     above it) and reachable (`NavMesh.CalculatePath` reaches an entrance's standing point on the player's side: the main
     entrance and fire exits, plus the ship's door outside). Up to 16 path checks. Because outside and inside navmeshes
     only meet through the entrance teleports, the path check also keeps the player on their own side.
   - Outside, a winning point inside the ship's room makes the player "in the ship".
   - **Nothing found:** with `MainEntranceIfNoGround`, the main entrance's standing point on the player's side (outside
     with no entrance, as at the Company: the ship spawn spot); otherwise turned down.
5. **Move** (`Mover.cs`), on every game (the host's first, then `nine78.unstuck.move` to every guest; a move is only taken
   from the host): fall speed and fall damage state cleared (`averageVelocity`, `velocityLastFrame`, `fallValue`,
   `fallValueUncapped`, `takingFallDamage`); `isInElevator`, `isInHangarShipRoom`, `isInsideFactory` set, and
   `isInFactory` on every carried item; then `PlayerControllerB.TeleportPlayer`. When the side changed: the held item's
   ship flags (`SetItemInElevator`), the reverb (the game's ship preset 3, the main entrance's preset for inside or
   outside, preset 2 inside as the inverse teleporter uses), `SetPlayerSafeInShip` for the ship, and
   `UpdatePlayerVoiceEffects`. On the moved player's own game: `TimeOfDay.insideLighting` and
   `SetInsideLightingDimness`, and the tip. The player's own game is what really moves them (players own their
   position); the others jump them there instead of letting them glide.

Answers show as the game's own tip pop-up with the header "Unstuck" (style book: notifications), warnings in red.

## Game methods it patches

| Method | Kind | Why |
|---|---|---|
| `HUDManager.SubmitChat_performed` | prefix | Take `/stuck` out of the chat box and ask the host |
| `StartOfRound.Start` | postfix | Register the three named messages; clear cooldowns |

It calls, never patches: `PlayerControllerB.TeleportPlayer`, `SetItemInElevator`, `StartOfRound.GetPlayerSpawnPosition`,
`SetPlayerSafeInShip`, `UpdatePlayerVoiceEffects`, `AudioReverbTrigger.ChangeAudioReverbForPlayer`,
`TimeOfDay.SetInsideLightingDimness`, `HUDManager.DisplayTip`.

## Settings (`BepInEx/config/nine78.unstuck.cfg`, all live in LethalConfig)

| Section | Key | Default | Whose | What it does |
|---|---|---|---|---|
| General | Enabled | true | each game | Your `/stuck` works (off: the line is normal chat); on the host, whether it accepts requests |
| General | CooldownSeconds | 30 (0-600) | host | Wait between two moves per player |
| General | SearchRadius | 20 (5-60) | host | How far to look for solid ground, in metres |
| General | MainEntranceIfNoGround | true | host | No ground nearby: move to the main entrance on the player's side |
| General | AllowInShip | true | host | In the landed ship: move to the player's spawn spot. Orbit is always turned down |

## API (`UnstuckMod.Api`)

Soft-depend on `nine78.unstuck`.

- `event Action<PlayerControllerB, Vector3, Vector3> Moved`: on every game after a move (player, from, to).
- `AddVeto(Func<PlayerControllerB, string>)` / `RemoveVeto`: host only; return a reason to turn a request down, null to allow.
- `bool Request()`: ask for the local player, as typing `/stuck` does.

LobbyCompatibility: registered as `ClientOptional` (the host needs it), version strictness Minor.

## Known limits

- Navmesh points are where monsters can walk, so they're solid and connected; a spot next to a hazard (water, a mine) can
  still be chosen. The cooldown limits using it as a shortcut.
- A modded interior or moon without a navmesh gives no candidates: the player goes to the main entrance (or is turned down
  with `MainEntranceIfNoGround` off).
- Inside the facility, the game's room culling follows the player's position; a move of a few metres stays within it.

## Building

`dotnet build -c Release src/Unstuck`, with the game's managed folder and a profile that has LethalConfig,
LobbyCompatibility and BepInEx core as `-p:GameManaged=...` and `-p:Pack=...` (a git-ignored `Directory.Build.rsp` works).
`python -I tools/package_release.py` builds, checks the release DLL has no test code, and makes
`release/Unstuck-<version>.zip`. `python -I tools/make_icon.py` draws the icon. `python -I tools/check_private.py <files>`
scans for private strings.

## Testing

Debug build only: type `/stuck selftest` in chat as the host. In orbit it checks the host turns `/stuck` down as `InOrbit`. Landed, the finder runs from 30 spots around you (in the
floor, in the air, inside walls) and checks each answer is solid ground on your side within the radius, or the main
entrance. Log lines start `UNSTUCK TEST`; nobody is moved.

| Date | Run | Result |
|---|---|---|
| 2026-12-20 | 0.1.0 Release and Debug builds | Build clean, no warnings. Not yet run in the game. |
| 2026-12-20 | 0.1.1 Release and Debug builds | Build clean, no warnings. Not yet run in the game. |
