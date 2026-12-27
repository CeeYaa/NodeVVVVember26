#!/usr/bin/env python3
"""Add (or update) a Non-Steam shortcut on the Steam Deck, with a fixed Proton version and a prepared prefix.

Runs ON the Deck (copied there by the caller). Steam must not be running, it rewrites both files on exit.

  python3 deck_shortcut.py dump
  python3 deck_shortcut.py add --name "Nodevember Input Test" --exe /home/deck/.../InputTestApp.exe \
          --proton proton_10 --prefix /home/deck/.../compat_inputtest

Prints the shortcut's app id and the game id for steam://rungameid/<gameid>.
"""
from __future__ import annotations

import argparse
import binascii
import glob
import os
import re
import shutil
import struct
import sys
import time

STEAM = os.path.expanduser("~/.local/share/Steam")


# --- binary VDF (shortcuts.vdf) ---------------------------------------------------------------
def _cstr(data: bytes, i: int) -> tuple[str, int]:
    end = data.index(b"\0", i)
    return data[i:end].decode("utf-8", "replace"), end + 1


def parse_binary(data: bytes, i: int = 0) -> tuple[dict, int]:
    node: dict = {}
    while i < len(data):
        kind = data[i]
        i += 1
        if kind == 0x08:
            return node, i
        key, i = _cstr(data, i)
        if kind == 0x00:
            node[key], i = parse_binary(data, i)
        elif kind == 0x01:
            node[key], i = _cstr(data, i)
        elif kind == 0x02:
            node[key] = struct.unpack_from("<I", data, i)[0]
            i += 4
        else:
            raise ValueError(f"unknown VDF type {kind:#x} at {i}")
    return node, i


def dump_binary(node: dict) -> bytes:
    out = bytearray()
    for key, value in node.items():
        k = key.encode() + b"\0"
        if isinstance(value, dict):
            out += b"\x00" + k + dump_binary(value)
        elif isinstance(value, int):
            out += b"\x02" + k + struct.pack("<I", value & 0xFFFFFFFF)
        else:
            out += b"\x01" + k + str(value).encode() + b"\0"
    out += b"\x08"
    return bytes(out)


def shortcut_appid(exe_quoted: str, name: str) -> int:
    return (binascii.crc32((exe_quoted + name).encode()) & 0xFFFFFFFF) | 0x80000000


# --- text VDF (config.vdf) CompatToolMapping ----------------------------------------------------
def set_compat_tool(config_path: str, appid: int, tool: str) -> None:
    text = open(config_path, encoding="utf-8").read()
    m = re.search(r'(\n(\t*)"CompatToolMapping"\n\t*\{\n)', text)
    if not m:
        raise SystemExit("CompatToolMapping not found in config.vdf")
    indent = m.group(2) + "\t"
    entry_re = re.compile(rf'\n{indent}"{appid}"\n{indent}\{{.*?\n{indent}\}}', re.S)
    entry = (f'\n{indent}"{appid}"\n{indent}{{\n{indent}\t"name"\t\t"{tool}"\n'
             f'{indent}\t"config"\t\t""\n{indent}\t"priority"\t\t"250"\n{indent}}}')
    start = m.end()
    if entry_re.search(text, start):
        text = entry_re.sub(entry, text, count=1)
    else:
        text = text[:start - 1] + entry + text[start - 1:]
    open(config_path, "w", encoding="utf-8").write(text)


def main() -> int:
    p = argparse.ArgumentParser()
    p.add_argument("mode", choices=["dump", "add"])
    p.add_argument("--name")
    p.add_argument("--exe")
    p.add_argument("--proton", default="proton_10")
    p.add_argument("--prefix", help="prepared compatdata folder to copy in (only if none exists yet)")
    a = p.parse_args()

    files = glob.glob(f"{STEAM}/userdata/*/config/shortcuts.vdf")
    if len(files) != 1:
        raise SystemExit(f"expected one shortcuts.vdf, found {files}")
    path = files[0]
    data = open(path, "rb").read()
    root, _ = parse_binary(data)
    shortcuts = root.setdefault("shortcuts", {})

    if a.mode == "dump":
        for idx, entry in shortcuts.items():
            print(idx, entry.get("AppName") or entry.get("appname"), entry.get("appid"), entry.get("Exe") or entry.get("exe"))
        if shortcuts:
            print("keys:", list(next(iter(shortcuts.values())).keys()))
        return 0

    if os.system("pgrep -x steam >/dev/null") == 0:
        raise SystemExit("Steam is running; shut it down first (steam -shutdown).")

    exe_quoted = f'"{a.exe}"'
    appid = shortcut_appid(exe_quoted, a.name)
    stamp = time.strftime("%Y%m%d_%H%M%S")
    shutil.copy2(path, f"{path}.bak-{stamp}")
    config = f"{STEAM}/config/config.vdf"
    shutil.copy2(config, f"{config}.bak-{stamp}")

    entry = {
        "appid": appid, "AppName": a.name, "Exe": exe_quoted,
        "StartDir": f'"{os.path.dirname(a.exe)}/"', "icon": "", "ShortcutPath": "", "LaunchOptions": "",
        "IsHidden": 0, "AllowDesktopConfig": 1, "AllowOverlay": 1, "OpenVR": 0, "Devkit": 0,
        "DevkitGameID": "", "DevkitOverrideAppID": 0, "LastPlayTime": 0, "FlatpakAppID": "", "tags": {},
    }
    existing = next((k for k, v in shortcuts.items() if v.get("appid") == appid), None)
    key = existing if existing is not None else str(max((int(k) for k in shortcuts), default=-1) + 1)
    shortcuts[key] = entry
    open(path, "wb").write(b"\x00shortcuts\x00" + dump_binary(shortcuts) + b"\x08")

    set_compat_tool(config, appid, a.proton)

    if a.prefix:
        target = f"{STEAM}/steamapps/compatdata/{appid}"
        if not os.path.exists(target):
            shutil.copytree(a.prefix, target, symlinks=True)

    gameid = (appid << 32) | 0x02000000
    print(f"appid={appid} gameid={gameid} entry={key} backup=.bak-{stamp}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
