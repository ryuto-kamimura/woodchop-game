# 見た目（3D モデル）の作り方

Blender は部品を作る場所、Unity は配置する場所と分ける。AI は Blender と Unity の両方を MCP で操作する（Unity の `blender_bridge` 経由）。

## 決まっていること

| 項目 | 決定 |
| --- | --- |
| 見た目の方向 | ミドルポリ＋PBR テクスチャ。おもちゃっぽくせず、写真のようなリアルさも追わない。ゲームとして違和感がない程度 |
| 単位 | 1 単位 = 1m。大きさは現実の寸法を目安にし、Game View で見て調整する |
| 元データ | `ArtSource/<部品名>.blend`。`Assets/` の外に置く |
| Unity に入れるもの | 書き出した FBX、テクスチャ、URP のマテリアルだけ。`Assets/_WoodChop/Art/<部品名>/` に置く |
| 書き出し形式 | FBX。GLB は glTFast パッケージが要るので、追加する前に人間に確認する |
| Git LFS | `*.blend` `*.fbx` `*.png` を LFS で扱う（`.gitattributes`）。`*.blend` は `lockable` で、編集前に `git lfs lock` する。各 PC で一度 `git lfs install` を実行する |
| 進め方 | 最初の 1 つ（丸太）で手順を通した。以降はいくつかまとめて作り、グループごとに Unity に入れて Game View で確認する |

## 2 人で並行して作る

`.blend` は差分を合体できない。同じファイルを 2 人で同時に編集すると、片方の作業が消える。そこで、1 部品を 1 人が担当し、編集する前にファイルをロックする。

### 担当

- 1 部品 = 1 人。Issue か Pull Request の本文に `担当: @ユーザー名` と書く。
- 担当以外の人は、その部品の `.blend` と書き出したファイルを編集しない。
- 担当を交代するときは、前の担当者がロックを解除してから、次の担当者がロックする。

### ファイルのロック

作業を始める前に、編集する `.blend` をロックする。

```powershell
git lfs lock ArtSource/<部品名>.blend
git lfs locks
```

- `git lfs locks` で、今だれがどのファイルをロックしているか確認できる。
- ほかの人がロックしているファイルは、編集も push もしない。触る必要があるときは担当者に相談する。
- ロックしていない `.blend` を push しようとすると、Git LFS が push を止める。
- 解除は、Pull Request がマージされたとき、または作業をやめるときに、ロックした本人が行う。

```powershell
git lfs unlock ArtSource/<部品名>.blend
```

- 新しく作る `.blend` も、編集を始める前にロックする。
- `ArtSource/_Template.blend` も同じルールでロックする。
- `tools/blender/` の共通スクリプトは 2 人で同時に編集せず、小さな Pull Request で変更する。

### 各 PC で 1 回だけの準備

- `git lfs install` を実行する。
- Blender 5.3 系を入れる。2 人で同じバージョンにそろえる。
- Blender に MCP for Blender アドオンを入れ、N パネルから接続する。
- Unity の `Window > MCP for Unity > Generative > Blender Bridge` に、blender-mcp のチェックアウト（`addon.py` があるフォルダ）のパスを入れる。
- Claude アプリの `claude_desktop_config.json` に stdio の `unityMCP` があると、プロジェクトの `.mcp.json` の HTTP 接続が使われなくなるので消す。

## まだ決めていないこと

- 作る部品の一覧（木、切り株、道具、岩、島の地面など）と、それぞれの寸法
- 部品ごとの三角形の数とテクスチャサイズの上限
- 丸太をシーンのどこに、何に使うか（今は見た目の確認だけ）

## 作り方

1. `ArtSource/_Template.blend` をコピーして `ArtSource/<部品名>.blend` を作り、編集前に `git lfs lock` する（「2 人で並行して作る」）。Blender で形を作り、部品のメッシュを `Export` コレクションに入れる。原点は、地面に置く物は底面の中心、手に持つ物は握る位置にする。
2. 模様は Blender のマテリアルで作り、UV を展開する。部品のメッシュに元マテリアルを割り当てる。1 パーツは 1 メッシュにし、複数あるときは結合する。
3. `tools/blender/bake_textures.py` で BaseColor と Normal を PNG に焼き付ける（下の「焼き付け設定」）。`Assets/_WoodChop/Art/<部品名>/<部品名>_BaseColor.png` と `<部品名>_Normal.png` に保存され、メッシュのマテリアルが `M_<部品名>` に差し替わって `.blend` が保存される。元マテリアルは Fake User を付けて `.blend` に残る。
   - Blender の Python（MCP の `run_python`）から: `runpy.run_path` で `--part <部品名>` を渡して実行する。
   - コマンドラインから: `blender -b ArtSource/<部品名>.blend --python tools/blender/bake_textures.py -- --part <部品名>`
4. `tools/blender/export_fbx.py` で `Temp/BlenderExport/<部品名>.fbx` に書き出す（下の「書き出し設定」）。
   - Blender の Python（MCP の `run_python`）から: `runpy.run_path` で `--part <部品名>` を渡して実行する。
   - コマンドラインから: `blender -b ArtSource/<部品名>.blend --python tools/blender/export_fbx.py -- --part <部品名>`
5. Unity へは `import_model_file` で取り込む。`source_path` に書き出した FBX、`name` に部品名、`output_folder` に `Assets/_WoodChop/Art/<部品名>`、`target_size: 0`（自動で大きさを変えない）を指定する。
6. Unity で URP Lit のマテリアルを作る。
   - `_BaseMap` に色、`_BumpMap` に Normal を入れる。Normal の画像は Texture Type を Normal map にする。
   - URP Lit にはツヤ（Roughness）の画像の枠がないので、`_Smoothness` を数値で入れる。
7. `compare_screenshot` と Game View で見比べる。Play Mode で Console の Error 0 を確認する。

## 書き出し設定

書き出し設定は `tools/blender/export_fbx.py` に固定してある。手で Blender の書き出し画面から書き出さない。出力先は `Temp/BlenderExport/<部品名>.fbx`（リポジトリには入れない一時ファイル）。

| 項目 | 値 | 理由 |
| --- | --- | --- |
| 対象 | `Export` コレクションの MESH だけ | Reference の 1.8m 人型・ライト・カメラを入れない |
| 向き | Forward `-Z`、Up `Y` | Unity の Y 上に合わせる |
| 単位 | Apply Unit Scale オン、Scale `FBX_SCALE_NONE`、Global Scale 1.0 | 1 単位 = 1m を保つ |
| Apply Transform | オン | 軸の変換をメッシュに焼き込み、Unity で回転させない |
| モディファイア | 適用する | 見た目どおりの形を書き出す |
| スムージング | `OFF` | 法線はそのまま書き出す |
| テクスチャ | 埋め込まない（`STRIP`） | PNG は `Assets/` に別で置く |
| アニメーション | 書き出さない | 今の部品は動かない |

テンプレートより前に作った `ArtSource/Log.blend` には `Export` コレクションがないので、`--objects Log` のように書き出すメッシュを指定する。

## 焼き付け設定

焼き付け設定は `tools/blender/bake_textures.py` に固定してある。手で Blender のベイク画面から焼き付けない。

| 項目 | 値 | 理由 |
| --- | --- | --- |
| エンジン | Cycles（CPU） | 2 人の PC で同じ結果にする |
| 画像 | 1024×1024 の PNG を 2 枚 | 色と Normal。テクスチャサイズの上限は未定（仮） |
| BaseColor | Diffuse の Color だけ（照明の影響なし）、sRGB | 色は `_BaseMap` に使う |
| Normal | 接線空間（+X / +Y / +Z）、Non-Color | `_BumpMap` に使う。Normal 画像は Unity で Normal map にする |
| 余白 | 16px（`EXTEND`） | UV の継ぎ目に背景色がにじまないようにする |
| サンプル数 | 16 | ノイズと時間のバランス。`--samples` で変えられる |
| 出力先 | `Assets/_WoodChop/Art/<部品名>/` | そのまま Unity のテクスチャになる（`--output` で変えられる） |
| マテリアル | `M_<部品名>` の 1 つに差し替える | 焼き付けた 2 枚の画像だけを使う。Roughness は元マテリアルの数値の平均（リンクされているときは 0.5） |

焼き付けは `Export` コレクションの 1 メッシュに対して行う（`--objects` で指定もできる）。元マテリアルを割り当てた状態で実行する。すでに `M_<部品名>` になっているときは、元マテリアルをメッシュに割り当て直してから実行する。

## 展示シーン（`ArtLineup`）

`Assets/_WoodChop/Scenes/ArtLineup.unity` に、作った部品と 1.8m の人型の目安を並べる。Play Mode で見た目と大きさを確認し、Pull Request には Game View のスクリーンショットを貼る（`Assets/Screenshots/` はリポジトリにコミットしない）。

| オブジェクト | 役割 |
| --- | --- |
| `Log` | `Assets/_WoodChop/Art/Log/Log.fbx` を配置し、`M_Log` を割り当てたもの |
| `HumanRef_180cm` | 高さ 1.8m のカプセル。大きさを比べる目安 |
| `Ground` | 地面（20m×20m） |
| `Main Camera` | 展示用のカメラ（FOV 35） |
| `Directional Light` | 主光源 |

参照用のマテリアルは `Assets/_WoodChop/Art/Reference/` に置く。部品を増やしたら `ArtLineup` にも並べて大きさを見比べる。

## 注意

- Blender の UI が日本語だと、Python で作ったノードの名前も日本語になる（`Principled BSDF` が `プリンシプルBSDF`）。ノードは名前ではなく `type` で探す。
- `orphans_purge` で未使用データを掃除すると、Fake User のない焼き付け元マテリアルも消える。
- Blender の Z 上は、FBX 書き出しで Unity の Y 上になる。丸太では向き・大きさともそのまま合った。
- `Main` の島は円柱で、上面は Y=0。

## 部品

### テンプレート（`_Template.blend`）

| 項目 | 値 |
| --- | --- |
| 単位 | Metric、1 単位 = 1m、長さは Meters |
| コレクション | `Export`（書き出す部品のメッシュを入れる）、`Reference`（書き出さない目安） |
| Reference の中身 | `HumanRef_180cm`（1.8m の人型）、`Ref_Ground_6m`（地面）、`Ref_Sun`、`Ref_Camera` |
| ファイル | `ArtSource/_Template.blend` |

コピーして `ArtSource/<部品名>.blend` を作ってから使う。

### 丸太（`Log`）

| 項目 | 値 |
| --- | --- |
| 大きさ | 長さ 0.45m、直径 0.3m（仮。Game View で調整する） |
| 三角形 | 280 |
| テクスチャ | 1024px。色（`Log_BaseColor`）と Normal（`Log_Normal`）。上半分が断面 2 つ、下半分が樹皮 |
| ツヤ | `_Smoothness` 0.1 |
| ファイル | `ArtSource/Log.blend`、`Assets/_WoodChop/Art/Log/` |

直したい点: 年輪が規則正しすぎる、断面に樹皮の厚みがない、樹皮の溝が浅い。
