# Oficina Indie – Projeto Survivors

A 2D top-down survivors-like made in Unity.

## Unity version
**Unity 6000.3.9f1**, Universal 2D (URP + 2D Renderer).

## How to run
1. Clone the repo (Git LFS is required: `git lfs install` before cloning).
2. Open the project folder in Unity Hub with **6000.3.9f1**.
3. Open `Assets/_Project/Scenes/Game.unity` and press Play.

## Controls
| Action | Keyboard | Gamepad |
|---|---|---|
| Move | WASD / Arrow keys | Left stick |

Shooting is automatic (aims at the nearest enemy).

## Folder overview
```
Assets/
├── _Project/        everything made for this game
│   ├── Art/         sprites, tilemaps (tiles + palettes), animations, VFX
│   ├── Audio/
│   ├── Data/        ScriptableObject assets (SO_*)
│   ├── Input/       .inputactions
│   ├── Prefabs/
│   ├── Scenes/      Bootstrap, MainMenu, Game, _Sandbox/
│   ├── Scripts/     Runtime/ (MyGame.Runtime.asmdef), Editor/ (MyGame.Editor.asmdef)
│   └── Settings/    URP assets, 2D Renderer, volume profiles
├── Plugins/         third-party code
└── ThirdParty/      downloaded art/audio packs (never edited in place)
Docs/                GDD, notes, TODO, Specs/{Active,Archived}
```

Project rules: [RULES.md](RULES.md). Setup checklist: [ProjectSetup.md](ProjectSetup.md).
