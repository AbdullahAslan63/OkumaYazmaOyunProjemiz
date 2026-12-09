---
name: unity-scripting
description: C# conventions for this project. Use before writing or editing any script in Assets/_Scripts.
---

# Unity scripting conventions

Architecture overview and the script table live in `docs/ARCHITECTURE.md`; folder and naming rules live in `CLAUDE.md`. This file adds the coding patterns.

## Patterns already in the code: follow them
- **Singleton + `GarantiEt()`**: `public static X Instance` plus a static `GarantiEt()` that finds or creates the object (see `SesYoneticisi.GarantiEt`). Persistent ones call `DontDestroyOnLoad`. A new manager gets the same shape.
- **Fill-missing builders**: `*Kurucu` and private `...GarantiEt()` helpers check each Inspector field and create a component or object only when it is `null` (`HarfSecmeSahneKurucu`: `yonetici.soruSecici != null ? ... : AddComponent`). A value set in the Inspector wins; code fills only gaps.
- **Audio**: call `SesYoneticisi` methods (`TiklamaSesiCal`, `DogruSesiCal`, `YanlisSesiCal`, `SoruPromptSesiCal`, `HarfSesiCal`, `ObjeSesiCal`). Object clips are matched by sprite name (`elma_0` → `elma`).
- **Scene change**: `SahneGecisi.Git(name)` or `GitEglenceli(name)`.
- **Timer**: `GunesSayac.Baslat/Durdur/Duraklat/DevamEt`; pause it during feedback.
- **Input**: both Input System and legacy are on. Guard UI input modules with `#if ENABLE_INPUT_SYSTEM` like `HarfSecmeSahneKurucu`.
- **Lookups**: `FindAnyObjectByType<T>()` (used across the code).

## Style
- New identifiers in Turkish, matching neighbours (`Baslat`, `Goster`, `...GarantiEt`). Comments in Turkish.
- One script per responsibility, per mini game; no shared framework (see Scope note in `docs/GAME_DESIGN.md`).
- No asmdefs or namespaces: everything compiles into Assembly-CSharp.
- Editor-only code (`AssetDatabase`, `MenuItem`) goes in an `Editor/` folder or inside `#if UNITY_EDITOR`. Runtime loading uses `Resources`.

## Before finishing a script change
1. Verify any Unity API you are unsure of with `unity_reflect` / `unity_docs` (Unity 6000.5: use `FindObjectsByType<T>()` without a sort mode, `textWrappingMode = TextWrappingModes.NoWrap`, `ContactFilter2D.noFilter`).
2. `refresh_unity`, then `read_console` until there are no compile errors.
