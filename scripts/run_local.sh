#!/usr/bin/env bash
# Convenience wrapper to run Unity headless inside Docker right on this machine.
# Usage:
#   UNITY_EMAIL=... UNITY_PASSWORD=... ./scripts/run_local.sh [webgl|linux|scene]
set -euo pipefail

UNITY_VERSION="${UNITY_VERSION:-6000.3.31f1}"
MODE="${1:-webgl}"
REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

case "$MODE" in
  webgl)
    MODULE="webgl"
    TARGET="WebGL"
    METHOD="TestUnity.Editor.BuildScript.BuildWebGL"
    ;;
  linux|linux-il2cpp)
    MODULE="linux-il2cpp"
    TARGET="Linux64"
    METHOD="TestUnity.Editor.BuildScript.BuildLinux"
    ;;
  scene)
    MODULE="base"
    TARGET="Linux64"
    METHOD="TestUnity.Editor.BuildScript.CreateDemoScene"
    ;;
  *)
    echo "Usage: $0 [webgl|linux|scene]" >&2
    exit 1
    ;;
esac

IMAGE="unityci/editor:ubuntu-${UNITY_VERSION}-${MODULE}-4"
echo "== Using image: $IMAGE"
docker pull "$IMAGE"

docker run --rm \
  -e UNITY_EMAIL \
  -e UNITY_PASSWORD \
  -v "$REPO_ROOT:/work" \
  "$IMAGE" \
  bash /work/scripts/unity_build.sh "$TARGET" "$METHOD"
