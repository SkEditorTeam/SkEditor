#!/usr/bin/env python3
import argparse
import base64
import binascii
import json
import os
import subprocess
import tempfile
from pathlib import Path

NUGET_ORG_BASE = "https://api.nuget.org/v3-flatcontainer"
NOTRO_BASE = "https://nuget.notro.me/v3/package"


def resolve_url(pkg_dir: Path, name: str, version: str, filename: str) -> str:
    meta_path = pkg_dir / ".nupkg.metadata"
    if meta_path.is_file():
        meta = json.loads(meta_path.read_text(encoding="utf-8"))
        source = meta.get("source", "")
        if "nuget.notro.me" in source:
            return f"{NOTRO_BASE}/{name}/{version}/{filename}"
    return f"{NUGET_ORG_BASE}/{name}/{version}/{filename}"


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("output", help="The output JSON sources file")
    parser.add_argument("project", help="The project file")
    parser.add_argument("--runtime", "-r", nargs="+", required=True)
    parser.add_argument("--destdir", default="nuget-sources")
    args = parser.parse_args()

    sources: dict[str, dict] = {}
    env = {
        **os.environ,
        "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
        "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
    }

    with tempfile.TemporaryDirectory() as tmp:
        for runtime in args.runtime:
            subprocess.run(
                ["dotnet", "restore", "--packages", tmp, "-r", runtime, args.project],
                check=True,
                env=env,
            )

        for sha_path in Path(tmp).glob("**/*.nupkg.sha512"):
            pkg_dir = sha_path.parent
            name = pkg_dir.parent.name
            version = pkg_dir.name
            filename = f"{name}.{version}.nupkg"
            sha512 = binascii.hexlify(base64.b64decode(sha_path.read_text())).decode("ascii")

            sources[filename] = {
                "type": "file",
                "url": resolve_url(pkg_dir, name, version, filename),
                "sha512": sha512,
                "dest": args.destdir,
                "dest-filename": filename,
            }

    output_list = sorted(sources.values(), key=lambda x: x["dest-filename"])
    Path(args.output).write_text(json.dumps(output_list, indent=4) + "\n", encoding="utf-8")
    print(f"Wrote {len(output_list)} packages to {args.output}")


if __name__ == "__main__":
    main()