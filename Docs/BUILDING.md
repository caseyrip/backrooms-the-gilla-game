# Building for iPhone and Android

## Requirements
- Unity 2022.3 LTS
- Android: SDK/NDK via Unity Hub, Vulkan or OpenGL ES 3.2
- iOS: macOS, Xcode, Apple Developer account

## Steps
1. Open the repository root in Unity Hub.
2. Unity resolves packages in `Packages/manifest.json`.
3. Open `Assets/Scenes/Main.unity`.
4. Set **Player Settings > Other Settings > Target Minimum iOS** to iOS 13 or newer.
5. Enable **Arm64** and set scripting backend to IL2CPP.
6. Android: set target architecture Arm64, IL2CPP, API level 33+.

## LAN multiplayer
The prototype host listens on UDP 7777. Ensure firewall rules allow port 7777 and devices share a network. Replace `127.0.0.1` joining with the host IP in `PrivateLobby.Join()` for a real LAN test.

## Production multiplayer
For Internet play, use Unity Lobby and Relay instead of local UDP. This repository includes Netcode foundations and private lobby-code UI, but cloud services require Unity project IDs and authentication credentials.
