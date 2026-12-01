#!/usr/bin/env bash
# 打包发布：tools/build_release.sh <版本号>，产物在 dist/ 下。
# 依赖：.NET SDK 10、curl、zip（或 7z）。
set -euo pipefail

VERSION="${1:?用法: $0 <版本号，例如 v1.0.0>}"
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
NAME="Pathologic2-Chinese-$VERSION"
OUT="$ROOT/dist/$NAME"
FONT_CACHE="$ROOT/build/fonts"
NOTO="https://raw.githubusercontent.com/notofonts/noto-cjk/main"

rm -rf "$OUT" "$ROOT/dist/$NAME.zip"
mkdir -p "$OUT/fonts" "$FONT_CACHE"

# 思源黑体 / 思源宋体（Noto CJK SC，SIL OFL 1.1）
for f in Sans/SubsetOTF/SC/NotoSansSC-Regular.otf Serif/SubsetOTF/SC/NotoSerifSC-Regular.otf; do
  [ -f "$FONT_CACHE/$(basename "$f")" ] || curl -fSL --retry 3 -o "$FONT_CACHE/$(basename "$f")" "$NOTO/$f"
done
[ -f "$FONT_CACHE/OFL.txt" ] || curl -fSL --retry 3 -o "$FONT_CACHE/OFL.txt" "$NOTO/Sans/LICENSE"
cp "$FONT_CACHE"/*.otf "$FONT_CACHE/OFL.txt" "$OUT/fonts/"

# 译文（目录结构与游戏一致）
(cd "$ROOT" && cp -r --parents \
  Data/VirtualMachine/*/Localizations/ChineseSimplified.txt \
  Pathologic_Data/StreamingAssets/Localizations/ChineseSimplified.txt \
  Pathologic_Data/StreamingAssets/Localizations/Subtitles_ChineseSimplified.txt \
  "$OUT/")

# 安装器：Windows 与 Linux 各一份自包含单文件程序
for rid in win-x64 linux-x64; do
  dotnet publish "$ROOT/installer" -c Release -r "$rid" -o "$ROOT/build/installer-$rid" >/dev/null
done
cp "$ROOT/build/installer-win-x64/Pathologic2-CN-Installer.exe" "$OUT/瘟疫2中文补丁.exe"
cp "$ROOT/build/installer-linux-x64/Pathologic2-CN-Installer" "$OUT/install-linux"

cp "$ROOT/docs/安装说明.txt" "$OUT/"
cp "$ROOT/LICENSE" "$OUT/LICENSE.txt"

cd "$ROOT/dist"
if command -v zip >/dev/null; then zip -qr "$NAME.zip" "$NAME"; else 7z a -tzip -bd "$NAME.zip" "$NAME" >/dev/null; fi
echo "已生成 dist/$NAME.zip"
