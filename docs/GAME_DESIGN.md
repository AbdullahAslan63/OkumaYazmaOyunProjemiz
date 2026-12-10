# Game design: chapter 1

A Unity 2D literacy game for primary-school children. Players cannot read yet, so every prompt is voiced.
It runs on mobile and on Windows interactive whiteboards, so UI must be large and readable on a busy background. Canvas Scaler uses Scale With Screen Size.
Chapter 1 teaches vowel first letters: A E I İ O Ö U Ü.

## Main menu: `AvatarOlusturmaEkrani`
- The player picks an animal (cat, rabbit, bird or raccoon) with arrows. The menu has two buttons: **Oyna** (play) and **Çıkış** (quit). The menu no longer offers colour or accessory customization.
- Each animal has its own menu music. Oyna leads to `LevelEkranı` with a playful transition.
- The chosen animal is saved in PlayerPrefs and shown in the bottom-right corner of both mini games (`OyunKarakteri`).

## Level select: `LevelEkranı`
- Space theme: 10 planets (8 planets + 2 dwarf planets) around a sun, ordered by distance; level 1 is closest. 1 = Sepet, 2 = Harf Seçme, 3–10 are locked placeholders.
- Intro animation (orbit → line up → zoom to the farthest → slide back to the first); a touch skips it. Then drag sideways; the view snaps to a planet. Tapping an unlocked planet opens its level.
- Each planet card shows "SEVİYE N", the topic, the best star count, or a lock.
- A music toggle sits at the bottom left.

## Shared mini-game rules
| Topic | Rule |
|---|---|
| Time | 60 s, shown by `GunesSayac`: the sun loses one ray every 4 s, with seconds in its centre. No `mm:ss` text. |
| Opening | On scene open and on replay, play `SoruPromptSesiCal` ("Hangisinin baş harfi"), then start the timer. Not played between rounds. |
| New round | `HarfSesiCal` plays the letter sound. |
| Correct | +1 point (`dogruPuan = 1`), tick, `ObjeSesiCal` (clip matched by sprite name, e.g. `elma_0` → `elma`), corner animal happy and jumping, particle burst. |
| Wrong | Cross, `YanlisSesiCal`, corner animal sad. |
| During feedback | The timer pauses (`Duraklat` / `DevamEt`). |
| Stars | `YildizHesaplayici`: 0 correct = 0 stars (level not completed), 1 = 1 star, 2–4 = 2 stars, 5 or more = 3 stars. The best result per level is saved in `SeviyeIlerleme`; a level unlocks once the previous one has at least 1 star (`SeviyeIlerleme.SeviyeAcikMi`). |
| End screen | Celebration card, 0–3 stars, `Doğru: N`, and three icons: Ana Menü, Tekrar, Sonraki Level. With 0 stars Sonraki is hidden and Tekrar is enlarged (`SonucButonlari`). |
| Pause | An in-level pause menu with Devam, Tekrar and Ana Menü (`DuraklatmaMenusu`). |
| Button SFX | `ButonTiklamaSesi` → `TiklamaSesiCal`. |

## Level 1: Sepet (`SepetOyunu`)
- A fixed balloon shows the letter. 3 smaller balloons wait in a queue (`BalonKuyrugu`). The balloon does not move.
- 4 objects sit in fixed slots at the bottom. The player drags one onto the balloon with mouse or finger (`ObjeSurukleme`, tag `Balon`).
- A wrong drop sends the object back to its slot. A correct drop starts the next letter.
- Uses the art in `_Art/Bolum1` and the orange replay button `Tekrar_Dene_Turuncu.png`.
- **Sonraki Level** leads to `HarfSecmeOyunu`.

## Level 2: Harf Seçme (`HarfSecmeOyunu`)
- A large question letter appears with 4 option balloons: 1 correct and 3 distractors, in shuffled slots.
- The balloons rise from the bottom at slightly random speeds; they never pop in.
- The player taps an option.
  - Wrong: `wrong_x.png` appears over the balloon and the same question stays.
  - Correct: `correct_check.png` appears and a new question follows.
- Uses the art in `_Art/Bolum2` and the blue replay button `Tekrar_Dene_Mavi.png`.
- **Sonraki Level** leads to `LevelEkranı` for now.
- Theme values (background sprite, text colour, size and position) must stay editable in the Inspector. Runtime code must not overwrite them.

## Scope note
Later chapters may bring new mechanics. Keep scripts small and per mini game; do not build a generic framework for everything.
