#!/usr/bin/env bash
# Lisanssız, sandbox'ta da çalışan HIZLI derleme kontrolü (Unity editörü açılmaz).
# Assets/_Scripts altındaki çalışma zamanı kodunu (Editor/ klasörleri hariç) Unity'nin kendi Roslyn'i ile
# Unity DLL'lerine karşı derler. Yakalar: sözdizimi, tür ve API hataları.
# YAKALAMAZ: asmdef/paket sürüm farkları, Editor kodu, sahne/prefab bağları, çalışma zamanı davranışı.
# Resmi doğrulama yine `tools/gece/unity-run.sh all` (editör gerekir). Kullanım: tools/gece/derle-kontrol.sh
set -u
KOK="$(cd "$(dirname "$0")/../.." && pwd)"
UNITY_SURUMU="$(sed -n 's/^m_EditorVersion: //p' "$KOK/ProjectSettings/ProjectVersion.txt")"
EDITOR="${UNITY_EDITOR_DIR:-$HOME/Unity/Hub/Editor/$UNITY_SURUMU/Editor}"
VERI="$EDITOR/Data"
DOTNET="$VERI/NetCoreRuntime/dotnet"
CSC="$(find "$VERI/DotNetSdk" -name csc.dll -path '*bincore*' 2>/dev/null | head -1)"
if [ ! -x "$DOTNET" ] || [ -z "$CSC" ]; then
  echo "Unity $UNITY_SURUMU derleyicisi bulunamadı ($EDITOR). UNITY_EDITOR_DIR ayarlayın." >&2
  exit 3
fi

# Paket DLL'leri: önce projenin Library/ScriptAssemblies'ı (varsa), yoksa kurulumdaki 2D şablon önbelleği
PAKET_DIZINI="$KOK/Library/ScriptAssemblies"
if [ ! -f "$PAKET_DIZINI/UnityEngine.UI.dll" ]; then
  PAKET_DIZINI="$(find "$VERI/Resources/PackageManager/ProjectTemplates/libcache" -maxdepth 3 -type d -name ScriptAssemblies -path '*2d-cross-platform*' 2>/dev/null | head -1)"
fi
if [ -z "$PAKET_DIZINI" ] || [ ! -f "$PAKET_DIZINI/UnityEngine.UI.dll" ]; then
  echo "uGUI/TMP/InputSystem DLL'leri bulunamadı." >&2
  exit 3
fi

CIKTI="${TMPDIR:-/tmp}/derle-kontrol"
mkdir -p "$CIKTI"
YANIT="$CIKTI/csc.rsp"
{
  echo "-nologo -target:library -out:$CIKTI/Assembly-CSharp.dll -nostdlib -langversion:9 -nowarn:1701,1702,0618,0649,0414,0169,0219"
  echo "-define:UNITY_EDITOR;UNITY_6000_0_OR_NEWER;UNITY_2022_3_OR_NEWER;ENABLE_INPUT_SYSTEM;ENABLE_LEGACY_INPUT_MANAGER"
  echo "-r:$VERI/NetStandard/ref/2.1.0/netstandard.dll"
  for d in "$VERI"/Managed/UnityEngine/*.dll "$VERI"/Managed/UnityEditor*Module.dll; do
    [ -f "$d" ] && echo "-r:$d"
  done
  for d in UnityEngine.UI Unity.TextMeshPro Unity.InputSystem Unity.RenderPipelines.Universal.Runtime Unity.RenderPipelines.Core.Runtime Unity.2D.Animation.Runtime Unity.2D.Common.Runtime; do
    [ -f "$PAKET_DIZINI/$d.dll" ] && echo "-r:$PAKET_DIZINI/$d.dll"
  done
  find "$KOK/Assets" -name '*.cs' -not -path '*/Editor/*' -not -path '*/TextMesh Pro/*' | sort
} > "$YANIT"

"$DOTNET" "$CSC" "@$YANIT" 2>&1 | sed "s#$KOK/##" | head -${DERLE_SATIR:-60}
SONUC="${PIPESTATUS[0]}"
if [ "$SONUC" -eq 0 ]; then echo "DERLEME TEMİZ (çalışma zamanı kodu)"; else echo "DERLEME HATALI (çıkış $SONUC)"; fi
exit "$SONUC"
