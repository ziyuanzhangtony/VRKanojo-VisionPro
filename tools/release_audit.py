#!/usr/bin/env python3
"""Read only Unity BuildSettings and a previously captured simulator log.

Example (Python 3.10 + UnityPy 1.25.4):
PYTHONPATH=work/pc-check python3 -B work/parity/audit/release_audit.py \
    --project ~/Desktop/VRKanojo-VisionPro --log work/parity/probe.out \
    --output work/parity/audit/release.md
Omit --log if no loading test has been run. Never starts Unity or a simulator.
"""
import argparse
import re
import sys
from collections import Counter, defaultdict
from dataclasses import dataclass
from datetime import datetime
from pathlib import Path, PurePosixPath

import UnityPy

PRODUCT = "VRKanojo2018VisionPro"
FOLDERS = {"Assets/WindowsPlayer": "Player", "Assets/WindowsScenes": "Scenes"}
PROBE = re.compile(
    r"\bPC_PROBE\s+index=(\d+)\s+scene=(.+?)\s+roots=(\d+)\s+"
    r"components=(\d+)\s+missing=(\d+)(?=\s|$)"
)


def escape(text):
    return str(text).replace("|", r"\|").replace("\n", " ")


def nonempty(path):
    return path.is_file() and path.stat().st_size > 0


@dataclass
class Build:
    name: str
    version: str
    paths: list[PurePosixPath]
    mtime: float
    missing: set[int]

    @property
    def names(self):
        return [p.stem for p in self.paths]

    def status(self, index, wanted):
        if index >= len(self.paths):
            return "未登记"
        path = self.paths[index]
        if index in self.missing:
            return "缺少文件"
        if path.stem != wanted:
            return f"异名 `{escape(path.stem)}`"
        return FOLDERS.get(path.parent.as_posix(), f"同名 `{escape(path.parent)}`")


def inspect(label, data):
    manager = data / "globalgamemanagers"
    env = UnityPy.load(manager.read_bytes())
    records = [o for o in env.objects if o.type.name == "BuildSettings"]
    if len(records) != 1:
        raise ValueError(f"{label} 缺少唯一的 BuildSettings")
    settings = records[0].read_typetree()
    paths = [PurePosixPath(p) for p in settings["scenes"]]
    if not paths or any(p.suffix != ".unity" for p in paths):
        raise ValueError(f"{label} 的场景清单为空或包含非法路径")
    missing = {i for i in range(len(paths)) if not nonempty(data / f"level{i}")}
    return Build(label, settings["m_Version"], paths, manager.stat().st_mtime, missing)


def parse_probes(text, pc, sim):
    # Scene names may contain spaces. Disallow duplicate load results, missing
    # fields and merged runs so no partial test is mistaken for a complete one.
    records = defaultdict(list)
    errors = {int(s) for s in re.findall(r"\bPC_PROBE_ERROR\s+index=(\d+)", text)}
    bad = outside = 0
    for line in text.splitlines():
        if "PC_PROBE" not in line:
            continue
        hit = PROBE.search(line)
        if not hit:
            if re.search(r"\bPC_PROBE\s+index\b", line):
                bad += 1
            continue
        i, scene, roots, components, missing = hit.groups()
        idx = int(i)
        if idx >= len(pc.names):
            outside += 1
            continue
        records[idx].append((scene, int(roots), int(components), int(missing)))

    statuses = []
    totals = Counter()
    for i, name in enumerate(pc.names):
        rows = records[i]
        if not rows:
            statuses.append("未记录")
            continue
        if len(rows) != 1:
            statuses.append(f"重复 {len(rows)} 次")
            continue
        actual, roots, components, missing = rows[0]
        if actual != name:
            statuses.append(f"异名 `{escape(actual)}`")
            continue
        if sim and (i >= len(sim.paths) or sim.names[i] != name or i in sim.missing):
            statuses.append("与包不符")
            continue
        if not roots or not components or components < roots:
            statuses.append(f"数量异常 {roots}/{components}")
            continue
        if missing:
            statuses.append(f"缺失组件 {missing}")
            continue
        if i in errors:
            statuses.append("运行日志报错")
            continue
        statuses.append("通过")
        totals.update(roots=roots, components=components, passed=1)
    return statuses, totals, bad, outside


def fmt(timestamp):
    return datetime.fromtimestamp(timestamp).astimezone().strftime("%Y-%m-%d %H:%M:%S %z")


def report(project, sim_app=None, device_app=None, log=None):
    unity = project / "UnityProject"
    pc = inspect("Windows 原版", project / "game/VR_Kanojo_Data")
    total = len(pc.paths)
    if pc.missing:
        raise ValueError(f"Windows 原版缺少 level 文件，索引 {sorted(pc.missing)}")
    have = [nonempty(unity / path) for path in pc.paths]
    builds = []
    for label, sdk, app in (("模拟器", "xrsimulator", sim_app), ("真机包", "xros", device_app)):
        target = app or unity / f"Library/{PRODUCT}-{sdk}/Build/Products/Debug-{sdk}/{PRODUCT}.app"
        data = target.expanduser() / "Data"
        if nonempty(data / "globalgamemanagers"):
            builds.append((label, inspect(label, data)))
        else:
            builds.append((label, None))
    sim = builds[0][1]
    lines = [
        "# VR Kanojo 2018 VisionPro 场景核查", "",
        f"Windows 原版登记 **{total}** 个场景。本机 Unity 工程保留了 **{sum(have)}/{total}** 个同路径的场景文件。",
        "",
        "**打包和加载均不代表可玩。** 这里不验证菜单能否到达、剧情分支、角色与道具、声音、画面或实时交互。"
        "真机包数据来自 Mac 上的应用文件，无法证明头显已安装或运行。",
        "", "## 构建清单", "",
        "| 来源 | Unity 版本 | 场景总数 | 同索引同名且有文件 | 清单修改时间 |",
        "| --- | --- | ---: | ---: | --- |",
    ]
    for label, build in [(pc.name, pc), *builds]:
        if not build:
            lines.append(f"| {label} | 未找到本地清单 | — | — | — |")
            continue
        matches = sum(a == b and i not in build.missing
                      for i, (a, b) in enumerate(zip(pc.names, build.names)))
        lines.append(f"| {label} | {build.version} | {len(build.paths)} | {matches}/{total} | {fmt(build.mtime)} |")
    lines += ["", "读取各包的 `globalgamemanagers → BuildSettings.scenes`，按 Windows 索引与文件名逐项比对，"
              "并检查对应的 `levelN` 文件非空。目录允许不同。"]
    for label, build in builds:
        if not build:
            continue
        if len(build.paths) > total:
            lines.append(f"- {label}额外登记了 " +
                         "、".join(f"`{i} {escape(p.stem)}`" for i, p in enumerate(build.paths) if i >= total) + "。")
        if build.missing:
            lines.append(f"- {label}缺少场景文件，索引为 {sorted(build.missing)}。")
    lines += ["", "## 模拟器隔离加载", ""]
    statuses = ["未核实"] * total
    if log is None:
        lines.append("未提供加载日志，不能确认是否执行过逐场测试。")
    elif not log.is_file():
        lines.append(f"未找到指定日志 `{escape(log.name)}`，逐场加载结果未知。")
    else:
        text = log.read_text(encoding="utf-8", errors="replace")
        statuses, counts, bad, outside = parse_probes(text, pc, sim)
        lines.append(f"日志 `{escape(log.name)}` 中有 **{counts['passed']}/{total}** 个场景符合检查条件。"
                     f"这些记录共读到 {counts['roots']} 个根对象、{counts['components']} 个组件。")
        finished = re.findall(r"\bPC_PROBE_DONE\s+count=(\d+)\b", text)
        order = [int(m.group(1)) for m in PROBE.finditer(text)]
        if not order:
            lines.append("没有完整的逐场记录，无法确认测试是否开始。")
        elif order != list(range(total)):
            lines.append("记录未按原版索引完整排列，需核查缺失、乱序或重复加载情况。")
        elif finished != [str(total)]:
            lines.append("未找到与原版场景数一致的唯一结束标记，无法确认整轮测试正常结束。")
        elif counts['passed'] == total and not (bad or outside or "PC_PROBE_ERROR" in text):
            lines.append(f"按顺序读到索引 0 至 {total - 1}，日志有完整结束标记，未记录缺失组件。")
        if "PC_PROBE_ERROR" in text:
            lines.append("检测到加载测试报错，需核查原始日志。")
        if bad or outside:
            lines.append(f"另有 {bad} 条字段不完整、{outside} 条索引越界的记录，整份日志需复核。")
        if not sim:
            lines.append("未找到模拟器包，日志仅与 PC 清单核对。")
        elif log.stat().st_mtime < sim.mtime:
            lines.append("**日志早于当前模拟器包，不能据此确认本次构建的加载结果。**")
    lines += ["", "测试按索引隔离加载场景，禁用旧脚本，仅检查反序列化。"
              "每场只接受一条索引和名称相符的记录，根对象和组件数须合理，缺失组件数须为零。",
              "", "## 逐场对照", "",
              "PC 列省略 `Assets/Scene/` 和 `.unity`。模拟器和真机两列标明实际登记目录。"
              "`Player` 指 `Assets/WindowsPlayer/`，`Scenes` 指 `Assets/WindowsScenes/`。"
              "两者都是适配副本。索引顺序不表示游玩顺序。",
              "", "| PC 索引 | 场景 | 模拟器 | 真机包 | 隔离加载 |",
              "| ---: | --- | --- | --- | --- |"]
    for i, path in enumerate(pc.paths):
        pcname = path.stem if path.parent.as_posix() == "Assets/Scene" else path.as_posix()
        exported = "" if have[i] else "（缺少导出文件）"
        cells = " | ".join(b.status(i, path.stem) if b else "未读取" for _, b in builds)
        lines.append(f"| {i} | `{escape(pcname)}`{exported} | {cells} | {statuses[i]} |")
    return "\n".join(lines) + "\n"


def main():
    ap = argparse.ArgumentParser(description="核对 Windows 原版和两端 Unity 构建的场景清单与模拟器加载日志。")
    ap.add_argument("--project", type=Path, default=Path.home() / "Desktop/VRKanojo-VisionPro")
    ap.add_argument("--log", type=Path, help="含 PC_PROBE 逐场记录的模拟器 .out 文件")
    ap.add_argument("--output", type=Path, help="Markdown 输出文件，省略时输出至终端")
    ap.add_argument("--sim-app", type=Path, help="指定模拟器 .app 路径")
    ap.add_argument("--device-app", type=Path, help="指定真机 .app 路径")
    args = ap.parse_args()
    if args.output and args.output.suffix.lower() != ".md":
        ap.error("--output 仅支持 .md 文件")
    try:
        text = report(args.project.expanduser(), args.sim_app, args.device_app,
                      args.log.expanduser() if args.log else None)
        if args.output:
            args.output.expanduser().write_text(text, encoding="utf-8")
        else:
            sys.stdout.write(text)
    except (OSError, ValueError, KeyError) as error:
        ap.error(str(error))


if __name__ == "__main__":
    main()
