#!/bin/bash
# macOS + Xcode command-line tools. All renders go into a new work folder.
set -eu
source_dir="$(cd "$(dirname "$0")" && pwd)"
art="$(cd "$source_dir/../../../Game/Assets/Art" && pwd)"
work="$(mktemp -d "${TMPDIR:-/tmp}/crab-render.XXXXXXXX")"
cd "$work"
mkdir frames out
ln -s "$source_dir" out/Source
ln -s "$art/Backgrounds/Level02/BG_Level02_CoralWash_Revised.png" sea.png
ln -s "$art/Terrain/Level02/PebblePath.png" pebbles.png
for part in motion encodegif; do
    clang++ -std=c++17 -O2 "$source_dir/$part.cpp" -framework CoreGraphics -framework ImageIO -framework CoreFoundation -o "$part"
done
./motion
encode() {
    local file="$1" prefix="$2" start="$3" count="$4" i key delay frame
    local args=()
    for ((i=start; i<start+count; ++i)); do
        printf -v frame "frames/%s%02d.png" "$prefix" "$i"
        case "$file" in
            Walk) delay=$((i%3==1?4:3)) ;;
            Full)
                key=$((i%72))
                delay=$((key==0?32:key==71?45:key<12||key>=60?(key%5==2?5:4):(key%3==1?4:3))) ;;
            Emerge) delay=$((i==0?45:i==11?66:i%2?6:5)) ;;
            Retract) delay=$((i==36?42:i==47?63:i%2?6:5)) ;;
        esac
        args+=("$frame" "$delay")
    done
    ./encodegif "out/Crab-$file.gif" "${args[@]}"
}
encode Emerge frame 0 12
encode Walk frame 12 24
encode Retract frame 36 12
encode Full show 0 144
printf 'Rendered in %s\n' "$work"
