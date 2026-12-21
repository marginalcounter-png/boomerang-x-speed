# Boomerang X Speed Mod (BepInEx 5)

Arbitrary game speed multiplier (10%-1000%) + real-time FPS counter for **Boomerang X** (GOG v1.11 / Unity 2020.1.17f1 Mono), built for Linux Mint (X11/Cinnamon) + Steam Proton Experimental.

## Features
- **Settings UI:** Native **Game Speed** slider (10%-500%) under **Settings -> Gameplay -> Extras**.
- **Hotkeys:** **[** slower, **]** faster (hold **Shift** for +-50%, max 1000%), **\** toggle 100%.
- **Real-time FPS:** Top-right counter using **unscaledDeltaTime** (unaffected by speed).
- **Fair scaling (transpiler dt=7, t=3, ts=13):**
  - Multiplies **core.set_timescale** (keeps slow-mo ratio fair) & scales **core.hitpause** by 1/Speed.
  - Clamps **Time.fixedDeltaTime <= 1/60s** above 100% (no tunneling).
  - Scales **player_control** unscaled timers (slow-mo drain, Comet timer, charge timing).
  - Fixes **FixedUpdate** sub-step loops in **player_control** + all 11 enemy classes.
- **Mint Alt-Tab fix:** Unlocks cursor on focus loss and swaps **ExclusiveFullScreen** to borderless **FullScreenWindow**.

## Setup (Linux Mint + GOG + Proton)
1. Extract GOG installer with **innoextract** to **~/Games/BoomerangX** (keep **BOOMERANG X_Data/StreamingAssets** intact).
2. Unpack **BepInEx_win_x64_5.4.23.6.zip** into game root.
3. Put BepInEx **corlibs/2020.1.17.zip** into **unstripped_corlib/** and set **dll_search_path_override = unstripped_corlib** in **doorstop_config.ini** (fixes **GetPEKind** MissingMethodException).
4. Set Wine **X11 Driver** keys **GrabFullscreen=N**, **UseTakeFocus=N** in prefix **user.reg**.
5. Build with **mono-mcs**:

    ./build.sh
    ./launch.sh
