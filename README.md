# Echoes of Light (Remastered)

![Echoes of Light Remastered](images/cover.jpg)

A 2D action platformer made in Unity. It is a full remaster of **Echoes of Light**, a game first built as a university class project.

> In a village where the lamps burned with what people felt, one sorrow was never listened to. It grew cold and became **The Shade**, and the village forgot its songs, its names and each other. Only one lantern still remembered, and the one who carried it was called **Lior**.

The original game is in [EchoesOfLight_2DGame](https://github.com/UmiAsanagi/EchoesOfLight_2DGame). For the class project I built Level 2. This remaster rebuilds **both levels**, with new UI, art, animation, lighting and visual effects.

## Gameplay

- **Two levels, two bosses:** the Forest with the Guardian, then the Village with The Shade
- **Opening and ending cutscenes:** typed dialogue beats that you can skip
- **Lantern combat:** melee combos, light projectiles, dash and double jump
- **Block and parry (Q):** holding Q blocks attacks from the front and uses lantern energy. Pressing Q just before a hit lands parries it. A parry stuns the enemy for 2 seconds and sends arrows and dark bolts back.
- **Five enemy types:** Moti, Perisai (shield), Pemanah (archer), Dimling and Gagak (crow), each with its own patrol, chase and attack logic
- **Three-phase boss fight:** The Shade has thrusts, combos, dark bolts, plunges, shockwaves and a stalactite rain. Each time you lose, Lior's attack goes up 15%, to a maximum of 60%, so the fight gets easier.
- **Environmental puzzles:** braziers, puzzle gates, crumbling floors, falling spikes, wind zones and moving platforms
- **Pickups:** echoes, health, and the Double Jump and Dash abilities
- **Save system:** checkpoints and save/continue from the main menu

## Technical highlights

- **Data-driven levels:** each level map is stored as JSON in `Data/`. An editor tool (`Editor/RemasterBuilder.cs`, menu **Echoes > Rebuild Remaster**) generates all seven scenes and every prefab from that data.
- **Custom 2D lighting:** `EchoLighting` together with the `Composite`, `Fog`, `Lava`, `Additive` and `SpriteFx` shaders gives the dark, lantern-lit look.
- **Game feel:** coyote time, jump buffering, hit-stop (`TimeFx`), after-images on dash, screen shake (`CameraRig`), shockwaves and stun stars
- **Clean structure:** one class per file, a shared `IHittable`/`IStunnable` interface for combat, `HitInfo` for damage data, and a central `AudioHub` and `Vfx` hub
- **Custom input layer** (`GameInput`) that shows on-screen key prompts in the HUD
- Code comments are written in Malay.

## What's in this repo

| Folder | Contents |
|---|---|
| `Scripts/` | 68 gameplay scripts: player, enemies, bosses, cutscenes, UI, save and effects |
| `Editor/` | `RemasterBuilder`, which builds the scenes and prefabs from the JSON data |
| `Data/` | Level maps and the asset manifest (JSON) |
| `Shaders/` | Custom sprite, lighting, fog and lava shaders |

Art, audio and third-party asset packs are not included, so this repo will not open as a complete Unity project. It is here to show the code.

**Built with:** Unity 2022.3.61f1 and C#

## Credits

- Lior: *Martial Hero* asset pack. Enemies and survivors: *Hero and Opponents* pack. Crow and rabbit: *SunnyLand Artwork*. Colours and effects were reworked for the remaster.
- Backgrounds, tiles, props, villagers, UI, music and sound were made for this version.
- Fonts: Cinzel and Alegreya Sans (SIL Open Font License)

Made by **Hasif** ([UmiAsanagi](https://github.com/UmiAsanagi))
