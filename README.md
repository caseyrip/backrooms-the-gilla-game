# BACKROOMS: THE GILLA GAME

A mobile-first Unity 2022 LTS vertical slice: procedurally generated Backrooms corridors, first-person controls, stamina, flashlight battery, inventory, keys, hide spots, an intelligent monster, escape objective, save progression, and LAN multiplayer infrastructure.

## Open in Unity
1. Install Unity 2022.3 LTS with Android and iOS Build Support.
2. Open this repository folder as a Unity project.
3. Open `Assets/Scenes/Main.unity` after generating it through the bootstrapped scene, or use the Play mode entry script.
4. On Android/iOS, open the game scene and build from `File > Build Settings`.

> Rendering, networking, and enemy assets are intentionally runtime-generated so the repository remains lightweight.

## Controls
- Left joystick: move
- Right-side buttons: sprint, crouch, jump, interact
- Drag the right side of the screen to look

## Multiplayer
- Uses Unity Netcode for GameObjects.
- The lobby UI supports Host, Join, private lobby codes, and a 2–8 player limit.
- LAN host/join requires devices to be on the same network. Relay/cloud matchmaking is an integration point for a published build.

## Documentation
- `Docs/BUILDING.md`
- `Docs/GAME_DESIGN.md`
