#!/usr/bin/env bash
# Install the Block Strike geometry recovery editor tool into a Unity project.
# Bash replacement for the 3.7.0 PowerShell Install-GeometryRecovery.ps1.
#
# Usage: tools/install_recovery.sh <ProjectPath>
set -euo pipefail

if [ "$#" -ne 1 ]; then
    echo "Usage: $0 <ProjectPath>" >&2
    exit 2
fi

project="$1"
if [ ! -d "$project" ]; then
    echo "Project folder not found: $project" >&2
    exit 1
fi
root="$(cd "$project" && pwd)"

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
tool_source="$script_dir/unity-editor/BlockStrikeGeometryRecovery.cs"
manifest_source="$script_dir/unity-editor/MapGeometry"

if [ -e "$root/Temp/UnityLockfile" ]; then
    echo "Close Unity first." >&2
    exit 1
fi
if [ ! -d "$root/Assets/Levels" ] || [ ! -d "$root/Assets/Scripts/Assembly-CSharp" ]; then
    echo "Not the expected Block Strike Unity project: $root" >&2
    exit 1
fi
if [ ! -f "$tool_source" ]; then
    echo "Missing editor recovery script: $tool_source" >&2
    exit 1
fi
if [ ! -d "$manifest_source" ]; then
    echo "Missing geometry manifests: $manifest_source" >&2
    exit 1
fi

manifests=()
while IFS= read -r -d '' file; do
    manifests+=("$file")
done < <(find "$manifest_source" -maxdepth 1 -type f -name '*.json' -print0 | sort -z)
if [ "${#manifests[@]}" -eq 0 ]; then
    echo "No geometry manifests (*.json) found in $manifest_source" >&2
    exit 1
fi

destination="$root/Assets/Editor/BlockStrikeRecovery"
manifest_destination="$destination/MapGeometry"
uuid="$(cat /proc/sys/kernel/random/uuid 2>/dev/null | tr -d '-' || true)"
[ -n "$uuid" ] || uuid="$(date +%s%N)-$$"
backup="$root/RecoveryBackups/GeometryInstaller-$uuid"

mkdir -p "$destination" "$manifest_destination"

backup_file() {
    local path="$1"
    if [ -f "$path" ]; then
        local relative="${path#"$root"/}"
        mkdir -p "$backup/$(dirname "$relative")"
        cp -p "$path" "$backup/$relative"
    fi
}

# The 3.7.0 pilot manifest is obsolete and ignored by the universal tool.
legacy_pilot="$destination/BustGeometry.json"
if [ -f "$legacy_pilot" ]; then
    backup_file "$legacy_pilot"
    rm -f "$legacy_pilot"
fi

backup_file "$destination/BlockStrikeGeometryRecovery.cs"
cp -p "$tool_source" "$destination/BlockStrikeGeometryRecovery.cs"

for manifest in "${manifests[@]}"; do
    target="$manifest_destination/$(basename "$manifest")"
    backup_file "$target"
    cp -p "$manifest" "$target"
done

echo "Installed the universal editor recovery tool: 1 script and ${#manifests[@]} manifests."
echo "No scene, runtime script, camera, event, collider or material files were changed."
echo "Open Unity 2021.3, then: Tools > Block Strike Recovery > Repair ALL scene geometry."
