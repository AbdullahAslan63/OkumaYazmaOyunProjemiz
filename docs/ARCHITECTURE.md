# Architecture

Unity 6000.5.3f1, 2D URP, uGUI + TextMeshPro. Targets: mobile and Windows interactive whiteboard.
Code and asset names are Turkish; keep public field/method names unchanged (scenes and Inspector bindings depend on them).

## Scene flow (Build Settings order)
```
AvatarOlusturmaEkrani ──Oyna──► LevelEkranı ──Level 1──► SepetOyunu ──Sonraki──► HarfSecmeOyunu
   (main menu)                 (level select) ──Level 2──► HarfSecmeOyunu ──Sonraki/AnaMenü──► LevelEkranı
```
- "Ana Menü" buttons in both mini games return to `LevelEkranı`.
- Transitions go through `SahneGecisi.Git(name)` / `GitEglenceli(name)` (fade). Do not call `SceneManager` directly.

## Key patterns
- **Runtime scene builders ("Kurucu")**: most UI is created/patched in `Awake` by code, not stored in scenes/prefabs.
  `AvatarSahneKurucu`, `LevelEkraniKurucu`, `SepetDemoKurucu`, `HarfSecmeSahneKurucu` (added at runtime by `HarfSecmeYoneticisi` if missing).
  Change layout in these scripts; scene edits may be overwritten at Play.
- **Singletons**: `static Instance` + `GarantiEt()` (create-if-missing). Persistent (DontDestroyOnLoad): `SesYoneticisi`, `SahneGecisi`, `AvatarYoneticisi`. Per-scene: `SepetOyunYoneticisi`, `HarfSecmeYoneticisi`, `OyunKarakteri`.
- **Editor menus** (`Oyun/...` in `_Scripts/Editor`, `_Scripts/Ortak/Editor`): one-shot scene setup, accessory auto-align, audio clip binding, TMP font creation.
- No asmdefs, no namespaces, no tests (everything in Assembly-CSharp). Input: both legacy Input and Input System active.

## Scripts (`Assets/_Scripts/`)
| Folder | Script | Responsibility |
|---|---|---|
| Avatar | `AvatarYoneticisi` | Selected animal/colour/accessory; PlayerPrefs `Avatar_*`; DDOL |
| | `AvatarGorunumu` (+Editor) | Renders animal + accessory with per-animal scale/offset |
| | `AvatarSecimEkrani`, `AvatarSahneKurucu` | Main menu: arrows to pick animal, Oyna, Çıkış |
| | `HayvanSecici`, `RenkSecici`, `AksesuarSecici`, `SecimVurgusu` | Legacy customization buttons (still referenced in scene; menu no longer customizes) |
| Ortak | `SesYoneticisi` | All audio: music per scene, `TiklamaSesiCal`, `DogruSesiCal`, `YanlisSesiCal`, `SoruPromptSesiCal`, `HarfSesiCal`, `ObjeSesiCal` (clip found by sprite name). Loaded from `Resources/SesYoneticisi` |
| | `SahneGecisi` | Fade transitions |
| | `GunesSayac` | 60 s timer: 15 rays × 4 s; `Baslat/Durdur/Duraklat/DevamEt`; shows seconds |
| | `SkorYoneticisi`, `SoruSecici`, `YildizHesaplayici`, `SeviyeIlerleme` | Score (`dogruPuan`), random letter w/o repeats, stars, best stars per level (`Yildiz_Seviye_N`) |
| | `GeriBildirimYoneticisi`, `OyunKarakteri`, `AvatarKutlama` | Tick/cross + particles; corner avatar reacting happy/sad |
| | `DuraklatmaMenusu` | In-level pause (Devam, Tekrar, Ana Menü) |
| | `LevelEkraniKurucu`, `SeviyeSecimEkrani`, `SesAcKapaButonu` | Level select (10 cards, 3–10 locked placeholders), music toggle |
| | `HarfObjeVerisi` | ScriptableObject: letter + object sprites |
| | `OrtamPariltilari`, `YumusakPariltiYardimcisi`, `ButonTiklamaSesi` | Ambient sparkles, halo sprites, button SFX |
| SepetOyunu | `SepetOyunYoneticisi` | Mini game 1 logic: timer, letter, 4 objects, drop evaluation, end screen |
| | `ObjeSurukleme` | Mouse/touch drag; returns to start if not dropped on balloon (tag `Balon`) |
| | `BalonKuyrugu`, `EgimliYazi`, `SepetDemoKurucu` | Balloon queue (1 active + 3 waiting), arched TMP text, scene builder |
| HarfSecmeOyunu | `HarfSecmeYoneticisi` | Mini game 2 logic: 4 options, timer, end screen |
| | `SecenekBalonu`, `HarfSecmeSahneKurucu` | Option balloon (rises from bottom), scene builder |

## Data & assets
- Letter data: 8 `HarfObjeVerisi` (A E I İ O Ö U Ü). Loaded at runtime from `Resources/Harfler`; an identical copy in `_Data/Harfler` is referenced by `HarfSecmeOyunu.unity` (keep in sync or unify).
- Audio: `_Audio/Objeler/<Harf>/` object names, `_Audio/SFX`, music in `Resources/Muzik`.
- Art: `_Art/Bolum1` = Sepet (level 1), `_Art/Bolum2` = HarfSecme (level 2), `_Art/Avatar`, `_Art/Leveller`.

## Known issues
- `LevelEkraniKurucu` loads sprites via `AssetDatabase` (Editor) and falls back to `Resources/Leveller/` in builds, which does not exist; volume icons use hard-coded `Assets/volume-*.png` paths. Verify in a player build.
- Duplicate `SesYoneticisi.prefab` (`Resources/` and `_Prefabs/Ortak/`).
- Obsolete API warnings: `FindObjectsSortMode`, `TMP_Text.enableWordWrapping`, `ContactFilter2D.NoFilter`.
