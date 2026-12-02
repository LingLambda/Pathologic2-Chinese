#!/usr/bin/env python3
"""《瘟疫2》简体中文本地化维护工具（仅依赖标准库）。

用法：
  python tools/l10n.py normalize            # 统一标点/术语（就地改写译文文件）
  python tools/l10n.py check --game <游戏目录>  # 与游戏当前英文文本比对：缺失键、标签/占位符不一致
  python tools/l10n.py stats --game <游戏目录>  # 翻译覆盖率

仓库内文件为 UTF-8（带 BOM）+ LF；游戏按 \r 或 \n 分行，两种换行都能正确读取。
每行格式为 "<键> <文本>"，换行写作字面量 \\n。
"""
from __future__ import annotations

import argparse
import re
import sys
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
LANG = "ChineseSimplified"

# 仓库内路径（相对 ROOT）与游戏内对应英文文件（相对游戏根目录）
VM_PROJECTS = ("PathologicSandbox", "PathologicHaruspexIntro", "PathologicPlagueIntro")
FILES: list[tuple[str, str]] = [
    (f"Data/VirtualMachine/{p}/Localizations/{LANG}.txt", f"Data/VirtualMachine/{p}/Localizations/English.txt")
    for p in VM_PROJECTS
] + [
    (f"Pathologic_Data/StreamingAssets/Localizations/{LANG}.txt", "Pathologic_Data/StreamingAssets/Localizations/English.txt"),
    (
        f"Pathologic_Data/StreamingAssets/Localizations/Subtitles_{LANG}.txt",
        "Pathologic_Data/StreamingAssets/Localizations/Subtitles_English.txt",
    ),
]

CJK = "\u3400-\u9fff\uf900-\ufaff"
HAS_CJK = re.compile(f"[{CJK}]")
# 必须与英文原文保持一致的标记：富文本标签、占位符、{嵌套键}、字面量 \n
TOKEN = re.compile(r"<[^<>]+>|\{[^{}]*\}|\\n")


def read_table(path: Path) -> dict[str, str]:
    raw = path.read_bytes()
    text = raw.decode("utf-16") if raw[:2] in (b"\xff\xfe", b"\xfe\xff") else raw.decode("utf-8-sig")
    table: dict[str, str] = {}
    for line in re.split(r"[\r\n]+", text):
        if not line:
            continue
        key, _, value = line.partition(" ")
        table[key] = value
    return table


def write_table(path: Path, table: dict[str, str]) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    body = "\n".join(f"{k} {v}" for k, v in table.items()) + "\n"
    path.write_bytes(b"\xef\xbb\xbf" + body.encode("utf-8"))


# ---------------------------------------------------------------- normalize

# 术语统一（旧译 → 新译），见 docs/glossary.md
TERMS = [
    ("城镇大厅", "市政厅"),
    ("萨普洛夫", "萨布罗夫"),
    ("萨普洛娃", "萨布罗娃"),
    ("金族语", "草原语"),
    ("金人语", "草原语"),
    ("族人语", "草原语"),
    ("金族人", "族人"),
    ("金族", "族人"),
    ("金语", "草原语"),
    ("大草原", "草原"),
    ("骨头层面", "骨层"),
    ("血肉层面", "血层"),
    ("神经层面", "神经层"),
]

_CJKP = f"{CJK}，。！？；：、…—“”‘’（）《》"
_HALF = {"?": "？", "!": "！", ",": "，", ":": "：", ";": "；"}


def _quotes(s: str) -> str:
    if s.count('"') % 2:
        return s
    out, open_ = [], True
    for ch in s:
        if ch == '"':
            out.append("“" if open_ else "”")
            open_ = not open_
        else:
            out.append(ch)
    return "".join(out)


def normalize_value(s: str) -> str:
    if not HAS_CJK.search(s):
        return s
    for old, new in TERMS:
        s = s.replace(old, new)
    s = re.sub(r"\.{3,}|…+|。{3,}|\.\.(?=[\s" + CJK + r"])", "……", s)
    s = re.sub(r"(?<![—-])(?:—|--)(?![—-])", "——", s)
    s = re.sub(r"—{3,}", "——", s)
    s = _quotes(s)
    # 中文语境下的半角标点 → 全角
    s = re.sub(f"(?<=[{_CJKP}])([?!,:;])[ \t]*", lambda m: _HALF[m.group(1)], s)
    s = re.sub(f"[ \t]*([?!,;])(?=[{CJK}“])", lambda m: _HALF[m.group(1)], s)
    # 汉字/全角标点之间多余的空格
    s = re.sub(f"(?<=>)[ \t]+(?=[{_CJKP}])", "", s)
    s = re.sub(f"(?<=[{_CJKP}])[ \t]+(?=[{_CJKP}<])", "", s)
    return s.strip(" \t")


def cmd_normalize(_: argparse.Namespace) -> int:
    for rel, _en in FILES:
        path = ROOT / rel
        if not path.exists():
            continue
        table = read_table(path)
        changed = 0
        for k, v in table.items():
            nv = normalize_value(v)
            if nv != v:
                table[k] = nv
                changed += 1
        write_table(path, table)
        print(f"{rel}: {changed} 行已规范化")
    return 0


# ---------------------------------------------------------------- check / stats


def tokens(s: str) -> Counter:
    return Counter(TOKEN.findall(s))


def cmd_check(args: argparse.Namespace) -> int:
    game = Path(args.game)
    problems = 0
    for rel, en_rel in FILES:
        zh_path, en_path = ROOT / rel, game / en_rel
        if not zh_path.exists():
            print(f"[缺少文件] {rel}")
            problems += 1
            continue
        zh, en = read_table(zh_path), read_table(en_path)
        for k, ev in en.items():
            zv = zh.get(k)
            if zv is None:
                print(f"[缺少键] {rel}: {k}")
                problems += 1
            elif zv and ev and tokens(zv) != tokens(ev):
                print(f"[标记不一致] {rel}: {k}\n  EN: {ev}\n  ZH: {zv}")
                problems += 1
        for k in zh.keys() - en.keys():
            if k:
                print(f"[多余键] {rel}: {k}")
    print(f"共 {problems} 处问题")
    return 1 if problems else 0


def cmd_stats(args: argparse.Namespace) -> int:
    game = Path(args.game)
    for rel, en_rel in FILES:
        zh, en = read_table(ROOT / rel), read_table(game / en_rel)
        total = [k for k, v in en.items() if v.strip()]
        done = [k for k in total if HAS_CJK.search(zh.get(k, "")) or zh.get(k, "").strip() == en[k].strip()]
        print(f"{rel}: {len(done)}/{len(total)} ({len(done) / max(len(total), 1):.1%})")
    return 0


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = ap.add_subparsers(dest="cmd", required=True)
    sub.add_parser("normalize").set_defaults(func=cmd_normalize)
    for name, func in (("check", cmd_check), ("stats", cmd_stats)):
        p = sub.add_parser(name)
        p.add_argument("--game", required=True, help="游戏根目录（含 Pathologic.exe）")
        p.set_defaults(func=func)
    args = ap.parse_args()
    return args.func(args)


if __name__ == "__main__":
    sys.exit(main())
