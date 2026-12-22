#!/usr/bin/env python3
"""Checks that the Unity project is complete enough to be opened from a clone.

Usage: python3 ci/check_unity_project.py [--fix]

- the files Unity needs to recognise a project are there;
- every asset has a .meta file with a unique GUID, and no .meta is orphaned
  (--fix creates the missing ones with a new GUID);
- the render pipeline and the build scenes point to files that exist;
- a ScriptableObject or MonoBehaviour lives in a file named after it.
"""
import json
import re
import sys
import uuid
from pathlib import Path

PROJECT = Path(__file__).resolve().parent.parent / "Amazigh"
ASSETS = PROJECT / "Assets"
GUID = re.compile(r"guid: ([0-9a-f]{32})")
UNITY_CLASS = re.compile(r"public class (\w+)\s*:\s*(?:MonoBehaviour|ScriptableObject)\b")

# Reference between settings: (file, expected target)
LINKS = [
    ("ProjectSettings/GraphicsSettings.asset", "Assets/Settings/PC_RPAsset.asset"),
    ("ProjectSettings/GraphicsSettings.asset", "Assets/Settings/UniversalRenderPipelineGlobalSettings.asset"),
    ("ProjectSettings/QualitySettings.asset", "Assets/Settings/PC_RPAsset.asset"),
    ("ProjectSettings/QualitySettings.asset", "Assets/Settings/Mobile_RPAsset.asset"),
    ("Assets/Settings/PC_RPAsset.asset", "Assets/Settings/PC_Renderer.asset"),
    ("Assets/Settings/Mobile_RPAsset.asset", "Assets/Settings/Mobile_Renderer.asset"),
    ("Assets/Settings/UniversalRenderPipelineGlobalSettings.asset", "Assets/Settings/DefaultVolumeProfile.asset"),
    ("Assets/Scenes/SampleScene.unity", "Assets/Settings/SampleSceneProfile.asset"),
]


def meta_of(path):
    return path.with_name(path.name + ".meta")


def read_guid(meta):
    match = GUID.search(meta.read_text(encoding="utf-8"))
    return match.group(1) if match else None


def create_meta(path):
    folder = "folderAsset: yes\n" if path.is_dir() else ""
    meta_of(path).write_text(f"fileFormatVersion: 2\nguid: {uuid.uuid4().hex}\n{folder}", encoding="utf-8")


def check(fix=False):
    errors = []

    for name in ("ProjectSettings/ProjectVersion.txt", "ProjectSettings/ProjectSettings.asset", "Packages/manifest.json"):
        if not (PROJECT / name).is_file():
            errors.append(f"missing file: {name}")
    json.loads((PROJECT / "Packages/manifest.json").read_text(encoding="utf-8"))

    owners = {}
    for path in sorted(ASSETS.rglob("*")):
        name = path.relative_to(PROJECT).as_posix()
        if path.suffix == ".meta":
            if not path.with_suffix("").exists():
                errors.append(f"orphan meta: {name}")
            continue
        if not meta_of(path).exists():
            if not fix:
                errors.append(f"no meta for: {name}")
                continue
            create_meta(path)
        guid = read_guid(meta_of(path))
        if guid is None:
            errors.append(f"no GUID in the meta of: {name}")
        elif guid in owners:
            errors.append(f"GUID shared by {owners[guid]} and {name}")
        else:
            owners[guid] = name

    for source, target in LINKS:
        meta = meta_of(PROJECT / target)
        guid = read_guid(meta) if meta.exists() else None
        if guid is None or guid not in (PROJECT / source).read_text(encoding="utf-8"):
            errors.append(f"{source} does not reference {target}")

    build = (PROJECT / "ProjectSettings/EditorBuildSettings.asset").read_text(encoding="utf-8")
    for scene, guid in re.findall(r"path: (.+)\n\s+guid: ([0-9a-f]{32})", build):
        if owners.get(guid) != scene:
            errors.append(f"build scene not found: {scene}")

    for script in ASSETS.rglob("*.cs"):
        for name in UNITY_CLASS.findall(script.read_text(encoding="utf-8")):
            if name != script.stem:
                errors.append(f"class {name} must be in {name}.cs, not {script.name}")

    return errors, len(owners)


if __name__ == "__main__":
    problems, count = check(fix="--fix" in sys.argv[1:])
    for problem in problems:
        print(f"ERROR {problem}")
    print(f"{count} assets checked, {len(problems)} error(s)")
    sys.exit(1 if problems else 0)
