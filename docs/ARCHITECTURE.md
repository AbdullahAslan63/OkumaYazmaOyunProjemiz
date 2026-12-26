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
- **Editor menus** (`Oyun/...` in `_Scripts/Editor`, `_Scripts/Ortak/Editor`): one-shot scene setup, audio clip binding, TMP font creation.
- No asmdefs, no namespaces (everything in Assembly-CSharp / Assembly-CSharp-Editor). Input: both legacy Input and Input System active.
- **Tests**: EditMode tests in `_Scripts/Editor/Testler/` (~120 tests, 1 explicit screenshot test skipped). Run `tools/gece/unity-run.sh all` with the editor closed. Where Unity cannot run (sandbox, no licence) use `tools/gece/derle-kontrol.sh`: compiles the runtime code with Unity's own Roslyn (syntax/type/API errors only). `KorumaTesti` compares the project to `docs/gece/baseline.json` (build scenes, `ToplamSeviye`, playable level count); after an intentional change run `python3 tools/gece/baseline.py`.

## Scripts (`Assets/_Scripts/`)
| Folder | Script | Responsibility |
|---|---|---|
| Avatar | `Gardirop` | Plain static rules: 8 characters, catalog, gender / headscarf / dress rules, layer order, per-character fit table (`ayarlar`: scale + offset per `character/slot/item`). Returns Resources paths |
| | `GardiropDefteri` | Per-character clothes + 8 saved looks; one JSON string in PlayerPrefs `Gardirop_Defter` |
| | `AvatarYoneticisi` | Selected character (`Avatar_Hayvan`), expression, the defter; DDOL |
| | `AvatarGorunumu` | World-space layered `SpriteRenderer`s under a `SortingGroup` (menu 10, games 7) |
| | `KarakterResmi` | Same layers as UI `Image`s (portraits, shelf, level screen head) |
| | `AvatarSecimEkrani`, `AvatarSahneKurucu`, `KayitRafi` | Main menu: clothing rows, portrait strip, save heart, shelf panel, BAŞLA, Çıkış. Palette, sizes and shared pieces (`Cerceve`, `Dugme`…) live in `AvatarSahneKurucu` |
| | `ParcaSecici` | Picker opened by tapping a row's picture: all items of that slot in a 3×3 grid over the side panel |
| Ortak | `SesYoneticisi` | All audio: music per scene, `TiklamaSesiCal`, `DogruSesiCal`, `YanlisSesiCal`, `SoruPromptSesiCal`, `HarfSesiCal`, `ObjeSesiCal` (clip found by sprite name). Loaded from `Resources/SesYoneticisi` |
| | `SahneGecisi` | Fade transitions |
| | `GunesSayac` | 60 s timer: 15 rays × 4 s; `Baslat/Durdur/Duraklat/DevamEt`; shows seconds |
| | `GunesSayacKurucu` | Shared builder: `BulVeyaKur` uses the scene-saved sayac (both game scenes), else builds it; sprites `Resources/UI/Sekiller/GunesSayac_{Gunes,Isin}.png` (baked by Oyun → UI Sekillerini PNG Olarak Yaz; scene placement: Oyun → Gunes Sayacini Sahnede Kur) |
| | `SkorYoneticisi`, `SoruSecici`, `YildizHesaplayici`, `SeviyeIlerleme` | Score (`dogruPuan`), random letter w/o repeats, stars, best stars per level (`Yildiz_Seviye_N`) |
| | `GeriBildirimYoneticisi`, `OyunKarakteri`, `AvatarKutlama` | Tick/cross + particles; corner avatar reacting happy/sad |
| | `DuraklatmaMenusu` | In-level pause (Ana Menü | Yeniden Başla | Devam) |
| | `SonucButonSatiri`, `SonucButonlari` | Shared end/pause button row (single builder, fixed order, big ringed colour buttons); 0 stars hides Next, enlarges Retry and centres the two left |
| | `SonucKarti`, `SonucEkraniAnimasyonu` | Shared end-of-level card for both mini games (HarfSecme: saved in the scene and bound by name, rebuilt only if missing — menu Oyun → Bitis Kartini Sahnede Kur; Sepet: `SepetCanvas/BitisPaneli` saved in the scene and bound via `SonucKarti.SahnedenBagla`, rebuilt by `SepetDemoKurucu` only if missing — menu Oyun → Bitis Kartini Sahnede Kur (Sepet); keeps the child names `BitisKart`, `BitisTebrik`, `BitisSkor`, `Yildizlar`, `ButonSatiri`) and its idle/pop-in animation (unscaled time; rotation/position only) |
| | `UiSekilleri` | Crisp UI shapes: 9-sliced rounded rect (`YuvarlakKoseUygula`), circle, sun rays, plain white. Loaded from baked PNGs in `Assets/_Art/Ortak/Resources/UI/Sekiller` (regenerate: menu Oyun → UI Sekillerini PNG Olarak Yaz, `Editor/UiSekilleriBake.cs`); code-drawn fallback. Scene-saved UI must use these assets, never runtime sprites |
| | `DokununcaTekrarla` | Tap-to-replay for the question letter: UI (`IPointerClickHandler`) or collider (`OnMouseUpAsButton`); asks a `Func<bool>` (manager's `SoruyuTekrarla`), 1 s cooldown, ignored while paused |
| | `GeriTusu` | Android Back / Escape presses the button it sits on if visible and interactable (pause → pause, menu Devam → resume, map back); one button per frame |
| | `LevelEkraniKurucu`, `SeviyeSecimEkrani` | Level select builder: sun + 10 planets, each a chapter (no cards). `HedefSahne(1/2)` still maps mini game 1/2 to its scene; mini game 2 stays locked until mini game 1 has ≥1 star |
| | `UzayBolumleri`, `HarfRenkPaleti`, `BolumOdakGorunumu` | Chapter data (stop 0 = sun "Sesli Harfler", stop 1 = Mercury "AN-ET-İL", rest locked); WCAG ≥4.5 letter colours per body colour; zoomed-in layer (scattered letters + orbiting mini-game satellites) |
| | `GezegenSecimi`, `UzayAnimasyonu`, `UzaySpriteUretici` | Space theme of level select: drag/snap carousel over stops (0 = sun), zoom-in/out focus (`OdagaGir/OdaktanCik`, `DonusOdakDurak` re-opens the chapter after a mini game), opening animation state machine (A→E, unscaled time), PNG sprites from `_Art/Leveller/Uzay` with code-drawn fallback + starfield layers |
| | `SesYoneticisi` (space SFX) | `UzayYaklasSesiCal/UzayUzaklasSesiCal/HarfSacilmaSesiCal/UyduBelirSesiCal/KilitliSesiCal`; clips fall back to `Resources/Ses/Uzay/*.wav` (made by `tools/gece/ses-uret.py`, stdlib only) |
| | `OyunFontu` | Single font (Nunito Bold TMP asset `Resources/Fonts/OyunFontu`); `Al/Uygula/Kontur` helpers. Never set `outlineWidth` directly |
| | `OyunLogosu`, `YayliYazi` | Main-menu logo: emblem + gradient/outlined/shadowed TMP title bent on an arc |
| | `GuvenliAlan` | Root rect of the main menu; insets both sides equally by the larger `Screen.safeArea` margin |
| | `AyarlarMenusu`, `SesAcKapaButonu` | Gear + settings panel (music toggle; state in `SesYoneticisi`, PlayerPrefs `SesKapali`) |
| | `HarfObjeVerisi` | ScriptableObject: letter + object sprites |
| | `OrtamPariltilari`, `YumusakPariltiYardimcisi`, `ButonTiklamaSesi` | Ambient sparkles, halo sprites, button SFX |
| | `OgreticiYoneticisi`, `OgreticiAdimi` | Opening tutorial: big hand cursor shows drag (L1) or tap (L2) after the voiced prompt and BEFORE the 60 s timer. Data-driven steps; any tap skips. See `docs/OGRETICI.md` |
| | `EfektYoneticisi` | Pooled UI-`Image` particle effects (star burst, confetti, grey dust, star reveal) on the Overlay canvas. Not `ParticleSystem`: those render off-screen under Overlay canvases (`docs/DECISIONS.md`) |
| | `PerformansAyari` | `RuntimeInitializeOnLoadMethod`: `targetFrameRate = 60`, VSync off |
| SepetOyunu | `SepetOyunYoneticisi` | Mini game 1 logic: timer, letter, 4 objects, drop evaluation, end screen |
| | `ObjeSurukleme` | Mouse/touch drag; returns to start if not dropped on balloon (tag `Balon`) |
| | `BalonKuyrugu`, `EgimliYazi`, `SepetDemoKurucu` | Balloon queue (1 active + 3 waiting), arched TMP text, scene builder |
| HarfSecmeOyunu | `HarfSecmeYoneticisi` | Mini game 2 logic: 4 options, timer, end screen |
| | `SecenekBalonu`, `HarfSecmeSahneKurucu` | Option balloon (rises from bottom), scene builder |

## Data & assets
- Letter data: 8 `HarfObjeVerisi` (A E I İ O Ö U Ü). Loaded at runtime from `Resources/Harfler`; an identical copy in `_Data/Harfler` is referenced by `HarfSecmeOyunu.unity` (keep in sync or unify).
- Audio: `_Audio/Objeler/<Harf>/` object names, `_Audio/SFX`, music in `Resources/Muzik`.
- Art: `_Art/Bolum1` = Sepet (level 1), `_Art/Bolum2` = HarfSecme (level 2), `_Art/Avatar`, `_Art/Leveller`.
- Character layers and icons: `_Art/Gardirop/Resources/Gardirop/<character>/<slot>/…` (512×512, aligned, loaded with `Resources.Load`), icons under `Ikon/`; import settings by `Editor/GardiropDokuAyari.cs`. The old single-picture animals in `_Art/Avatar` are no longer used (not deleted yet).

## Night-work tooling (`tools/gece/`, `docs/gece/`)
- `unity-run.sh [compile|edit|all]` (build + tests summary), `unity-capture.sh <scene> <png> [wait] [WxH]` (screenshot; needs a display). Logs in `docs/gece/logs`.
- Python (`tools/gece/.venv`): `uzay-uret.py` (planets/sun/ring/starfield PNGs), `ikon-uret.py`, `logo-uret.py`, `sanat_envanteri.py`, `art-install.py` (validate/install AI-generated art), `kapak-uret.py` (level cover template).
- Art briefs for the AI-generated characters/backgrounds: `docs/gece/art/brief/`. Originals of replaced art: `docs/gece/orijinaller/`. Morning report: `docs/gece/RAPOR.md`.

## Loading art by path
Runtime scripts load sprites by asset path (`"Assets/_Art/...png"`) through `GorselKatalogu.SpriteBul` / `TamSpriteBul`. In the Editor this uses `AssetDatabase`; in a player build it reads `Resources/GorselKatalogu.asset`, which `GorselKataloguGuncelleyici` refills before every build (or via menu `Oyun/Görsel Kataloğunu Güncelle`) from `_Art/Avatar`, `_Art/Bolum1`, `_Art/Bolum2`, `_Art/Leveller` and `Assets/volume-*.png`. Art in another folder needs that folder added to the updater.

## Known issues
- Runtime-built UI is not yet baked into the scenes (`docs/AUDIT.md` ARC-1/ARC-2, with a bake map). `AvatarSahneKurucu` builds the whole menu at Play (the menu canvas is empty in the scene); `LevelEkraniKurucu.UiKur` still destroys its scene children at Play.
- Old `ParticleSystem` effects under Overlay canvases (`OrtamPariltilari`) may be invisible; the new `EfektYoneticisi` covers the reward moments.
- Several night-work visuals were verified by tests or static previews only; see `docs/gece/RAPOR.md` ("Sabah gözle kontrol").
- `Resources/Fonts/OyunFontu.asset` is a dynamic atlas; Unity rewrites it on every run (do not commit the diff).
- Landscape-only orientation (2026-12-10) needs a device check: launch with the phone held upright; it must open and stay landscape.

## Player settings
- Orientation: Auto Rotation, Landscape Left/Right only (no portrait).
- `Assets/Settings/Build Profiles/Android™.asset` carries its own Player Settings override: while that profile is active it replaces the global Player Settings, so change a player setting in both places.
- Android and Linux standalone builds verified 2026-12-10 (art and audio).
