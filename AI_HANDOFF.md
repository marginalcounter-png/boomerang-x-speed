# Boomerang X Speed Mod - AI Handoff

## Host & Project Separation
- Host: Linux Mint x86_64 (X11/X-Cinnamon, AMD RX 550 Polaris 12, mechanical HDD).
- Repo: **~/boomerang-x-speed** -> **marginalcounter-png/boomerang-x-speed** (PUBLIC).
- Keep **~/mcs-arc-d** (RG ARC-D project) and **~/plumos/** completely untouched.
- Mint PTY rules: keep pastes **< 1.2 KB**, no heredocs with nested backticks, throttle heavy ops (**nice -n 15 ionice -c 3**), use **cb**/**co**.

## Paths & Environment
- Game (GOG v1.11, Unity 2020.1.17f1 Mono x64): **/home/mint/Games/BoomerangX/**
- Proton prefix (Proton - Experimental): **/home/mint/Games/BoomerangX_prefix/**
- Steam root: **/home/mint/.steam/debian-installation**
- Desktop launcher: **/home/mint/Desktop/Boomerang X.desktop** -> **~/boomerang-x-speed/launch.sh** (**WINEDLLOVERRIDES="winhttp=n,b"**, **SDL_VIDEO_MINIMIZE_ON_FOCUS_LOSS=0**).
- Plugin output: **~/Games/BoomerangX/BepInEx/plugins/BoomerangXSpeed.dll**
- Config: **~/Games/BoomerangX/BepInEx/config/com.marginalcounter.boomerangxspeed.cfg**
- Compiler: **mono-mcs** + **mono-utils** (6.8.0.105).

## Mod Architecture & Verified Quirks
- **core.set_timescale(float)** saves **cached_time_scale** (used on hitpause end) and sets **fixedDeltaTime = rate/60**. Always store unmultiplied rate in **cached_time_scale** to prevent runaway multiplication.
- Expected log line: **BoomerangXSpeed ready ([ ] \) dt=7 t=3 ts=13**.
- **ts=13** patches **Time.get_timeScale()** in **FixedUpdate** across **player_control** (2x) + 11 enemies (1x each) because they loop **CeilToInt(timeScale/0.2f)** sub-steps.
- **SettingsUI.cs** hooks **gameplay_options_screen.set_up** (called via **ui_screen.set_up**; **on_reading_save_complete** hides Extras in Endless mode). Clones **antigravity_toggle.transform.parent** gray card and swaps toggle for **audio_options_screen.master_volume_slider**.
- Stripped Unity 2020.1 quirks: **GUI.Box(Rect,string)** and generic **Resources.FindObjectsOfTypeAll<T>()** are stripped; use **GUI.Label** and non-generic **FindObjectsOfTypeAll(typeof(T))**.
- Alt-Tab freeze fix on Mint X11/Cinnamon: **user.reg** X11 Driver **GrabFullscreen=N** & **UseTakeFocus=N** + **OnApplicationFocus** cursor unlock + **Screen.fullScreenMode** Exclusive->FullScreenWindow.
