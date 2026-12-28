#!/usr/bin/env bash
# Install the Blender toolchain this repo needs, without root rights.
#
#   ./setup.sh
#
# Puts Blender 4.2.3 in /tmp/blender with a `bl` wrapper, and the X/GL libraries
# Blender links against in /tmp/sysroot. Safe to run again: it stops early when
# the existing install works. Use `bl` in place of `blender` afterwards.
set -euo pipefail

BLENDER_DIR=/tmp/blender
BLENDER_TAR=/tmp/blender.tar.xz
SYSROOT=/tmp/sysroot
BLENDER_URL=https://download.blender.org/release/Blender4.2/blender-4.2.3-linux-x64.tar.xz
DEB_BASE=http://archive.ubuntu.com/ubuntu
SUITE=noble

# Package names, not file names: the file names carry versions that change.
PACKAGES="libx11-6 libxext6 libxrender1 libxi6 libxxf86vm1 libxfixes3 libsm6
libice6 libxkbcommon0 libgl1 libglvnd0 libglx0 libxau6 libxdmcp6 libxcb1
libbsd0 libmd0"

if [ -x "$BLENDER_DIR/bl" ] && "$BLENDER_DIR/bl" -v >/dev/null 2>&1; then
    echo "Already installed: $("$BLENDER_DIR/bl" -v 2>&1 | sed -n 1p)"
    exit 0
fi

if [ ! -s "$BLENDER_TAR" ]; then
    echo "Downloading Blender 4.2.3 (~340 MB)"
    curl -fsSL -o "$BLENDER_TAR" "$BLENDER_URL"
fi

echo "Extracting to $BLENDER_DIR"
rm -rf "$BLENDER_DIR"
mkdir -p "$BLENDER_DIR"
tar -xJf "$BLENDER_TAR" -C "$BLENDER_DIR" --strip-components=1

# Look for the libraries where the wrapper will put them, so a kept sysroot is reused.
if LD_LIBRARY_PATH=/tmp/sysroot/usr/lib/x86_64-linux-gnu:/tmp/sysroot/lib/x86_64-linux-gnu \
    ldd "$BLENDER_DIR/blender" | grep -q "not found"; then
    echo "Fetching the missing libraries into $SYSROOT"
    tmp=$(mktemp -d)
    trap 'rm -rf "$tmp"' EXIT
    for component in main universe; do
        curl -fsSL "$DEB_BASE/dists/$SUITE/$component/binary-amd64/Packages.gz" \
            -o "$tmp/$component.gz"
        gzip -dc "$tmp/$component.gz" >> "$tmp/Packages"
    done
    mkdir -p "$SYSROOT"
    for package in $PACKAGES; do
        file=$(awk -v want="$package" '
            /^Package: /   { hit = ($2 == want) }
            hit && /^Filename: / { print $2; exit }
        ' "$tmp/Packages")
        if [ -z "$file" ]; then
            echo "  skip $package (not in the $SUITE index)"
            continue
        fi
        curl -fsSL "$DEB_BASE/$file" -o "$tmp/package.deb"
        dpkg-deb -x "$tmp/package.deb" "$SYSROOT"
        echo "  $package"
    done
fi

cat > "$BLENDER_DIR/bl" <<'WRAPPER'
#!/bin/sh
# Blender with the libraries unpacked into /tmp/sysroot.
libs=/tmp/sysroot/usr/lib/x86_64-linux-gnu:/tmp/sysroot/lib/x86_64-linux-gnu
export LD_LIBRARY_PATH=$libs${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}
exec /tmp/blender/blender "$@"
WRAPPER
chmod +x "$BLENDER_DIR/bl"

"$BLENDER_DIR/bl" -v 2>&1 | sed -n 1p
# grep without -q reads the whole pipe, so pipefail does not trip on SIGPIPE.
if "$BLENDER_DIR/bl" -b --factory-startup --python-expr "import bpy; print('BLENDER_OK')" 2>&1 | grep BLENDER_OK >/dev/null; then
    echo "Ready. Run Blender as: $BLENDER_DIR/bl"
else
    echo "Blender starts but the smoke test failed; check the libraries." >&2
    exit 1
fi
