---
name: build-and-test
description: Compile check, Play-mode checklist and player-build check. Use after any change, before saying it works, and before a commit.
---

# Build and test

There are no automated tests. "Done" means: compiles clean, and the affected rows of the checklist below pass in Play mode.

## 1. Compile
1. MCP `refresh_unity`.
2. `read_console` (Error, then Warning). Done when there are no errors and no warnings (the console is warning-free).
3. With the editor closed only: `~/Unity/Hub/Editor/6000.5.3f1/Editor/Unity -batchmode -quit -projectPath . -logFile -`

## 2. Play checklist
Start from `AvatarOlusturmaEkrani`. Run the rows the change touches; run all of them before a release. Play mode can be driven with `manage_editor` play/stop, but taps and drags need the user: list the rows for them to check.

**Menu and level select**
- [ ] Portraits switch the character; arrows and the picker (tap a row's picture) change clothes; Kaydet and the Karakterlerim shelf work; the look survives a restart.
- [ ] Oyna fades to `LevelEkranı`; cards show best stars; levels 3–10 are locked; music toggle works.

**Both mini games**
- [ ] On open and on Tekrar: question prompt plays, then the sun timer starts (60 s, one ray per 4 s, seconds in the middle).
- [ ] Correct: +1, tick, object name sound, corner animal happy, particles. Wrong: cross, wrong sound, animal sad.
- [ ] Timer pauses during feedback; pause menu Devam / Tekrar / Ana Menü works.
- [ ] End screen: card, stars (0–1 → 1, 2–4 → 2, 5+ → 3), `Doğru: N`, three buttons. Best stars saved on the level card.

**Level 1 Sepet**
- [ ] Dragging (mouse and touch) onto the balloon: wrong goes back to its slot, correct brings the next letter; queue shows 3 waiting balloons.
- [ ] Sonraki Level opens `HarfSecmeOyunu`.

**Level 2 Harf Seçme**
- [ ] 4 balloons rise from the bottom; no letter appears before the prompt ends; wrong keeps the question, correct gives a new one.
- [ ] Sonraki Level opens `LevelEkranı`.

## 3. Player build (before a release)
The Editor hides `Resources` / `AssetDatabase` gaps (see Known issues in `docs/ARCHITECTURE.md`: level card sprites and volume icons). Player settings live in two places: global Player Settings and the Android build profile's override (see `docs/ARCHITECTURE.md`). Build for the target with `manage_build` or File → Build Profiles into `Build/`, then check that level select shows its card art and the volume icon.
