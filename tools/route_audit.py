#!/usr/bin/env python3
"""Read the two route tables and their command sheets without launching Unity.

PYTHONPATH=work/pc-check python3 -B work/parity/audit/route_audit.py \
    --project ~/Desktop/VRKanojo-VisionPro --output work/parity/audit/routes.md
"""
import argparse
from itertools import zip_longest
import json
from pathlib import Path
import re
import sys
import UnityPy

GROUPS = (
    ("剧情", "vk_storylist_00_000", "vk_adv_00_000", "VK_Adv"),
    ("互动", "vk_interactivelist_00_000", "vk_interactive_00_000", "Interactive"),
)


def pc_tables(path, kind):
    env = UnityPy.load(path.read_bytes())
    tables = {}
    for obj in env.objects:
        if obj.type.name != kind:
            continue
        data = obj.read_typetree()
        key = data["m_Name"]
        if not re.fullmatch(r"[A-Za-z0-9_]+", key) or key in tables:
            raise ValueError("资源表标识异常或重复")
        tables[key] = (data["m_Script"] if kind == "TextAsset" else
                       [r["list"] for r in data["list"]])
    if not tables:
        raise ValueError(f"{path.name} 没有可读的表")
    return tables


def menu_rows(text):
    return [line.split("\t") for line in text.lstrip("\ufeff").splitlines() if line]


def scalar(value):
    # This export stores strings as unquoted, single-quoted or JSON scalars.
    # Never coerce 00, booleans, empty strings, etc. to other data types.
    if value.startswith("'"):
        if not value.endswith("'"):
            raise ValueError("字符串引号不完整")
        return value[1:-1].replace("''", "'")
    if value.startswith('"'):
        return json.loads(value)
    if value.startswith(("|", ">")):
        raise ValueError("出现尚不支持的多行字符串")
    return value


def exported_sheet(path):
    # A missing file is not an empty sheet. Preserve both empty row types,
    # including '- list: []', so all following row indices remain correct.
    if not path.is_file():
        return None
    text = path.read_text(encoding="utf-8-sig")
    if f"\n  m_Name: {path.stem}\n" not in text or "\n  list:\n" not in text:
        raise ValueError(f"{path.stem} 的资源名或表结构不符")
    result = []
    for line in text.partition("\n  list:\n")[2].splitlines():
        if line in ("  - list:", "  - list: []"):
            result.append([])
        elif line.startswith("    - ") and result:
            result[-1].append(scalar(line[6:]))
        else:
            raise ValueError(f"{path.stem} 的第 {len(result)} 行结构异常")
    return result


def registered(path):
    if not path.is_file():
        return None
    text = path.read_text(encoding="utf-8-sig")
    match = re.search(r"\bavailable\s*=\s*new\s+HashSet\s*<string>\s*(?:\(\))?\s*\{([^}]*)\}", text)
    if not match:
        return None
    return set(re.findall(r'"((?:VK_Adv|Interactive):[0-9_]+)"',match[1]))


def commands(rows):
    # Same first-column test as ADVSystem.CommandController.
    return [r[0] for r in rows if r and r[0].startswith("@")]


def changed(a,b):
    return sum(x != y for x,y in zip_longest(a,b,fillvalue=object()))


def cells(a,b):
    return sum(changed(x,y) for x,y in zip_longest(a,b,fillvalue=()))


def pair(a,b):
    return f"{a if a is not None else '缺失'} / {b if b is not None else '缺失'}"


def counts(src, dst, quantity):
    return pair(quantity(src) if src is not None else None,
                quantity(dst) if dst is not None else None)


def entry(src,dst,active):
    def exists(records):
        if records is None:
            return "缺失"
        return "有" if records else "空表"
    fields = [f"{exists(src)} / {exists(dst)}",counts(src,dst,len),
              counts(src,dst,lambda r:len(commands(r)))]
    if src is None or dst is None:
        fields.extend(["—","—","—"])
    else:
        fields.extend([str(changed(src,dst)),str(cells(src,dst)),str(changed(commands(src),commands(dst)))])
    fields.append(active)
    return " | ".join(fields)


def report(project):
    abdata = project / "game/abdata"
    assets = project / "UnityProject/Assets"
    exported = assets / "Bundles/assetbundle"
    cmd = exported / "command/00"
    raw_lists = pc_tables(abdata/"list/vk/00.unity3d","TextAsset")
    raw = pc_tables(abdata/"command/00.unity3d","MonoBehaviour")
    enabled = registered(assets/"Scripts/Assembly-CSharp/WindowsShell.cs")
    menu_ids = set()
    summaries, details = [], []
    for label, listname, prefix, route in GROUPS:
        pc = menu_rows(raw_lists[listname])
        local = exported / f"list/vrkanojo/vk/00/{listname}.txt"
        port = menu_rows(local.read_text(encoding="utf-8-sig")) if local.is_file() else None
        same = numcells = entries = rows = ops = 0
        items = []
        for row in pc:
            if (len(row)!=7 or row[1] != "command/00.unity3d" or row[2] != prefix
                    or not row[0].isdigit() or not re.fullmatch(r"[0-9_]+",row[3])):
                raise ValueError(f"{listname} 中存在异常目标或标识")
            key = f"{prefix}_{row[3]}"
            if key in menu_ids:
                raise ValueError(f"入口重复 {key}")
            menu_ids.add(key)
            src, dst = raw.get(key), exported_sheet(cmd/(key+".asset"))
            active = enabled is not None and f"{route}:{row[3]}" in enabled
            entries += active
            if src is not None:
                same += bool(src) and src == dst
                numcells += sum(len(r) for r in src)
                rows += len(src)
                ops += len(commands(src))
            registration = "未核实" if enabled is None else ("已登记" if active else "未登记")
            items.append(f"| {row[0]} | `{row[3]}` | {entry(src,dst,registration)} |")
        summaries.append(f"| {label} | {counts(pc,port,len)} | {cells(pc,port) if port is not None else '—'} | "
                         f"{same}/{len(pc)} | {rows} | {numcells} | {ops} | "
                         f"{entries if enabled is not None else '未核实'} |")
        details.extend([f"## {label}列表　`{listname}`","",
                        f"脚本前缀为 `{prefix}_`。","",
                        "| 列表索引 | 脚本 ID | 脚本存在 | 表行数 | 指令数 | 差异行 | 差异单元格 | 指令序列差异 | 路由 |",
                        "| ---: | --- | --- | ---: | ---: | ---: | ---: | ---: | --- |", *items,""])

    internal = []
    files = {p.stem for p in cmd.glob("*.asset") if re.fullmatch(r"[A-Za-z0-9_]+", p.stem)}
    for key in sorted((set(raw)|files)-menu_ids):
        src, dst = raw.get(key), exported_sheet(cmd/(key+".asset"))
        reg = "—"
        for _, _, prefix, route in GROUPS:
            if key.startswith(prefix+"_"):
                suffix = key[len(prefix)+1:]
                reg = "未核实" if enabled is None else ("已登记" if f"{route}:{suffix}" in enabled else "未登记")
        internal.append(f"| `{key}` | {entry(src,dst,reg)} |")
    result = [
        "# Windows 原版与 Unity 导出工程的入口脚本核对","",
        "**仅检查源数据和路由登记。** 脚本存在、内容一致或已登记，都不能证明入口已解锁、可进入或可完整游玩。","",
        "| 列表 | 入口数 | 列表差异单元格 | 脚本逐格一致 | 原表行数 | 原表单元格数 | 原表指令数 | 已登记入口数 |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |", *summaries, "",
        "成对的数字或状态按「Windows 原版 / 导出工程」排列。列表以原版的 7 列逐格核对。命令表保留空行和空单元格，"
        "按行列索引比较全部字段。首列以 `@` 开头的行计为指令，指令序列另按名称与顺序比对。",
        "", "原版数据取自 `game/abdata/list/vk/00.unity3d` 和 `game/abdata/command/00.unity3d`。"
        "导出数据取自 `Assets/Bundles/assetbundle`。路由列只核对 `WindowsShell.cs` 的 `available` 集合。","",
        *details, f"## 两张列表之外的内部表（{len(internal)} 份）","",
        "单独列出，不计入列表入口。横线表示未按列表路由登记规则核对。","",
        "| 脚本 ID | 脚本存在 | 表行数 | 指令数 | 差异行 | 差异单元格 | 指令序列差异 | 路由 |",
        "| --- | --- | ---: | ---: | ---: | ---: | ---: | --- |", *internal,
    ]
    return "\n".join(result)+"\n"


def main():
    parser=argparse.ArgumentParser(description="静态核对 PC 列表、命令表与导出工程的数据。")
    parser.add_argument("--project", type=Path, default=Path.home()/"Desktop/VRKanojo-VisionPro")
    parser.add_argument("--output", type=Path, help="输出至指定的 Markdown 文件，默认打印到终端")
    args=parser.parse_args()
    if args.output and args.output.suffix.lower() != ".md":
        parser.error("请使用 .md 文件")
    try:
        summary=report(args.project.expanduser())
        if args.output:
            args.output.expanduser().write_text(summary,encoding="utf-8")
        else:
            sys.stdout.write(summary)
    except (ValueError, KeyError, OSError) as e:
        parser.error(str(e))

if __name__ == "__main__":
    main()
