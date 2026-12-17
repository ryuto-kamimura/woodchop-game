# Blender のマテリアルを画像に焼き付けるスクリプト（Blender 5.3 系）。
# 焼き付け設定と手順をここに固定し、2 人が同じ手順で部品を作る。手順は docs/art.md。
#
# Blender の Python（MCP の run_python など）から:
#   import runpy, sys
#   sys.argv = ["bake_textures.py", "--part", "Part"]
#   runpy.run_path(r"D:/unity/WoodChop/tools/blender/bake_textures.py", run_name="__main__")
#
# Blender のコマンドラインから:
#   blender -b ArtSource/Part.blend --python tools/blender/bake_textures.py -- --part Part
#
# 焼き付けるメッシュは 1 つ。メッシュに割り当てた元マテリアルを 1 枚の画像
# （BaseColor と Normal、1024px）に焼き付け、M_<部品名> マテリアルへ差し替えて
# .blend を保存する。元マテリアルは Fake User を付けて .blend に残す。

import json
import os
import sys
from pathlib import Path

import bpy

PROJECT_ROOT = Path(__file__).resolve().parents[2]
EXPORT_COLLECTION = "Export"
DEFAULT_OUTPUT_DIR = "Assets/_WoodChop/Art"
DEFAULT_SIZE = 1024
DEFAULT_SAMPLES = 16
MARGIN = 16


def _parse_args(argv):
    if "--" in argv:
        argv = argv[argv.index("--") + 1 :]
    else:
        argv = argv[1:]
    args = {
        "part": None,
        "objects": None,
        "output": None,
        "size": DEFAULT_SIZE,
        "samples": DEFAULT_SAMPLES,
    }
    i = 0
    while i < len(argv):
        key = argv[i]
        if key in ("--part", "--objects", "--output", "--size", "--samples") and i + 1 < len(argv):
            value = argv[i + 1]
            if key in ("--size", "--samples"):
                try:
                    value = int(value)
                except ValueError:
                    raise SystemExit(key + " は整数で指定してください。")
            args[key[2:]] = value
            i += 2
        else:
            raise SystemExit(
                "使い方: bake_textures.py -- [--part <部品名>] [--objects A,B] "
                "[--output <フォルダ>] [--size 1024] [--samples 16]"
            )
    if args["size"] <= 0:
        raise SystemExit("--size は 1 以上にしてください。")
    if args["samples"] <= 0:
        raise SystemExit("--samples は 1 以上にしてください。")
    return args


def _part_name(explicit):
    if explicit:
        return explicit
    stem = Path(bpy.data.filepath).stem if bpy.data.filepath else ""
    if not stem or stem.startswith("_"):
        raise RuntimeError("部品名を --part で指定してください（_Template.blend など _ で始まるファイルからは自動で決めません）。")
    return stem


def _export_meshes(explicit_names):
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
        objects = list(collection.all_objects)

    meshes = [o for o in objects if o.type == "MESH"]
    if not meshes:
        raise RuntimeError("焼き付ける MESH がありません。部品を '" + EXPORT_COLLECTION + "' コレクションに入れてください。")
    if len(meshes) != 1:
        raise RuntimeError(
            "焼き付けは 1 パーツ = 1 メッシュにしてください。今は "
            + str(len(meshes))
            + " 個あります: "
            + ", ".join(o.name for o in meshes)
            + "。メッシュを結合してから実行してください。"
        )
    return meshes[0]


def _source_materials(obj, target_material_name):
    materials = []
    for slot in obj.material_slots:
        mat = slot.material
        if mat is not None and mat not in materials:
            materials.append(mat)
    if not materials:
        raise RuntimeError("メッシュに焼き付け元のマテリアルがありません。先にマテリアルを割り当ててください。")
    if any(m.name == target_material_name for m in materials):
        raise RuntimeError(
            "'"
            + target_material_name
            + "' は焼き付け後のマテリアルです。焼き付け元のマテリアルをメッシュに割り当ててから実行してください"
            + "（元のマテリアルは Fake User で .blend に残っています）。"
        )
    if not obj.data.uv_layers:
        raise RuntimeError("メッシュに UV がありません。UV を展開してから実行してください。")
    return materials


def _remove_temp_image(name):
    old = bpy.data.images.get(name)
    if old is not None:
        bpy.data.images.remove(old)


def _new_image(name, size, colorspace):
    image = bpy.data.images.new(name=name, width=size, height=size, alpha=False, float_buffer=False)
    image.colorspace_settings.name = colorspace
    image.file_format = "PNG"
    return image


def _add_bake_target(material):
    material.use_nodes = True
    node = material.node_tree.nodes.new("ShaderNodeTexImage")
    node.name = "WoodChopBakeTarget"
    node.label = "WoodChopBakeTarget"
    return node


def _activate_bake_image(materials, nodes, image):
    for mat in materials:
        tree = mat.node_tree
        node = nodes[mat.name]
        node.image = image
        for other in tree.nodes:
            other.select = False
        node.select = True
        tree.nodes.active = node


def _save_bake_image(image, path):
    image.filepath_raw = str(path)
    image.file_format = "PNG"
    image.save()


def _set_relative_filepath(image, path, blend_path):
    blend_dir = blend_path.parent
    rel = os.path.relpath(path, blend_dir).replace("\\", "/")
    image.filepath = "//" + rel
    image.source = "FILE"
    image.reload()


def _average_roughness(materials):
    values = []
    for mat in materials:
        if not mat.use_nodes or mat.node_tree is None:
            continue
        bsdf = next((n for n in mat.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None)
        if bsdf is not None and not bsdf.inputs["Roughness"].is_linked:
            values.append(bsdf.inputs["Roughness"].default_value)
    if not values:
        return 0.5
    return sum(values) / len(values)


def _build_material(name, base_image, normal_image, roughness):
    old = bpy.data.materials.get(name)
    if old is not None:
        bpy.data.materials.remove(old)

    material = bpy.data.materials.new(name)
    material.use_nodes = True
    tree = material.node_tree
    tree.nodes.clear()

    output = tree.nodes.new("ShaderNodeOutputMaterial")
    output.location = (300, 0)
    bsdf = tree.nodes.new("ShaderNodeBsdfPrincipled")
    bsdf.location = (0, 0)
    bsdf.inputs["Roughness"].default_value = roughness

    base_tex = tree.nodes.new("ShaderNodeTexImage")
    base_tex.label = "BaseColor"
    base_tex.image = base_image
    base_tex.location = (-500, 200)

    normal_tex = tree.nodes.new("ShaderNodeTexImage")
    normal_tex.label = "Normal"
    normal_tex.image = normal_image
    normal_tex.location = (-500, -200)

    normal_map = tree.nodes.new("ShaderNodeNormalMap")
    normal_map.space = "TANGENT"
    normal_map.location = (-200, -200)

    tree.links.new(bsdf.outputs["BSDF"], output.inputs["Surface"])
    tree.links.new(base_tex.outputs["Color"], bsdf.inputs["Base Color"])
    tree.links.new(normal_tex.outputs["Color"], normal_map.inputs["Color"])
    tree.links.new(normal_map.outputs["Normal"], bsdf.inputs["Normal"])
    return material


def bake_textures(part, objects=None, output=None, size=DEFAULT_SIZE, samples=DEFAULT_SAMPLES):
    part = _part_name(part)
    if not bpy.data.filepath:
        raise RuntimeError("先に ArtSource/<部品名>.blend を保存してから実行してください。")
    blend_path = Path(bpy.data.filepath)

    if bpy.context.object and bpy.context.object.mode != "OBJECT":
        bpy.ops.object.mode_set(mode="OBJECT")

    obj = _export_meshes(objects)
    target_material_name = "M_" + part
    source_materials = _source_materials(obj, target_material_name)

    out_dir = Path(output) if output else PROJECT_ROOT / DEFAULT_OUTPUT_DIR / part
    if not out_dir.is_absolute():
        out_dir = PROJECT_ROOT / out_dir
    out_dir.mkdir(parents=True, exist_ok=True)
    base_path = out_dir / (part + "_BaseColor.png")
    normal_path = out_dir / (part + "_Normal.png")

    _remove_temp_image(part + "_BaseColor")
    _remove_temp_image(part + "_Normal")
    base_image = _new_image(part + "_BaseColor", size, "sRGB")
    normal_image = _new_image(part + "_Normal", size, "Non-Color")

    scene = bpy.context.scene
    old_engine = scene.render.engine
    old_samples = scene.cycles.samples
    old_selection = list(bpy.context.selected_objects)
    old_active = bpy.context.view_layer.objects.active

    nodes = {mat.name: _add_bake_target(mat) for mat in source_materials}
    try:
        scene.render.engine = "CYCLES"
        scene.cycles.device = "CPU"
        scene.cycles.samples = samples
        bake = scene.render.bake
        bake.target = "IMAGE_TEXTURES"
        bake.use_selected_to_active = False
        bake.use_clear = True
        bake.margin = MARGIN
        bake.margin_type = "EXTEND"
        bake.use_pass_direct = False
        bake.use_pass_indirect = False
        bake.use_pass_color = True
        bake.normal_space = "TANGENT"
        bake.normal_r = "POS_X"
        bake.normal_g = "POS_Y"
        bake.normal_b = "POS_Z"

        bpy.ops.object.select_all(action="DESELECT")
        obj.select_set(True)
        bpy.context.view_layer.objects.active = obj

        _activate_bake_image(source_materials, nodes, base_image)
        bpy.ops.object.bake(type="DIFFUSE", pass_filter={"COLOR"})
        _save_bake_image(base_image, base_path)

        _activate_bake_image(source_materials, nodes, normal_image)
        bpy.ops.object.bake(type="NORMAL")
        _save_bake_image(normal_image, normal_path)
    finally:
        for mat in source_materials:
            node = nodes.get(mat.name)
            if node is not None and mat.node_tree is not None:
                mat.node_tree.nodes.remove(node)
        for mat in source_materials:
            mat.use_fake_user = True
        scene.render.engine = old_engine
        scene.cycles.samples = old_samples

    _set_relative_filepath(base_image, base_path, blend_path)
    _set_relative_filepath(normal_image, normal_path, blend_path)
    bake_material = _build_material(target_material_name, base_image, normal_image, _average_roughness(source_materials))

    obj.data.materials.clear()
    obj.data.materials.append(bake_material)
    for polygon in obj.data.polygons:
        polygon.material_index = 0

    bpy.ops.object.select_all(action="DESELECT")
    for other in old_selection:
        if bpy.data.objects.get(other.name) is not None:
            other.select_set(True)
    bpy.context.view_layer.objects.active = old_active
    bpy.ops.wm.save_mainfile()

    result = {
        "part": part,
        "object": obj.name,
        "material": target_material_name,
        "size": size,
        "textures": {
            "base_color": base_path.resolve().as_posix(),
            "normal": normal_path.resolve().as_posix(),
        },
        "saved": blend_path.resolve().as_posix(),
    }
    print("BAKED " + json.dumps(result, ensure_ascii=False))
    return result


def main():
    args = _parse_args(list(sys.argv))
    bake_textures(args["part"], args["objects"], args["output"], args["size"], args["samples"])


if __name__ == "__main__":
    main()
