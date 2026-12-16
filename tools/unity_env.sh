#!/usr/bin/env bash
# Make Unity 2021.3.45f2 run on distributions newer than the one it was built for.
#
# Unity 2021.3 links against libxml2 with the 2.9 ABI (soname libxml2.so.2) and against
# ICU 74 (soname libicuuc.so.74). Ubuntu 26.04 ships libxml2 2.15 (soname libxml2.so.16)
# and ICU 78, so the editor aborts at startup with:
#   error while loading shared libraries: libxml2.so.2: cannot open shared object file
#
# The bundled .NET 5 runtime used to compile scripts also needs OpenSSL 1.1
# (libssl.so.1.1); Ubuntu 26.04 ships OpenSSL 3, so script compilation dies with
#   No usable version of libssl was found
#
# This script downloads the two Ubuntu 24.04 packages that provide the old sonames,
# verifies their SHA-256, unpacks them into tools-binaries/libcompat (not into the system,
# nothing is installed and no system library is replaced) and prints the LD_LIBRARY_PATH
# to use:
#
#   eval "$(tools/unity_env.sh)"      # or export manually
#   "$UNITY" -batchmode -quit -projectPath client
#
# On a distribution where Unity loads without this, nothing here is needed.

set -euo pipefail

LIBXML2_DEB="libxml2_2.9.14+dfsg-1.3ubuntu3.10_amd64.deb"
LIBXML2_SHA="c5a065f85c1e6f605741e365e40cad71c3ceb0e85e2791400bd35b8896e12ad1"
ICU_DEB="libicu74_74.2-1ubuntu3_amd64.deb"
ICU_SHA="d29c97a21a3e3254731cfac186e4d4e611e5e67d2c9a0430f6acfbd9acaefa2e"
SSL_DEB="libssl1.1_1.1.1f-1ubuntu2.24_amd64.deb"
SSL_SHA="7cf39d70a639017d1dd7c8d36daa2258063608688e449fddf40ffdd46f992a78"
POOL="http://archive.ubuntu.com/ubuntu/pool/main"

DEST="${1:-tools-binaries/libcompat}"
mkdir -p "$DEST"
cd "$DEST"

fetch() {
    local name="$1" sha="$2" url="$3"
    if [ ! -f "$name" ]; then
        echo "Downloading ${name}" >&2
        curl -fsSL -O "$url"
    fi
    echo "${sha}  ${name}" | sha256sum -c - >&2
}

fetch "$LIBXML2_DEB" "$LIBXML2_SHA" "${POOL}/libx/libxml2/${LIBXML2_DEB}"
fetch "$ICU_DEB" "$ICU_SHA" "${POOL}/i/icu/${ICU_DEB}"
fetch "$SSL_DEB" "$SSL_SHA" "${POOL}/o/openssl/${SSL_DEB}"

for deb in "$LIBXML2_DEB" "$ICU_DEB" "$SSL_DEB"; do
    if [ ! -d "root/usr/lib/x86_64-linux-gnu" ] || [ ! -f "root/usr/lib/x86_64-linux-gnu/libxml2.so.2" ]; then
        dpkg-deb -x "$deb" root
    fi
done

echo "export LD_LIBRARY_PATH=\"$(cd root/usr/lib/x86_64-linux-gnu && pwd)\${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}\""
