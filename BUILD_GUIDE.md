# BUILD GUIDE — Bacteria Evolution Sim (Unity 6000.5.4f1)

> **Audience**: Future AI agents / contributors who need to build this project from source.  
> **Purpose**: Single source of truth for reproducible builds on Windows & Android.

---

## 1. Project Overview

| Item | Value |
|------|-------|
| **Project Name** | Bacteria Evolution Sim (Эволюция бактерий) |
| **Unity Version** | 6000.5.4f1 (exact; see `ProjectSettings/ProjectVersion.txt`) |
| **Platform Targets** | Windows 64-bit (Standalone), Android (AAB) |
| **Render Pipeline** | Built-in (no URP/HDRP) |
| **Scripting Backend** | IL2CPP (Android), Mono (Windows default) |
| **Architecture** | Single scene (`Assets/Scenes/MainScene.unity`), no Addressables, no AssetBundles |

---

## 2. Prerequisites

### 2.1 Required Software
| Tool | Version / Notes |
|------|-----------------|
| **Unity Editor** | 6000.5.4f1 **exact** (install via Unity Hub) |
| **Android Build Support** | SDK, NDK (r26+), OpenJDK 17+ — only for Android builds |
| **Windows Build Support** | Included in base Unity install |
| **Git** | For cloning; LFS not required |
| **PowerShell 5.1+** | Windows built-in is fine |

### 2.2 Unity Modules (install via Hub → Installs → Add Modules)
- Windows Build Support (IL2CPP) — optional but recommended
- Android Build Support → Android SDK & NDK Tools, OpenJDK
- Documentation (optional)

---

## 3. Repository Structure (Key Paths)

```
Game/                          ← Project root (open this in Unity Hub)
├── Assets/
│   ├── Scenes/
│   │   └── MainScene.unity    ← ONLY scene; entry point
│   ├── Scripts/
│   │   ├── BuildScript.cs     ← Editor-only build automation (see §5)
│   │   └── *.cs               ← Gameplay scripts (no asmdefs)
│   └── ...                    ← Sprites, UI, Materials, etc.
├── ProjectSettings/           ← Unity settings (committed)
├── Packages/                  ← manifest.json + lock (committed)
├── Builds/                    ← Output directory (gitignored)
├── build_windows.ps1          ← Windows build wrapper
├── build_android.ps1          ← Android AAB build wrapper
└── Game.sln                   ← Rider/VS solution (generated)
```

> **Note**: No `asmdef` files exist; all scripts compile into `Assembly-CSharp.dll`.

---

## 4. Opening the Project

1. Launch **Unity Hub** → **Add project** → select the `Game` folder.
2. Unity will prompt to upgrade/downgrade → confirm **6000.5.4f1**.
3. Open project → wait for package resolution & compilation.
4. Open scene: `Assets/Scenes/MainScene.unity`.
5. Press **Play** to verify it runs in Editor.

---

## 5. Build Automation (BuildScript.cs)

Location: `Assets/Scripts/BuildScript.cs`  
**Editor-only** (`#if UNITY_EDITOR`). Exposes two static methods:

```csharp
BuildScript.BuildWindows64()   // → Builds/Windows/BacteriaEvolutionSim.exe
BuildScript.BuildAndroidAab()  // → Builds/Android/BacteriaEvolutionSim.aab
```

**Key settings applied programmatically**:
- Android: IL2CPP, ARM64 + ARMv7, App Bundle enabled
- Single scene: `Assets/Scenes/MainScene.unity`

**Version auto-bump (every build)**: `BumpVersionOnBuild` (`Assets/Scripts/BuildScript.cs`, `IPreprocessBuildWithReport`) runs before every player build — via ps1 wrappers, BuildScript, or Editor Build Settings. It increments:
- `PlayerSettings.bundleVersion` in 4-segment format `0.1.X.Y`: last `Y` 1..20, `X` 1..10, carry left on overflow (`0.1.12.1` → `0.1.12.2` → … → `0.1.12.20` → `0.2.1.1`; logic: `BuildVersion.NextVersion`)
- `Android.bundleVersionCode` by 1

The bumped version is baked into the build, shown in-game as a small `v<version>` label in the bottom-right corner (`Application.version`, in HUD and start screen), saved to `ProjectSettings/ProjectSettings.asset`, and logged as `[BuildVersion] a.b.c.d (bundleVersionCode N)`. The ps1 wrappers also print `Version: a.b.c.d` after Unity exits. To change major/minor manually, edit `bundleVersion` in Player Settings — the counters keep auto-incrementing from there.

> **Do not modify** `BuildScript.cs` unless you change target platforms, scenes, or output paths.

---

## 6. Building from Command Line (Recommended)

Run from **project root** (`Game/` folder) in PowerShell.

### 6.1 Windows 64-bit Standalone
```powershell
powershell -ExecutionPolicy Bypass -File .\build_windows.ps1
```
- Output: `Builds/Windows/BacteriaEvolutionSim.exe` + `*_Data/` folder
- Log: `build_windows.log` (same folder)

### 6.2 Android App Bundle (AAB)
```powershell
powershell -ExecutionPolicy Bypass -File .\build_android.ps1
```
- Output: `Builds/Android/BacteriaEvolutionSim.aab`
- Log: `build_android.log`

#### Override Unity Path (if not default)
```powershell
.\build_windows.ps1 -UnityPath "C:\Custom\Unity\Editor\Unity.exe"
.\build_android.ps1 -UnityPath "C:\Custom\Unity\Editor\Unity.exe"
```

---

## 7. Building via Unity Editor (Alternative)

### Windows
1. `File → Build Settings`
2. Target: **Windows, Mac, Linux** → **Windows x64**
3. Scenes in Build: only `Assets/Scenes/MainScene.unity`
4. `Build` → choose `Builds/Windows/` folder

### Android (AAB)
1. `File → Build Settings` → **Android** → `Switch Platform`
2. `Player Settings` (critical fields):
   - **Company Name** / **Product Name**
   - **Package Name**: `com.yourcompany.bacteriaevo` (must be unique)
   - **Version** (e.g., `1.0.0`) / **Bundle Version Code** (integer, increment per release)
   - **Icon** (512×512), **Default Orientation**: Landscape Left
3. `Publishing Settings` → create/select **Keystore** (keep safe!)
4. Enable **Build App Bundle (Google Play)**
5. `Build` → save to `Builds/Android/BacteriaEvolutionSim.aab`

---

## 8. Post-Build Verification

| Platform | Check |
|----------|-------|
| **Windows** | Run `Builds/Windows/BacteriaEvolutionSim.exe` → main menu appears, playable |
| **Android** | Install AAB via `bundletool` or upload to Play Console internal test track |

```bash
# Quick local test with bundletool (requires Java)
java -jar bundletool.jar build-apks --bundle=Builds/Android/BacteriaEvolutionSim.aab --output=test.apks --ks=debug.keystore --ks-pass=pass:android --key-alias=androiddebugkey --key-pass=pass:android
java -jar bundletool.jar install-apks --apks=test.apks
```

---

## 9. Common Issues & Fixes

| Symptom | Cause | Fix |
|---------|-------|-----|
| `Unity not found` | Wrong path in `.ps1` | Edit `-UnityPath` or install 6000.5.4f1 at default location |
| `Exit code: 1` + log shows CS errors | Script compile errors | Open in Editor first, fix red squiggles |
| Android build fails `NDK not found` | Missing NDK | Unity Hub → Add Modules → Android Build Support → NDK |
| `bundleVersionCode` conflict | Manual edit + script auto-increment | Let script manage it; or set higher manually before build |
| `keystore password incorrect` | Wrong credentials | Re-enter in Player Settings → Publishing Settings |
| IL2CPP crash on Android | Stripping too aggressive | Player Settings → Managed Stripping Level: **Low** (or Minimal) |

---

## 10. Versioning & Release Checklist

**Agent rule (mandatory)**: after EVERY project build, the agent MUST write the current version in the chat (e.g. «Версия сборки: 0.1.1»). Source of truth: `bundleVersion` in `ProjectSettings/ProjectSettings.asset`, `Version:` line printed by the ps1 wrapper, or `[BuildVersion]` line in the build log. Never report a version from memory — read it after the build finishes.

1. Patch version and `bundleVersionCode` auto-increment on every build (see §5) — do not edit them by hand for regular builds
2. For a release, optionally bump MAJOR/MINOR manually in Player Settings before building; make sure `bundleVersionCode` stays higher than the last Play Console upload
3. Commit `ProjectSettings/ProjectSettings.asset` (version bump) with the build changes
4. Tag release: `git tag -a v1.0.0 -m "Release 1.0.0"`
5. Upload AAB to Google Play Console → Internal/Closed/Open testing → Production

---

## 11. CI/CD Notes (Future)

If adding GitHub Actions / GitLab CI / Bitrise:
- Use `game-ci/unity-builder` Docker image with `unityVersion: 6000.5.4f1`
- Cache `Library/` and `Packages/` for speed
- Run same `-executeMethod BuildScript.BuildWindows64` / `BuildAndroidAab`
- Upload artifacts from `Builds/Windows/` and `Builds/Android/`
- For Android: store keystore in secret store, inject at build time

---

## 12. Quick Reference Card

| Task | Command |
|------|---------|
| Open project | Unity Hub → Add `Game/` → Open with 6000.5.4f1 |
| Run in Editor | Open `Assets/Scenes/MainScene.unity` → Play |
| Build Windows | `.\build_windows.ps1` |
| Build Android AAB | `.\build_android.ps1` |
| View last build log | `cat build_windows.log` / `cat build_android.log` |
| Clean builds | `rm -r Builds` (recreated on next build) |

---

*Document generated for future AI/human maintainers. Keep in repo root as `BUILD_GUIDE.md`.*