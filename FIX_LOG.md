# Fix Log — Bharat Drive 3D (Unity)

## Initial Build & Setup (2026-12-25)
- Installed Unity CLI `1.4.0`, activated **Unity Personal** license, and installed **Unity `6000.7.1f1` LTS** (`x86_64`).
- Created **`D:\Games\BharatDrive3D_Unity`** using URP 3D (`com.unity.template.urp-blank` `17.3.2`, Pipeline `1.2.0`, Cinemachine `3.1.8`, Input System `6.7.0`, uGUI `2.7.0`, UGS Auth/CloudSave/RemoteConfig).
- Preserved the existing React/Three.js web game (`D:\Games\bulid game`) completely untouched and copied reusable assets (`19` `.glb` models, `jaipur-osm.json`, `game-catalog.json`, `en`/`hi`/`ar`/`en-XA` locales, `ODBL_LICENSE.md`, `ASSET_CREDITS.md`).
- Resolved `projects create --accept-eula` flag rejection (`INSTALL_FLAGS_REQUIRE_INSTALL_EDITOR`) by re-running without `--accept-eula` after Editor installation completed.
- Replaced 3 deprecated `FindFirstObjectByType` calls with `FindAnyObjectByType` in `BharatDriveBootstrap.cs`, `DrivingHudUI.cs`, and `BharatDriveSceneSetup.cs`.
- Generated and saved `Assets/Scenes/JaipurMain.unity` and `Assets/Settings/BharatDriveVolumeProfile.asset` (ACES Tonemapping, Bloom, Vignette) with **0 C# compile errors**.
