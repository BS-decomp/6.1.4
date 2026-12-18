#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT="$ROOT/client"
BUILD="$ROOT/build"
UNITY="${UNITY:-}"

if [ -z "$UNITY" ]; then
    for candidate in \
        "$HOME/Unity/Hub/Editor/2021.3.45f2/Editor/Unity" \
        "/opt/Unity/Editor/Unity" \
        "$(command -v unity-editor 2>/dev/null || true)"; do
        if [ -n "$candidate" ] && [ -x "$candidate" ]; then
            UNITY="$candidate"
            break
        fi
    done
fi

if [ -z "$UNITY" ] || [ ! -x "$UNITY" ]; then
    echo "Unity 2021.3.45f2 not found. Set UNITY=/path/to/Unity." >&2
    exit 2
fi

if [ -f "$PROJECT/Temp/UnityLockfile" ]; then
    echo "Unity project is open ($PROJECT). Close the editor or build from a copy." >&2
    exit 3
fi

if [ -f "$ROOT/tools/unity_env.sh" ]; then
    eval "$("$ROOT/tools/unity_env.sh")"
fi

mkdir -p "$BUILD/logs"

run() {
    local name="$1"
    shift
    local log="$BUILD/logs/${name}-$(date +%Y%m%d-%H%M%S).log"
    echo "[build] $name -> $log"
    "$UNITY" -batchmode -quit -projectPath "$PROJECT" -logFile "$log" "$@"
}

case "${1:-}" in
    check)
        run check -executeMethod BSBuild.Check
        ;;
    android)
        run android -executeMethod BSBuild.BuildAndroid
        ;;
    linux)
        run linux -executeMethod BSBuild.BuildLinux64
        ;;
    windows)
        run windows-prepare -executeMethod BSBuild.PrepareWindows
        run windows -executeMethod BSBuild.BuildWindows64
        ;;
    all)
        "$0" android
        "$0" linux
        "$0" windows
        ;;
    *)
        echo "usage: $0 {check|android|linux|windows|all}" >&2
        exit 2
        ;;
esac
