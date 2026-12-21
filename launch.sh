#!/usr/bin/env bash
set -euo pipefail
STEAM="$HOME/.steam/debian-installation"
PROTON="$STEAM/steamapps/common/Proton - Experimental/proton"
GAME="$HOME/Games/BoomerangX"
mkdir -p "$HOME/Games/BoomerangX_prefix"
export STEAM_COMPAT_CLIENT_INSTALL_PATH="$STEAM"
export STEAM_COMPAT_DATA_PATH="$HOME/Games/BoomerangX_prefix"
export WINEDLLOVERRIDES="winhttp=n,b"
export SteamAppId=0
export SteamGameId=0
cd "$GAME"
export SDL_VIDEO_MINIMIZE_ON_FOCUS_LOSS=0
"$PROTON" waitforexitandrun "$GAME/BOOMERANG X.exe" "$@"
