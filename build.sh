#!/usr/bin/env bash
set -euo pipefail
G="${1:-$HOME/Games/BoomerangX}"
M="$G/BOOMERANG X_Data/Managed"
C="$G/BepInEx/core"
mkdir -p "$G/BepInEx/plugins"
mcs -t:library -nostdlib -debug- -optimize+ \
  -out:"$G/BepInEx/plugins/BoomerangXSpeed.dll" \
  -r:"$M/mscorlib.dll" -r:"$M/System.dll" -r:"$M/System.Core.dll" \
  -r:"$C/BepInEx.dll" -r:"$C/0Harmony.dll" \
  -r:"$M/Assembly-CSharp.dll" -r:"$M/UnityEngine.dll" -r:"$M/UnityEngine.CoreModule.dll" \
  -r:"$M/UnityEngine.InputLegacyModule.dll" -r:"$M/UnityEngine.IMGUIModule.dll" \
  -r:"$M/UnityEngine.TextRenderingModule.dll" -r:"$M/UnityEngine.UI.dll" \
  -r:"$M/UnityEngine.UIModule.dll" -r:"$M/Unity.TextMeshPro.dll" \
  src/BoomerangXSpeed.cs src/SettingsUI.cs
ls -lh "$G/BepInEx/plugins/BoomerangXSpeed.dll"
