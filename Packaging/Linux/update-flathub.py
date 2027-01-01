#!/usr/bin/env python3
import argparse
import difflib
import re
from pathlib import Path
from xml.sax.saxutils import escape


def extract_summary(notes: str) -> str:
    for line in notes.splitlines():
        s = line.strip()
        if not s or s.startswith(("#", "!", "<", "|", "---", "```")):
            continue
        s = re.sub(r"\[([^\]]+)\]\([^)]+\)", r"\1", s)
        s = re.sub(r"[*_`]", "", s).strip()
        if len(s) >= 10:
            return s[:220]
    return "See the full release notes on GitHub."


def make_metainfo_patch(metainfo_path: Path, version: str, date: str, url: str, summary: str) -> str:
    with metainfo_path.open("r", encoding="utf-8", newline="") as fp:
        old_text = fp.read()
    if f'version="{version}"' in old_text:
        return ""

    eol = "\r\n" if "\r\n" in old_text else "\n"
    block = (
        f'        <release version="{escape(version)}" date="{escape(date)}">{eol}'
        f'            <url type="details">{escape(url)}</url>{eol}'
        f"            <description>{eol}"
        f"                <p>{escape(summary)}</p>{eol}"
        f"            </description>{eol}"
        f"        </release>{eol}"
    )
    anchor = f"    <releases>{eol}"
    new_text = old_text.replace(anchor, anchor + block, 1)
    if new_text == old_text:
        raise RuntimeError("Could not find <releases> tag in metainfo.xml")

    rel = "Packaging/Linux/dev.skeditor.SkEditor.metainfo.xml"
    diff = difflib.unified_diff(
        old_text.splitlines(keepends=True),
        new_text.splitlines(keepends=True),
        fromfile=f"a/{rel}",
        tofile=f"b/{rel}",
        lineterm="\n",
    )
    return "".join(diff)


def update_manifest(yaml_path: Path, tag: str, commit: str, has_patch: bool) -> None:
    text = yaml_path.read_text(encoding="utf-8")
    text, n_tag = re.subn(r"(?m)^(\s*tag:\s*).*$", rf"\g<1>{tag}", text, count=1)
    text, n_com = re.subn(r"(?m)^(\s*commit:\s*).*$", rf"\g<1>{commit}", text, count=1)
    if n_tag != 1 or n_com != 1:
        raise RuntimeError("Could not update tag/commit in manifest YAML")

    if has_patch and "metainfo-release.patch" not in text:
        text, n_src = re.subn(
            r"(?m)^([^\S\n]*-\s*\./nuget-sources\.json)[^\S\n]*$",
            r"\1\n      - type: patch\n        path: metainfo-release.patch",
            text,
            count=1,
        )
        if n_src != 1:
            raise RuntimeError("Could not add metainfo-release.patch to sources")

    if not text.endswith("\n"):
        text += "\n"
    yaml_path.write_text(text, encoding="utf-8")


def main() -> None:
    p = argparse.ArgumentParser()
    p.add_argument("--tag", required=True)
    p.add_argument("--commit", required=True)
    p.add_argument("--date", required=True)
    p.add_argument("--url", required=True)
    p.add_argument("--notes-file", type=Path, required=True)
    p.add_argument("--metainfo", type=Path, required=True)
    p.add_argument("--flathub-dir", type=Path, required=True)
    args = p.parse_args()

    version = args.tag.lstrip("v")
    summary = extract_summary(args.notes_file.read_text(encoding="utf-8"))
    patch_text = make_metainfo_patch(args.metainfo, version, args.date, args.url, summary)

    patch_path = args.flathub_dir / "metainfo-release.patch"
    if patch_text:
        with patch_path.open("w", encoding="utf-8", newline="") as fp:
            fp.write(patch_text)

    update_manifest(
        args.flathub_dir / "dev.skeditor.SkEditor.yaml",
        args.tag,
        args.commit,
        has_patch=bool(patch_text),
    )
    print(f"Updated manifest for {args.tag} ({args.commit[:8]}), patch={'yes' if patch_text else 'skipped'}")


if __name__ == "__main__":
    main()
