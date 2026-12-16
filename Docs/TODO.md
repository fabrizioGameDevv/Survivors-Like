# TODO

Follow-ups from the project restructure (each needs its own spec):

- [ ] Replace `FindGameObjectWithTag` / `FindGameObjectsWithTag` (EnemyBehavior, EnemyStats, HUDManager, UpgradeStatsManager, BasicProjectile) with serialized refs / events.
- [ ] `PlayerStats` references UI and Core directly: switch to events so the UI listens to the player.
- [ ] Object pooling for enemies and projectiles; spawn them under `_Dynamic`.
- [ ] Assign physics layers (Player, Enemy, PlayerProjectile, Pickup, Wall) and sorting layers to objects/prefabs.
- [ ] Bootstrap scene: move singletons there with `DontDestroyOnLoad`, then enable Bootstrap/MainMenu in Build Settings.
- [ ] Fix the 100 PPU / Bilinear tilesets (walls, water, clouds) to match the project PPU (8).
- [ ] Sprite import Preset, Sprite Atlas, Pixel Perfect Camera.
