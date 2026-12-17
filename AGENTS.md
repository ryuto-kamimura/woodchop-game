# WoodChop — AI 開発ガイド

このリポジトリは Unity 6.6 (URP / 3D) の巻き割りゲームです。
開発は Windows 上で、AI エージェントと 2 人の人間で進めます。
**AI は実装と検証を担当し、人間は仕様判断と最終確認を担当します。**

進め方（ブランチ、Issue、PR）は [CONTRIBUTING.md](CONTRIBUTING.md)。遊びの最初の目標は [docs/milestone.md](docs/milestone.md)。

## 最初に確認すること

1. Unity MCP のツール（`manage_scene`, `manage_gameobject`, `read_console` など）が使えるか確認する。
2. 使えないときは、作業の種類で分ける。
   - C# のロジックと EditMode テスト: エディタを閉じたまま `tools/run-tests.ps1` を実行する。
   - シーン、Prefab、Material、Play Mode: ファイルを直接直さず、ユーザーに次を確認してもらう。
     - Unity でこのプロジェクトが開いている
     - `Window > MCP for Unity` が `Connected` である
     - サーバーは Unity の画面から起動する。`Start Server` のあと `Connect` を押す
     - Transport は HTTP、Scope は Local、URL は `http://127.0.0.1:8080`
3. Unity が Play Mode 中なら、作業前に `manage_editor` で stop する。

## 絶対ルール

- **シーン / Prefab / Material は MCP で編集する。** `.unity` / `.prefab` をテキストエディタで直接書き換えない。
- **`.meta` を手で編集・削除しない。** アセットの移動・削除は `manage_asset` を使う。
- **変更後は必ず `read_console` で Error 0 を確認する。** Warning も新規発生なら原因を調べる。
- 破壊的な操作（シーン削除、大量アセット削除、パッケージ追加、ProjectSettings 変更）は**実行前にユーザーへ確認**する。
- 1 回の作業は小さく。動作確認してからコミットする。
- 既存のユーザー作業（未コミットの変更）を勝手に削除・上書きしない。
- **Enter Play Mode Options はオフのままにする。** Domain Reload も Scene Reload も切らない。

## ゲームの初期目標

[docs/mvp.md](docs/mvp.md) の 1 周が動くまで、演出・BGM・UI の作り込みはしない。
最初の縦切りは [docs/milestone.md](docs/milestone.md)。

1. 島を一人称で歩く（WASD + マウス）
2. 木を切るとログが増える（木の HP = 取れるログ）
3. 満杯になったら売り場で換金する
4. お金で強い道具を買い、能力を上げる
5. 島の木をすべて切るとクリア

## コーディング規約

- namespace は `WoodChop`。テストは `WoodChop.Tests`。
- フィールドは `[SerializeField] private`。public フィールド禁止。
- コンポーネント参照は Inspector から注入。`GameObject.Find` / `FindObjectOfType` / `Resources.Load` は禁止。
- `Update` の中で `GetComponent` / LINQ / 文字列連結をしない。
- マジックナンバーは `[SerializeField]` か `const` にして Inspector で調整可能にする。
- ロジックは MonoBehaviour から分離する（例: `ChopSession` は純粋 C#、`StumpView` が表示）。
- 識別子・ファイル名は英語、コメントと Docs は日本語でよい。
- 新しいファイルには必ず対応する `.meta` が生成される（Unity に任せる）。
- 入力は Input System のみ。`Input.GetKey` / `Input.GetMouseButton` は使わない。操作は `Assets/InputSystem_Actions.inputactions` に足す。

## フォルダ構成

```
Assets/
  _WoodChop/            # ゲーム本体（テンプレート由来の Settings と分ける）
    Scripts/            # Runtime コード
    Editor/             # エディタ拡張（必要になってから作る）
    Prefabs/
    Scenes/             # プレイするシーン。現在は Main のみ
    Materials/
    Audio/
    Art/                # 書き出した 3D モデルとテクスチャ。部品ごとにフォルダを分ける
    Tests/
      EditMode/         # ロジックのテスト（必須）
      PlayMode/         # 必要な場合のみ
  Settings/             # URP 設定（テンプレート由来。描画に使っている）
ArtSource/              # Blender の元データ（.blend）。Unity には入れない
```

3D モデルの作り方と決定事項は [docs/art.md](docs/art.md)。`.blend` / `.fbx` / `.png` は Git LFS で扱う。

`Assets/Settings/SampleSceneProfile.asset` は名前がテンプレートのままだが、PC / Mobile の URP アセットが参照している。削除しない。

## MCP ツールの使い分け

| 目的 | ツール |
| --- | --- |
| シーン作成・保存・階層確認 | `manage_scene` |
| GameObject / コンポーネント操作 | `manage_gameobject`, `manage_components` |
| Prefab 作成・編集 | `manage_prefabs` |
| アセット（Material, Texture など） | `manage_asset`, `manage_material` |
| C# スクリプト作成・編集 | `create_script`, `manage_script`, `script_apply_edits` |
| コンパイル/コンソール確認 | `read_console`, `refresh_unity` |
| Play / Stop / Undo | `manage_editor` |
| テスト実行 | `manage_tools` で `testing` を有効化 → テスト系ツール |
| スクリーンショット | `manage_scene` の `scene_view_frame` など（Game View は `manage_camera` を確認） |

`manage_tools` の `list_groups` で利用可能なグループを確認できる。
テスト系ツールが見つからない場合は `testing` グループを activate する。

人間が手元でテストするときは、Unity の `Window > General > Test Runner` で EditMode を実行する。

エディタを閉じているときは、次で EditMode テストを実行する。C# のコンパイルエラーもここで分かる。シーン、Prefab、Material、Play Mode の確認は、エディタを開いて MCP で行う。

```powershell
.\tools\run-tests.ps1
```

Unity がこのプロジェクトを開いているときは、スクリプトは起動を中止する。そのときは Test Runner か MCP のテストツールで実行する。完了まで数分かかることがある。

## 完了条件（Definition of Done）

- Console: Error 0、新規 Warning 0
- 変更したロジックに対応する EditMode テストがある / 通る。エディタを閉じているときは `tools/run-tests.ps1` で確認する
- Play Mode で 1 回動作確認し、`read_console` で実行時エラーがない。この確認はエディタを開いて行う
- 変更内容・確認手順を日本語で 3 行以内に要約
- コミットと Pull Request は [CONTRIBUTING.md](CONTRIBUTING.md) に従う。コミットはユーザーが頼んだときだけ行う

## Git

- `main` では作業しない。ブランチは `feat/` `fix/` `test/` `docs/` `chore/`。
- `main` は保護されている。直接 push せず、必ず Pull Request 経由でマージする。
- コミットメッセージ例: `feat: 丸太を3回で割れるようにする`
- `Library/`, `Temp/`, `Logs/`, `UserSettings/` はコミットしない。
- シーン/Prefab の競合は Unity SmartMerge を使う（`tools/setup-git-smartmerge.ps1`）。
- 2 人で同じシーンを同時に編集しない。作業前に必ず pull。

## やらないこと

- WSL 用のスクリプトや接続手順を足すこと
- 外部アセットの無断インポート（ライセンス確認が必要）
- パッケージの一括アップデート。未使用パッケージも、頼まれる前に外さない
- ビルド設定・Player Settings の無断変更
- `Library/` や `ProjectSettings/` の手動編集（MCP / Unity UI 経由で行う）
- Enter Play Mode Options を有効にすること
