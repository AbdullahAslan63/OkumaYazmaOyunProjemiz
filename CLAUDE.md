# CLAUDE.md

Unity **6000.5.3f1**, 2D URP, uGUI + TMP. Dev OS: CachyOS (Arch Linux). Solo project; Git LFS for binaries. Targets: mobile and Windows whiteboard.

## Docs
- `docs/ARCHITECTURE.md`: scene flow, script responsibilities, patterns, known issues.
- `docs/GAME_DESIGN.md`: game rules.
- `docs/OGRETICI.md`: opening tutorial (hand cursor) design and how to plan one for a new level.
- `docs/AUDIT.md`, `docs/DECISIONS.md`, `CONTEXT.md`: audit findings (with IDs), decisions, glossary. Status and to-do: @PROGRESS.md
- `docs/_archive/`: old team docs. Not authoritative; read only if asked.

## Unity MCP
- UnityMCP: `.mcp.json`, `http://127.0.0.1:8080/mcp`. Start it in Unity via Window → MCP for Unity → Start Server.
- After script edits, check `read_console` for compile errors.
- Prefer MCP queries (`manage_scene` get_hierarchy, `find_gameobjects`) over reading `.unity`, `.prefab` or `.asset` YAML.

## Build / test
- Compile check: MCP `refresh_unity` + `read_console`.
- No Unity licence/editor (sandbox, CI-like shell): `tools/gece/derle-kontrol.sh` compiles the runtime code with Unity's bundled Roslyn (prints `DERLEME TEMİZ`). It does not check Editor code, tests or Play behaviour.
- Batchmode needs the editor closed: `~/Unity/Hub/Editor/6000.5.3f1/Editor/Unity -batchmode -quit -projectPath . -logFile -`
- EditMode tests (~120) in `Assets/_Scripts/Editor/Testler/`: `tools/gece/unity-run.sh all` with the editor closed (it cannot run inside the sandbox: licence/UPM sockets). Also use the manual Play checklist in `.claude/skills/build-and-test` and the checklist in PROGRESS.md.

## Rules
- Scripts go in `Assets/_Scripts/{Avatar,Ortak,SepetOyunu,HarfSecmeOyunu}`; editor scripts go in an `Editor/` subfolder. Never put scripts in the `Assets/` root.
- Names are Turkish. Never rename public fields/methods, scenes or prefabs: Inspector bindings and string scene names depend on them.
- Much of the UI is built at runtime by `*Kurucu` scripts. Change layout there, not only in the scene.
- Audio only through `SesYoneticisi`. Scene changes only through `SahneGecisi.Git`.
- Reward/feedback effects go through `EfektYoneticisi` (pooled UI images). Do not add `ParticleSystem`s under Overlay canvases: they render off-screen. Level intros go through `OgreticiYoneticisi` (see `docs/OGRETICI.md`).
- Do not edit `.meta` files, `Library/`, `Temp/`, `UserSettings/` or `ProjectSettings/`. Move or rename assets only inside Unity (or together with their `.meta`).

## Windows'ta çalıştırma
- Batchmode: `$env:UNITY_EDITOR_PATH="C:\Program Files\Unity\Hub\Editor\6000.5.3f1\Editor\Unity.exe"; powershell -File tools\gece\unity-run.ps1 all` (compile+EditMode; editör bu proje için açıksa çıkış kodu 2). Linux: `unity-run.sh`.
- Sandbox yalnızca macOS/Linux/WSL2; yerel Windows'ta komutlar sandbox'sız çalışır, `.claude/settings.json` sandbox bloğu zararsızdır. Makineye özel ayar `.claude/settings.local.json`'a (git dışı).
- `git status` temiz olmalı; satır sonu için `core.autocrlf=true` + LFS kullanılır, `run.sh` (gece runner) Windows'ta çalıştırılmaz.
