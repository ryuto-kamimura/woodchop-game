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
| Git LFS | `*.blend` `*.fbx` `*.png` を LFS で扱う（`.gitattributes`）。各 PC で一度 `git lfs install` を実行する |
| 進め方 | 最初の 1 つ（丸太）で手順を通した。以降はいくつかまとめて作り、グループごとに Unity に入れて Game View で確認する |

## まだ決めていないこと

- 作る部品の一覧（木、切り株、道具、岩、島の地面など）と、それぞれの寸法
- 部品ごとの三角形の数とテクスチャサイズの上限
- 丸太をシーンのどこに、何に使うか（今は見た目の確認だけ）

## 作り方

1. Blender で形を作る。原点は、地面に置く物は底面の中心、手に持つ物は握る位置にする。
2. 模様は Blender のマテリアルで作り、UV を展開して画像に焼き付ける（色と Normal）。焼き付けの元マテリアルは Fake User を付けて `.blend` に残す。
3. Unity 用に、焼き付けた画像だけを使うマテリアルに差し替えて `.blend` を保存する。
4. `blender_bridge` の `import_model` で FBX として取り込む（`format: fbx`、`target_size: 0`）。保存先が `Assets/Generated/Imported/` になるので、`Assets/_WoodChop/Art/<部品名>/` へ移す。
5. Unity で URP Lit のマテリアルを作る。
   - `_BaseMap` に色、`_BumpMap` に Normal を入れる。Normal の画像は Texture Type を Normal map にする。
   - URP Lit にはツヤ（Roughness）の画像の枠がないので、`_Smoothness` を数値で入れる。
6. `compare_screenshot` と Game View で見比べる。Play Mode で Console の Error 0 を確認する。

## 注意

- Blender の UI が日本語だと、Python で作ったノードの名前も日本語になる（`Principled BSDF` が `プリンシプルBSDF`）。ノードは名前ではなく `type` で探す。
- `orphans_purge` で未使用データを掃除すると、Fake User のない焼き付け元マテリアルも消える。
- Blender の Z 上は、FBX 書き出しで Unity の Y 上になる。丸太では向き・大きさともそのまま合った。
- `Main` の島は円柱で、上面は Y=0。

## 部品

### 丸太（`Log`）

| 項目 | 値 |
| --- | --- |
| 大きさ | 長さ 0.45m、直径 0.3m（仮。Game View で調整する） |
| 三角形 | 280 |
| テクスチャ | 1024px。色（`Log_BaseColor`）と Normal（`Log_Normal`）。上半分が断面 2 つ、下半分が樹皮 |
| ツヤ | `_Smoothness` 0.1 |
| ファイル | `ArtSource/Log.blend`、`Assets/_WoodChop/Art/Log/` |

直したい点: 年輪が規則正しすぎる、断面に樹皮の厚みがない、樹皮の溝が浅い。
