---
name: scene-prefab-conventions
description: Scenes, prefabs, Resources data and asset handling. Use before editing a scene or prefab, adding an asset, or changing letter/audio data.
---

# Scene and prefab conventions

## Scenes (`Assets/Scenes`, Build Settings order)
`AvatarOlusturmaEkrani` → `LevelEkranı` → `SepetOyunu` → `HarfSecmeOyunu`. Flow diagram: `docs/ARCHITECTURE.md`.
- Names are loaded by string: `LevelEkranı` has a dotless **ı**. Copy names exactly.
- `Assets/_Recovery/0.unity` is an editor crash-recovery leftover, not a game scene.
- Inspect a scene with MCP (`manage_scene` get_hierarchy, `find_gameobjects`), not by reading `.unity` YAML.
- Much of each scene is created at Play by its `*Kurucu`; an empty-looking scene in Edit mode is normal.

## Prefabs
- `Resources/SesYoneticisi.prefab` is the only audio prefab: the main menu scene holds an instance of it, and `SesYoneticisi.GarantiEt` loads it when a scene starts without one. Menu `Oyun/Ses ve Efektleri Bagla (Faz 9)` rewrites it.
- `_Prefabs/HarfSecmeOyunu/SecenekBalonu.prefab`: Level 2 option balloon.

## Data and assets
- Letters: 8 `HarfObjeVerisi` assets (A E I İ O Ö U Ü). Runtime loads `Resources/Harfler`; `HarfSecmeOyunu.unity` references the copy in `_Data/Harfler`. Change both together.
- Audio: object names in `_Audio/Objeler/<Harf>/` (clip name = sprite name without `_0`), SFX in `_Audio/SFX`, music in `Resources/Muzik`.
- Art: `_Art/Bolum1` (Sepet), `_Art/Bolum2` (HarfSecme), `_Art/Avatar`, `_Art/Leveller`.
- Runtime code loads art by path only through `GorselKatalogu.SpriteBul(yol)` (works in builds); a raw `AssetDatabase` or `Application.dataPath` load returns nothing in a player. New art outside `_Art/Avatar|Bolum1|Bolum2|Leveller`: add its folder to `GorselKataloguGuncelleyici.Klasorler`.
- Tag `Balon` marks the drop target in Level 1.

## Changing assets
- Move or rename inside Unity (or with `manage_asset`), so the `.meta` and GUID move along.
- Images, audio and models are stored in Git LFS (`.gitattributes`); `.unity` / `.prefab` merge with `unityyamlmerge`.
- After a scene or prefab change, save it through MCP (`manage_scene` save) and check `read_console`.
