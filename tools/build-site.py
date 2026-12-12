#!/usr/bin/env python3
"""Builds the versioned docs website: one DocFX build per version, each in its own folder.

    python3 tools/build-site.py --out _site latest=. 0.1=../release-0.1

Each NAME=FOLDER pair is a checkout of the manual (a branch of this repository). The site's look
(docfx.json, template/, images/) always comes from the checkout this script lives in, so every version
gets the same top bar, version dropdown and banner, and release branches only ever hold manual pages.

Besides the version folders it writes, at the top of the site:
    versions.json  the version list the dropdown reads: releases newest first, then "latest"
    index.html     sends visitors to the newest release
    404.html       forwards old links from before versioning (/manual/...) to the newest release,
                   and a page missing from one version to that version's front page

--base is the site's path on the host (/Mantra.Docs/ on GitHub Pages); 404.html needs it because
GitHub Pages serves it at whatever address was asked for.
"""

import argparse
import json
import re
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

TOOLS = Path(__file__).resolve().parent.parent  # the checkout that owns the look
SHARED = ["docfx.json", "template", "images"]


def version_key(name):
    """Releases sort newest first by number; "latest" goes after them."""
    if name == "latest":
        return (1, ())
    return (0, tuple(-int(p) for p in name.split(".")))


def build_version(name, source, out, docfx):
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp) / "src"
        shutil.copytree(source, work, ignore=shutil.ignore_patterns(".git", "_site", "obj", "bin"))
        for item in SHARED:
            src = TOOLS / item
            if src.is_dir():
                shutil.copytree(src, work / item, dirs_exist_ok=True)
            else:
                shutil.copy2(src, work / item)

        config = json.loads((work / "docfx.json").read_text())
        meta = config["build"]["globalMetadata"]
        meta["_appFooter"] = "Mantra documentation, " + ("latest (next release)" if name == "latest" else "version " + name)
        (work / "docfx.json").write_text(json.dumps(config, indent=2))

        target = (out / name).resolve()
        print(f"== {name}: {source} -> {target}", flush=True)
        subprocess.run([docfx, "docfx.json", "--warningsAsErrors", "-o", str(target)], cwd=work, check=True)


def main():
    parser = argparse.ArgumentParser(description="Build the versioned docs site.")
    parser.add_argument("--out", default="_site", help="output folder (default _site)")
    parser.add_argument("--base", default="/Mantra.Docs/", help="the site's path on the host")
    parser.add_argument("--docfx", default="docfx", help="the docfx command")
    parser.add_argument("versions", nargs="+", metavar="NAME=FOLDER")
    args = parser.parse_args()

    versions = {}
    for pair in args.versions:
        name, _, folder = pair.partition("=")
        if not re.fullmatch(r"latest|\d+\.\d+", name) or not folder:
            sys.exit(f"bad version {pair!r}: use latest=FOLDER or MAJOR.MINOR=FOLDER")
        versions[name] = Path(folder).resolve()

    out = Path(args.out).resolve()
    if out.exists():
        shutil.rmtree(out)
    out.mkdir(parents=True)

    names = sorted(versions, key=version_key)
    for name in names:
        build_version(name, versions[name], out, args.docfx)

    releases = [n for n in names if n != "latest"]
    default = releases[0] if releases else "latest"

    (out / "versions.json").write_text(json.dumps([{"label": n, "url": n + "/"} for n in names], indent=2) + "\n")

    redirect = (TOOLS / "tools" / "site" / "index.html").read_text().replace("{{DEFAULT}}", default)
    (out / "index.html").write_text(redirect)

    not_found = (TOOLS / "tools" / "site" / "404.html").read_text()
    not_found = not_found.replace("{{BASE}}", args.base).replace("{{DEFAULT}}", default)
    not_found = not_found.replace("{{VERSIONS}}", json.dumps(names))
    (out / "404.html").write_text(not_found)

    (out / ".nojekyll").write_text("")
    print(f"Built {', '.join(names)}; the site opens on {default}.")


if __name__ == "__main__":
    main()
