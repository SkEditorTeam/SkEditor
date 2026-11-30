#!/usr/bin/env bash
set -e

APP_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
APP_SHARE="${XDG_DATA_HOME:-$HOME/.local/share}/applications"
ICON_DIR="${XDG_DATA_HOME:-$HOME/.local/share}/icons/hicolor/scalable/apps"

mkdir -p "$APP_SHARE" "$ICON_DIR"
cp "$APP_DIR/SkEditor.svg" "$ICON_DIR/dev.skeditor.SkEditor.svg"

cat << EOF > "$APP_SHARE/dev.skeditor.SkEditor.desktop"
[Desktop Entry]
Name=SkEditor
Comment=An app for editing Skript files
Exec="$APP_DIR/SkEditor" %F
Icon=dev.skeditor.SkEditor
Terminal=false
Type=Application
Categories=Development;TextEditor;IDE;
MimeType=text/plain;
StartupWMClass=SkEditor
EOF

chmod +x "$APP_DIR/SkEditor"
update-desktop-database "$APP_SHARE" 2>/dev/null || true
echo "Installed SkEditor desktop entry to $APP_SHARE/dev.skeditor.SkEditor.desktop"