"""Move numbered Unity build conflicts aside without deleting either version."""
import argparse
import os
from pathlib import Path
import re
from tempfile import mkdtemp


# Finder adds a number before the final extension, even for .assets.resS.
COPY = re.compile(r"(.+?)(?: (?:[2-9]|[1-9][0-9]+))+(\.[^.]+)?")
CACHE = re.compile(r"(?:TypeDb-All|RuntimeInitializeOnLoads)\.json")
DATA = re.compile(
    r"level[0-9]+|boot\.config|unity_builtin_extra|mscorlib\.dll-resources\.dat|"
    r"global-metadata\.dat|(?:TypeDb-All|RuntimeInitializeOnLoads)\.json|"
    r"(?:resources|globalgamemanagers|sharedassets[0-9]+)(?:\.assets(?:\.resS)?|\.resource)?"
)
CODE = re.compile(r".+\.(?:cpp|c)")


def regular(path):
    return not path.is_symlink() and path.is_file()


def conflicts(folder, pattern, recursive=False):
    if not folder.is_dir() or folder.resolve() != folder:
        return
    for parent, dirs, files in os.walk(folder, followlinks=False):
        if not recursive:
            dirs.clear()
        for name in files:
            match = COPY.fullmatch(name)
            if not match:
                continue
            base = match[1] + (match[2] or "")
            if not pattern.fullmatch(base):
                continue
            copy = Path(parent) / name
            if regular(copy) and regular(copy.with_name(base)):
                yield copy


def isolate(stage, root):
    if stage == "pre":
        cache = root / "Library/BuildPlayerData"
        candidates = [p for kind in ("Player", "Editor")
                      for p in conflicts(cache / kind, CACHE)]
        backup = root / "Library/VRKIsolated"
    else:
        candidates = list(conflicts(root / "Data", DATA, recursive=True))
        candidates.extend(conflicts(root / "Il2CppOutputProject/Source/il2cppOutput", CODE))
        # An icon catalog may also contain old, cloud-only Contents copies.
        candidates.extend(conflicts(root / "Unity-VisionOS/Images.xcassets",
                                    re.compile(r"Contents\.json"), recursive=True))
        backup = root.parent / ".VRKIsolated"

    print(f"VRK_ISOLATE {stage} count={len(candidates)}")
    if not candidates:
        return
    if backup.resolve() != backup:
        raise SystemExit(f"Refusing linked backup directory: {backup}")
    backup.mkdir(exist_ok=True)
    dest = Path(mkdtemp(prefix=f"{root.name}-{stage}-", dir=str(backup)))
    print(f"VRK_ISOLATE backup={dest}", flush=True)
    for src in candidates:
        target = dest / src.relative_to(root)
        target.parent.mkdir(parents=True, exist_ok=True)
        # Rename only. Never fall back to deleting a source across volumes.
        src.rename(target)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("stage", choices=("pre", "post"))
    parser.add_argument("root", type=Path, help="Unity project (pre) or Xcode export (post)")
    args = parser.parse_args()
    if not args.root.is_dir():
        parser.error(f"Expected directory: {args.root}")
    isolate(args.stage, args.root.resolve())
