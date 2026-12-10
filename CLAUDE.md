# CLAUDE.md

Unity **6000.5.3f1**, 2D URP, uGUI + TMP. Dev OS: CachyOS (Arch Linux). Solo project; Git LFS for binaries. Targets: mobile and Windows whiteboard.

## Docs
- `docs/ARCHITECTURE.md`: scene flow, script responsibilities, patterns, known issues.
- `docs/GAME_DESIGN.md`: game rules.
- `docs/_archive/`: old team docs. Not authoritative; read only if asked.

## Unity MCP
- UnityMCP: `.mcp.json`, `http://127.0.0.1:8080/mcp`. Start it in Unity via Window → MCP for Unity → Start Server.
- After script edits, check `read_console` for compile errors.
- Prefer MCP queries (`manage_scene` get_hierarchy, `find_gameobjects`) over reading `.unity`, `.prefab` or `.asset` YAML.

## Build / test
- Compile check: MCP `refresh_unity` + `read_console`.
- Batchmode needs the editor closed: `~/Unity/Hub/Editor/6000.5.3f1/Editor/Unity -batchmode -quit -projectPath . -logFile -`
- No automated tests yet. Use the manual Play checklist in `.claude/skills/build-and-test`.

## Rules
- Scripts go in `Assets/_Scripts/{Avatar,Ortak,SepetOyunu,HarfSecmeOyunu}`; editor scripts go in an `Editor/` subfolder. Never put scripts in the `Assets/` root.
- Names are Turkish. Never rename public fields/methods, scenes or prefabs: Inspector bindings and string scene names depend on them.
- Much of the UI is built at runtime by `*Kurucu` scripts. Change layout there, not only in the scene.
- Audio only through `SesYoneticisi`. Scene changes only through `SahneGecisi.Git`.
- Do not edit `.meta` files, `Library/`, `Temp/`, `UserSettings/` or `ProjectSettings/`. Move or rename assets only inside Unity (or together with their `.meta`).

## Windows'ta çalıştırma
- Batchmode: `$env:UNITY_EDITOR_PATH="C:\Program Files\Unity\Hub\Editor\6000.5.3f1\Editor\Unity.exe"; powershell -File tools\gece\unity-run.ps1 all` (compile+EditMode; editör bu proje için açıksa çıkış kodu 2). Linux: `unity-run.sh`.
- Sandbox yalnızca macOS/Linux/WSL2; yerel Windows'ta komutlar sandbox'sız çalışır, `.claude/settings.json` sandbox bloğu zararsızdır. Makineye özel ayar `.claude/settings.local.json`'a (git dışı).
- `git status` temiz olmalı; satır sonu için `core.autocrlf=true` + LFS kullanılır, `run.sh` (gece runner) Windows'ta çalıştırılmaz.
