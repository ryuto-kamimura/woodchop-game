# 見た目（3D モデル）の作り方

Blender は部品を作る場所、Unity は配置する場所と分ける。AI は Blender と Unity の両方を MCP で操作する（Unity の `blender_bridge` 経由）。

## 決まっていること

| 項目 | 決定 |
| --- | --- |
| 見た目の方向 | 明るく鮮やかなポップ調のトゥーン。リアルさよりゲームとしての見栄えを優先する。基準は下の「デザインの基準」 |
| 単位 | 1 単位 = 1m。大きさは現実の寸法を目安にし、Game View で見て調整する |
| 元データ | `ArtSource/<部品名>.blend`。`Assets/` の外に置く |
| Unity に入れるもの | 書き出した FBX、テクスチャ、URP のマテリアルだけ。`Assets/_WoodChop/Art/<部品名>/` に置く |
| 書き出し形式 | FBX。GLB は glTFast パッケージが要るので、追加する前に人間に確認する |
| Git LFS | `*.blend` `*.fbx` `*.png` を LFS で扱う（`.gitattributes`）。`*.blend` は `lockable` で、編集前に `git lfs lock` する。各 PC で一度 `git lfs install` を実行する |
| 進め方 | 最初の 1 つ（丸太）で手順を通した。以降はいくつかまとめて作り、グループごとに Unity に入れて Game View で確認する |

## デザインの基準

最低限そろえる見た目。新しい部品はこの絵と並べて浮かないように作る。元データは `ArtSource/StyleBaseline.blend`（島・木・桟橋・売り場・小物を置いた見本の場面）。

| 売り場から | 桟橋から |
| --- | --- |
| ![売り場から](images/style/sell-point.png) | ![桟橋から](images/style/dock-view.png) |
| 俯瞰 | 林の中 |
| ![俯瞰](images/style/overview.png) | ![林の中](images/style/forest.png) |

### 陰影

- トゥーン調。明るさを段階に分け、影は黒ではなく青みのある色にする。
- 接地部分に薄い影（Ambient Occlusion、距離 1.2m）を掛ける。地面と桟橋は強め（0.5）、ほかは 0.35。
- 同じ部品を並べるときは、1 つずつ色味を少し変える（色相 ±0.02〜0.04、明るさ ±10%）。
- 細かいノイズ模様と凹凸は弱くする。形と色の塊で見せる。

| 段 | 位置 | 色（Blender のリニア値） |
| --- | --- | --- |
| 影 | 0.30 | (0.42, 0.48, 0.78) |
| 中間 | 0.52 | (0.70, 0.74, 0.90) |
| 日なた | 0.80 | (1.0, 1.0, 1.0) |
| 明るい面 | 1.0 | (1.08, 1.05, 0.98) |

Blender では「白い Diffuse → Shader to RGB → 明るさ → 上の色の段 → 素材の色に掛ける → Emission」で作る。見本の `.blend` のマテリアルをコピーして使う。

### 色

色は Blender のリニア値。左が暗い側、右が明るい側。

| 素材 | 色 |
| --- | --- |
| 草 | (0.22, 0.52, 0.08) → (0.42, 0.74, 0.14)。草の葉は根元 (0.10, 0.34, 0.05) → 先 (0.62, 0.90, 0.22) |
| 砂 | (0.93, 0.80, 0.52) → (1.0, 0.90, 0.64) |
| 土の道 | (0.74, 0.55, 0.33) |
| 葉 | (0.14, 0.46, 0.10) → (0.46, 0.78, 0.18) |
| 幹 | (0.25, 0.14, 0.07) → (0.52, 0.33, 0.18) |
| 桟橋の板 | (0.50, 0.33, 0.18) → (0.76, 0.56, 0.33)。板ごとに明るさを ±15% 変える |
| 木箱 | (0.80, 0.56, 0.30)。帯や樽は (0.42, 0.26, 0.13) |
| 岩 | (0.50, 0.52, 0.58) → (0.78, 0.80, 0.84) |
| 差し色 | トラックの赤 (0.92, 0.16, 0.10)、花は白・黄・ピンク・薄紫 |
| 海 | 島の近く (0.22, 0.86, 0.82) → 遠く (0.06, 0.36, 0.72)。波打ち際に白い泡の帯 |
| 空 | 地平線 (0.62, 0.86, 1.0) → 上 (0.10, 0.38, 0.92)。白い雲 |

### 光と仕上げ

| 項目 | 値 |
| --- | --- |
| 太陽 | 色 (1.0, 0.92, 0.78)、強さ 5.2、高さ 34°（影が少し長く出る） |
| 色の変換 | Standard（AgX にしない。色が鈍くなる） |
| 遠くのかすみ | 25m から 185m にかけて、空色 (0.80, 0.91, 1.0) を最大 45% 重ねる |

### 形

- 木は `tools/blender/tree_gen.py` で作る。幹は途中で 2〜3 本に分かれ、葉は大きめの板を重ねる。1 本 1,400〜2,300 三角形。
- 木の高さの目安は、浜 3.4m、林 4.6m、奥 6.0m。
- 箱の形の物も、角を少し丸める（Bevel 0.01〜0.03m）。光る縁が出て安っぽく見えにくい。

### Unity の見本シーン（`StyleBaseline`）

`Assets/_WoodChop/Scenes/StyleBaseline.unity` に、見本の場面を Unity で再現してある。ゲームの `Main` も同じ島・桟橋・売り場を使う（下の「`Main` での使い方」）。

| 項目 | 内容 |
| --- | --- |
| モデル | `Assets/_WoodChop/Art/StyleBaseline/StyleBaseline.fbx`（見本の場面の全部品を 1 つにまとめたもの） |
| シェーダー | `Assets/_WoodChop/Art/Shaders/` の `WoodChop/Toon`（トゥーン陰影）、`WoodChop/StylizedWater`（海）、`WoodChop/GradientSky`（空） |
| マテリアル | 同じフォルダの `MT_Toon`（ほとんどの部品）、`MT_Leaf`（葉の板）、`MT_Grass`（草と花）、`MT_Path`（土の道）、`MT_Foam`（泡）、`MT_Cloud`、`MT_Log`、`MT_Water`、`MT_Sky` |
| 色の渡し方 | Blender の模様は Unity に持っていけないので、色は頂点色 `Col` に入れて書き出す。葉の形だけ画像（`Leaf_BaseColor.png`、512px、透明あり）に焼き付ける |
| マテリアルの割り当て | FBX の取り込み設定で、Blender のマテリアル名（`M_Bark` など）を上の `MT_*` に置き換えている |
| 光 | 太陽 1 つ。`_Ambient` 0.4 で、日の当たらない面を中間の色にする。霧は線形 40〜450m |

Unity の `WoodChop/Toon` は、太陽の光とその影だけで段を決める。Blender の空からの光は `_Ambient` で代わりにしている。

Blender で見本を直したら、`StyleBaseline.blend` で頂点色 `Col` を作り直し、`Col` 以外の色の属性を外したコピーを `tools/blender/export_fbx.py` で書き出して、`StyleBaseline.fbx` を置き換える。

### `Main` での使い方

- `Environment/IslandArt` に `StyleBaseline.fbx` を置き、その中の木 30 本（`Tree_*`）は非表示にしている。切れる木は `TreeSpawner` が出す。
- 切れる木の見た目は `Assets/_WoodChop/Prefabs/Trees/Tree_S_0`〜`Tree_L_2`（浜辺 S、林 M、奥 L。各 3 種）。元は `Assets/_WoodChop/Art/Trees/Trees.fbx`。
- 木の位置・向き・ログ量は、`TreeSpawner` の `placements` に 1 本ずつ入れてある。見本の木と同じ位置。
- 歩ける範囲は、島・桟橋・トラックなどに付けた MeshCollider と、波打ち際と桟橋の両側に並べた透明な壁（`Environment/Boundary`）で決める。
- 売り場（`SellPoint`）はトラックの後ろ、プレイヤーの開始位置は桟橋の付け根。

### Unity との差

- 接地部分の薄い影（Ambient Occlusion）がない。URP の SSAO を使うにはレンダラーの設定を変える必要があり、まだ決めていない。
- 遠くのかすみは Unity の霧で代わりにしている。
- 草の葉は Unity では影を落とさない（重さを抑えるため）。

### まだ足りないところ

- トラック・木箱・案内板が単純な箱の形。景色より作り込みが粗い。
- 人物や斧を振る場面がない。
- 葉の板の輪郭がにじむ。花が平たい五角形に見える。案内板に文字や絵がない。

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
- 部品ごとの三角形の数とテクスチャサイズの上限（木だけは「デザインの基準」に目安がある）
- 今の丸太（`Log`）を、この見た目に置き換えるか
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
- `Main` の島の平らな部分は Y=0。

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
