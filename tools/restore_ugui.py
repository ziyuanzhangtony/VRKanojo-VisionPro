#!/usr/bin/env python3
"""Restore the PC build's uGUI components in new copies of its Unity scenes.

Run after Unity resolves com.unity.ugui, with --project <UnityProject> and
--output <staging directory>. No scenes or metadata are edited in place.
Only m_Script references on the exporter placeholder are replaced.
"""
import argparse
from collections import Counter
from pathlib import Path
import re
import sys
from tempfile import NamedTemporaryFile


# Verified against the matching MonoBehaviour path IDs in PC level0..level29
# and the referenced MonoScripts in globalgamemanagers.assets (version 1.07).
# Negative file IDs are signed in the legacy UnityEngine.UI assembly.
TYPES = {
    -1200242548: "Mask",
    -1184210157: "ToggleGroup",
    -900027084: "Outline",
    -765806418: "Image",
    -619905303: "EventSystem",
    -113659843: "Slider",
    -98529514: "RawImage",
    708705254: "Text",
    1077351063: "StandaloneInputModule",
    1297475563: "VerticalLayoutGroup",
    1301386320: "GraphicRaycaster",
    1392445389: "Button",
    1679637790: "LayoutElement",
    1741964061: "ContentSizeFitter",
    1980459831: "CanvasScaler",
    1997211142: "TouchInputModule",
    2109663825: "Toggle",
}
SCRIPT = re.compile(
    r"^(?P<prefix>[ \t]*m_Script: *\{fileID: *)(?P<id>-?\d+)"
    r"(?P<between>, *guid: *)(?P<guid>[0-9a-f]{32})(?=, *type: *3\})",
    re.MULTILINE,
)


def guid(meta):
    ref = re.search(r"^guid: ([a-f0-9]{32})$", meta.read_text(), re.MULTILINE)
    if not ref:
        raise ValueError(f"Missing GUID in {meta}")
    return ref[1]


def ugui_guids(project):
    # Prefer an embedded package over the resolved package cache.
    runtime = project / "Packages/com.unity.ugui/Runtime"
    if not runtime.is_dir():
        roots = list((project / "Library/PackageCache").glob("com.unity.ugui*/Runtime"))
        if len(roots) != 1:
            raise ValueError(f"Expected a unique com.unity.ugui package, found {roots}")
        runtime = roots[0]
    names = set(TYPES.values())
    result = {}
    for meta in runtime.rglob("*.cs.meta"):
        name = meta.name[:-len(".cs.meta")]
        if name in names:
            if name in result or not meta.with_suffix("").is_file():
                raise ValueError(f"Ambiguous or missing script for {meta}")
            result[name] = guid(meta)
    if set(result) != names:
        raise ValueError(f"Missing uGUI scripts: {sorted(names - set(result))}")
    return result


def restore(project, output):
    project = project.resolve()
    output = output.resolve()
    settings = (project / "ProjectSettings/EditorBuildSettings.asset").read_text()
    sources = [project / path for path in re.findall(
        r"^ +path: (Assets/[^\n]+\.unity)$", settings, re.MULTILINE)]
    if not sources or len({s.name.casefold() for s in sources}) != len(sources):
        raise ValueError("The PC scene list is empty or has duplicate filenames")
    if output.exists() and any(output.samefile(src.parent) for src in sources):
        raise ValueError("Output must be separate from the source scene folders")
    placeholder = guid(project / "Assets/Scripts/Assembly-CSharp/VRKanojoMissingScript.cs.meta")
    scripts = ugui_guids(project)
    counts = Counter()
    prepared = []
    for src in sources:
        dest = output / src.name
        if dest.is_symlink() or (dest.exists() and dest.samefile(src)):
            raise ValueError(f"Refusing to overwrite a linked scene: {dest}")
        raw = src.read_bytes().decode("utf-8")

        def remap(match):
            if match["guid"] != placeholder:
                return match[0]
            kind = TYPES.get(int(match["id"]))
            if not kind:
                raise ValueError(f"Unrecognized placeholder in {src.name}: {match[0]}")
            counts[kind] += 1
            return match["prefix"] + "11500000" + match["between"] + scripts[kind]

        fixed = SCRIPT.sub(remap, raw)
        if placeholder in fixed:
            raise ValueError(f"Unparsed placeholder remains in {src.name}")
        prepared.append((dest, fixed.encode("utf-8"), raw.count(placeholder)))

    # The export reused a MeshFilter ID. Split the reference and definition
    # that belong to the passageway, without touching the PC asset on disk.
    room = (project / 'Assets/Bundles/assetbundle/prefabs/map/00/Map00ADV.prefab').read_text()
    if room.count('--- !u!33 &3310764\n') == 2:
        assert '3310764001' not in room
        for ref in ('--- !u!1 &105360\n', '--- !u!33 &3310764\n'):
            begin=room.rindex(ref)
            end=room.index('\n--- !u!', begin)
            block=room[begin:end]
            assert block.count('3310764') == 1 and ('m_Name: R_passageway' in block or 'm_GameObject: {fileID: 105360}' in block)
            room=room[:begin]+block.replace('3310764','3310764001')+room[end:]
    ids=re.findall(r'^--- !u!\d+ &(\d+)', room, re.M)
    if len(ids)!=len(set(ids)):
        raise ValueError("Duplicate component in Map00ADV")
    prepared.append((output/'Map00ADV.prefab', room.encode('utf-8'), 0))
    # Map01 exported default4 and pencil_0 with a shared Transform id.
    night = (project / 'Assets/Bundles/assetbundle/prefabs/map/01/Map01.prefab').read_text()
    if night.count('--- !u!4 &463479\n') == 2:
        assert '463479001' not in night
        for entry in ('--- !u!1 &164506\n', '--- !u!4 &465771\n', '--- !u!4 &463479\n'):
            start = night.rindex(entry)
            end = night.index('\n--- !u!', start)
            block = night[start:end]
            assert block.count('463479') == 1
            night = night[:start] + block.replace('463479', '463479001') + night[end:]
    ids = re.findall(r'^--- !u!\d+ &(\d+)', night, re.M)
    if len(ids)!=len(set(ids)):
        raise ValueError('Duplicate component in Map01')
    prepared.append((output/'Map01.prefab', night.encode('utf-8'), 0))
    output.mkdir(parents=True, exist_ok=True)
    for dest, content, total in prepared:
        if not dest.is_file() or dest.read_bytes() != content:
            with NamedTemporaryFile(dir=output, suffix=".tmp", delete=False) as f:
                f.write(content)
            Path(f.name).replace(dest)
        print(f"{dest.name}  {total}")
    print(f"{len(sources)} scenes, {sum(counts.values())} restored uGUI components, "
          f"{len(counts)} types, 0 remaining placeholder references")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--project", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args()
    try:
        restore(args.project, args.output)
    except (OSError, ValueError) as error:
        sys.exit(str(error))
