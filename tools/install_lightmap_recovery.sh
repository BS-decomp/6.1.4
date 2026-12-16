#!/usr/bin/env bash
# Install the Block Strike 6.1.4 legacy-lightmap recovery editor tool and manifests
# into a Unity 2021.3 project. Shell replacement for the 3.7.0 PowerShell
# Install-LightmapRecovery.ps1.
#
# Usage: tools/install_lightmap_recovery.sh <ProjectPath>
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
tool_dir="$script_dir/unity-editor"
binder_source="$tool_dir/LegacyLightmapBinder.cs"
editor_source="$tool_dir/BlockStrikeLightmapRecovery.cs"
import_fix_source="$tool_dir/BlockStrikeLightmapImportFix.cs"
manifest_source="$tool_dir/LightmapBinding"

if [ -e "$root/Temp/UnityLockfile" ]; then
    echo "Close Unity first." >&2
    exit 1
fi
if [ ! -d "$root/Assets/Levels" ] || [ ! -d "$root/Assets/Scripts/Assembly-CSharp" ]; then
    echo "Not the expected Block Strike Unity project: $root" >&2
    exit 1
fi
for source in "$binder_source" "$editor_source" "$import_fix_source" "$binder_source.meta" "$editor_source.meta" "$import_fix_source.meta"; do
    if [ ! -f "$source" ]; then
        echo "Missing installer source: $source" >&2
        exit 1
    fi
done
if [ ! -d "$manifest_source" ]; then
    echo "Missing lightmap manifests: $manifest_source . Run tools/build_lightmap_manifests.py first." >&2
    exit 1
fi

manifests=()
while IFS= read -r -d '' file; do
    manifests+=("$file")
done < <(find "$manifest_source" -maxdepth 1 -type f -name '*.json' -print0 | sort -z)
if [ "${#manifests[@]}" -ne 71 ]; then
    echo "Expected 71 lightmap manifests in $manifest_source, found ${#manifests[@]}." >&2
    exit 1
fi

uuid="$(cat /proc/sys/kernel/random/uuid 2>/dev/null | tr -d '-' || true)"
[ -n "$uuid" ] || uuid="$(date +%s%N)-$$"
backup="$root/RecoveryBackups/LightmapInstaller-$uuid"

mkdir -p "$root/Assets/Editor/BlockStrikeRecovery/LightmapBinding"

backup_file() {
    local path="$1"
    if [ -f "$path" ]; then
        local relative="${path#"$root"/}"
        mkdir -p "$backup/$(dirname "$relative")"
        cp -p "$path" "$backup/$relative"
    fi
}

# install_pair <source.cs> <destination.cs>: copy the script, keep an existing
# destination .meta so the component GUID that scenes already reference survives an
# upgrade, and only use the source .meta when the destination has none.
install_pair() {
    local source="$1"
    local destination="$2"
    local same=0
    if [ -f "$destination" ] && cmp -s "$source" "$destination"; then
        same=1
    fi
    if [ "$same" -eq 0 ]; then
        backup_file "$destination"
        cp -p "$source" "$destination"
        if [ ! -f "$destination.meta" ]; then
            backup_file "$destination.meta"
            cp -p "$source.meta" "$destination.meta"
        fi
    elif [ ! -f "$destination.meta" ]; then
        cp -p "$source.meta" "$destination.meta"
    fi
}

install_pair "$binder_source" "$root/Assets/Scripts/Assembly-CSharp/LegacyLightmapBinder.cs"
install_pair "$editor_source" "$root/Assets/Editor/BlockStrikeRecovery/BlockStrikeLightmapRecovery.cs"
install_pair "$import_fix_source" "$root/Assets/Editor/BlockStrikeRecovery/BlockStrikeLightmapImportFix.cs"

manifest_destination="$root/Assets/Editor/BlockStrikeRecovery/LightmapBinding"
for manifest in "${manifests[@]}"; do
    target="$manifest_destination/$(basename "$manifest")"
    if [ -f "$target" ] && cmp -s "$manifest" "$target"; then
        continue
    fi
    backup_file "$target"
    cp -p "$manifest" "$target"
done

echo "Installed the legacy-lightmap editor tool, runtime binder and ${#manifests[@]} manifests."
echo "No scene or texture-importer files were changed by this installer."
echo "Open Unity 2021.3, then: Tools > Block Strike Recovery > Validate ALL legacy lightmaps"
echo "Then run: Tools > Block Strike Recovery > Bind ALL legacy lightmaps"
if [ -d "$backup" ]; then
    echo "Replaced-file backups: $backup"
fi
