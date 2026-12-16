#!/usr/bin/env bash
# Fetch the AssetRipper release this repository's export was made with.
#
# The binary is not committed: it is a 30 MB archive holding a 143 MB single-file
# executable. This script downloads the exact pinned release, verifies its SHA-256
# against the digest published on the GitHub release, and unpacks it.
#
# Usage: tools/get_assetripper.sh [destination]
# Default destination: tools-binaries/AssetRipper (gitignored).

set -euo pipefail

VERSION="2.0.0"
ASSET="AssetRipper_linux_x64.tar.xz"
SHA256="6f5d4352d36795b944243eb3ec790ec37dbca6d6756e52605bc8616e042d384e"
URL="https://github.com/AssetRipper/AssetRipper/releases/download/${VERSION}/${ASSET}"

DEST="${1:-tools-binaries/AssetRipper}"
mkdir -p "$DEST"
cd "$DEST"

if [ ! -f "$ASSET" ]; then
    echo "Downloading ${ASSET} (${VERSION})"
    curl -fsSL -o "$ASSET" "$URL"
fi

echo "${SHA256}  ${ASSET}" | sha256sum -c -

if [ ! -x "AssetRipper.GUI.Free" ]; then
    tar -xf "$ASSET"
fi

./AssetRipper.GUI.Free --version
echo "AssetRipper ${VERSION} ready in ${DEST}"
