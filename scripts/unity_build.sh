#!/usr/bin/env bash
# Runs INSIDE a unityci/editor container.
# Activates a free Unity Personal license (named-user entitlement), executes a
# build method, and cleans up the seat/license files on exit.
set -euo pipefail

PROJECT_DIR="${PROJECT_DIR:-/work}"
BUILD_TARGET="${1:-WebGL}"
EXECUTE_METHOD="${2:-TestUnity.Editor.BuildScript.BuildWebGL}"

ED="/opt/unity/Editor"
LC="$(find "$ED" -type f -name Unity.Licensing.Client | head -1)"
if [[ ! -x "$LC" ]]; then
  echo "ERROR: Unity.Licensing.Client not found under $ED" >&2
  exit 1
fi

if [[ -z "${UNITY_EMAIL:-}" || -z "${UNITY_PASSWORD:-}" ]]; then
  echo "ERROR: UNITY_EMAIL and UNITY_PASSWORD must be set in the environment." >&2
  exit 1
fi

redact() {
  sed -E 's/[A-Z0-9]{2}(-[A-Z0-9]{4}){5}/SERIAL-REDACTED/g; s/[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}/EMAIL-REDACTED/g'
}

cleanup() {
  echo "== return / cleanup license"
  "$LC" --return-ulf 2>&1 | redact || true
  local owner
  owner="$(stat -c '%u:%g' "$PROJECT_DIR" 2>/dev/null || true)"
  if [[ -n "$owner" && "$owner" != "0:0" ]]; then
    for d in Assets Builds Library Logs ProjectSettings UserSettings; do
      [[ -e "$PROJECT_DIR/$d" ]] && chown -R "$owner" "$PROJECT_DIR/$d" 2>/dev/null || true
    done
  fi
}
trap cleanup EXIT

echo "== activate Unity Personal license"
"$LC" --activate-all --username "$UNITY_EMAIL" --password "$UNITY_PASSWORD" --include-personal 2>&1 | redact | tail -30

echo "== run Unity ($BUILD_TARGET -> $EXECUTE_METHOD)"
"$ED/Unity" \
  -batchmode \
  -nographics \
  -quit \
  -projectPath "$PROJECT_DIR" \
  -buildTarget "$BUILD_TARGET" \
  -executeMethod "$EXECUTE_METHOD" \
  -logFile - 2>&1 | redact
