# Test-unity

Unity 6 LTS (`6000.3.31f1`) starter project set up for headless builds both **locally via Docker** and on **GitHub Actions** using a free Unity Personal license.

## Structure
- `Assets/Scripts/DemoController.cs` — playable starter player/target controller (`WASD`/arrows + `Space` to jump, score & FPS overlay).
- `Assets/Editor/BuildScript.cs` — headless build entry points (`CreateDemoScene`, `BuildWebGL`, `BuildLinux`, `BuildWindows`).
- `scripts/unity_build.sh` — runs inside `unityci/editor`: activates a free Personal license, runs Unity in `-batchmode -nographics`, and cleans up.
- `scripts/run_local.sh` — local Docker wrapper (`webgl`, `linux`, or `scene`).
- `.github/workflows/build.yml` — manual GitHub Actions build workflow (`workflow_dispatch`) for `webgl` and `linux-il2cpp`.

## GitHub Actions Setup
1. Go to **Settings → Secrets and variables → Actions** and add:
   - `UNITY_EMAIL` — your Unity account email
   - `UNITY_PASSWORD` — your Unity account password
2. Go to **Actions → Unity Build → Run workflow**, pick `webgl` or `linux-il2cpp`, and download the resulting artifact when it finishes.

## Local Headless Run (Docker)
```bash
export UNITY_EMAIL="you@example.com"
export UNITY_PASSWORD="your-password"
./scripts/run_local.sh webgl   # or: linux, scene
```
