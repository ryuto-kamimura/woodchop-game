# Unity 用の FBX 書き出しスクリプト（Blender 5.3 系）。
# 書き出し設定をここに固定し、2 人が同じ設定で書き出す。手順は docs/art.md。
#
# Blender の Python（MCP の run_python など）から:
#   import runpy, sys
#   sys.argv = ["export_fbx.py", "--part", "Log"]
#   runpy.run_path(r"D:/unity/WoodChop/tools/blender/export_fbx.py", run_name="__main__")
#
# Blender のコマンドラインから:
#   blender -b ArtSource/Log.blend --python tools/blender/export_fbx.py -- --part Log
#
# 既定では Export コレクション内の MESH オブジェクトだけを書き出す。
# 出力先の既定は Temp/BlenderExport/<部品名>.fbx（Unity に取り込む前の一時ファイル）。

import json
import os
import sys
from pathlib import Path

import bpy

PROJECT_ROOT = Path(__file__).resolve().parents[2]
DEFAULT_OUTPUT_DIR = "Temp/BlenderExport"
EXPORT_COLLECTION = "Export"

# docs/art.md の「書き出し設定」と同じ値をここに固定する。
FBX_SETTINGS = {
    "use_selection": True,
    "object_types": {"MESH"},
    "axis_forward": "-Z",
    "axis_up": "Y",
    "apply_unit_scale": True,
    "apply_scale_options": "FBX_SCALE_NONE",
    "global_scale": 1.0,
    "bake_space_transform": True,
    "use_mesh_modifiers": True,
    "mesh_smooth_type": "OFF",
    "use_tspace": False,
    "use_subsurf": False,
    "path_mode": "STRIP",
    "embed_textures": False,
    "bake_anim": False,
    "add_leaf_bones": False,
    "use_custom_props": False,
}


def _parse_args(argv):
    if "--" in argv:
        argv = argv[argv.index("--") + 1 :]
    else:
        argv = argv[1:]
    args = {"part": None, "objects": None, "output": None}
    i = 0
    while i < len(argv):
        key = argv[i]
        if key in ("--part", "--objects", "--output") and i + 1 < len(argv):
            args[key[2:]] = argv[i + 1]
            i += 2
        else:
            raise SystemExit("使い方: export_fbx.py -- [--part <部品名>] [--objects A,B] [--output <fbx のパス>]")
    return args


def _part_name(explicit):
    if explicit:
        return explicit
    stem = Path(bpy.data.filepath).stem if bpy.data.filepath else ""
    if not stem or stem.startswith("_"):
        raise RuntimeError("部品名を --part で指定してください（_Template.blend など _ で始まるファイルからは自動で決めません）。")
    return stem


def _export_objects(explicit_names):
    if explicit_names:
        names = [n.strip() for n in explicit_names.split(",") if n.strip()]
        missing = [n for n in names if bpy.data.objects.get(n) is None]
        if missing:
            raise RuntimeError("オブジェクトがありません: " + ", ".join(missing))
        objects = [bpy.data.objects[n] for n in names]
    else:
        collection = bpy.data.collections.get(EXPORT_COLLECTION)
        if collection is None:
            raise RuntimeError("コレクション '" + EXPORT_COLLECTION + "' がありません。テンプレートから作ったファイルか確認してください。")
        objects = [o for o in collection.all_objects if o.type == "MESH"]

    meshes = [o for o in objects if o.type == "MESH"]
    if not meshes:
        raise RuntimeError("書き出す MESH がありません。部品を '" + EXPORT_COLLECTION + "' コレクションに入れてください。")
    return meshes


def export_part(part, objects=None, output=None):
    part = _part_name(part)

    if bpy.context.object and bpy.context.object.mode != "OBJECT":
        bpy.ops.object.mode_set(mode="OBJECT")

    meshes = _export_objects(objects)
    bpy.ops.object.select_all(action="DESELECT")
    for obj in meshes:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]

    if output:
        out_path = Path(output)
        if not out_path.is_absolute():
            out_path = PROJECT_ROOT / out_path
    else:
        out_path = PROJECT_ROOT / DEFAULT_OUTPUT_DIR / (part + ".fbx")
    out_path.parent.mkdir(parents=True, exist_ok=True)

    bpy.ops.export_scene.fbx(filepath=str(out_path), **FBX_SETTINGS)

    result = {
        "part": part,
        "path": out_path.resolve().as_posix(),
        "bytes": os.path.getsize(out_path),
        "objects": [o.name for o in meshes],
    }
    print("EXPORTED " + json.dumps(result, ensure_ascii=False))
    return result


def main():
    args = _parse_args(list(sys.argv))
    export_part(args["part"], args["objects"], args["output"])


if __name__ == "__main__":
    main()
