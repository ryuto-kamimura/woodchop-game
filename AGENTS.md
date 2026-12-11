# WoodChop — AI 開発ガイド

このリポジトリは Unity 6.6 (URP / 3D) の「巻き割りゲーム」です。
開発は AI エージェント（OpenCode）と 2 人の人間で進めます。
**AI は実装と検証を担当し、人間は仕様判断と最終確認を担当します。**

## 最初に確認すること

1. Unity MCP のツール（`manage_scene`, `manage_gameobject`, `read_console` など）が使えるか確認する。
2. 使えない場合は、勝手にファイル操作で回避せず、ユーザーに次を確認してもらう:
   - WSL で `systemctl --user status unity-mcp` が running か
   - Unity の `Window > MCP for Unity` が `Connected` か（`Start Server` は押さない）
3. Unity が Play Mode 中なら、作業前に `manage_editor` で stop する。

## 絶対ルール

- **シーン / Prefab / Material は MCP で編集する。** `.unity` / `.prefab` をテキストエディタで直接書き換えない。
- **`.meta` を手で編集・削除しない。** アセットの移動・削除は `manage_asset` を使う。
- **変更後は必ず `read_console` で Error 0 を確認する。** Warning も新規発生なら原因を調べる。
- 破壊的な操作（シーン削除、大量アセット削除、パッケージ追加、ProjectSettings 変更）は**実行前にユーザーへ確認**する。
- 1 回の作業は小さく。`動作確認 → コミット` を繰り返す。
- 既存のユーザー作業（未コミットの変更）を勝手に削除・上書きしない。

## ゲーム仕様（初期マイルストーン）

最小ループを先に完成させる:

1. 画面中央に丸太（Stump）が立っている
2. クリック（または Space）で斧を振る
3. 丸太に 3 回当たると「割れる」（2 つの破片 + スコア +1）
4. 次の丸太が出現する

演出・BGM・UI の作り込みは、このループが動いてから。

## コーディング規約

- namespace は `WoodChop`。テストは `WoodChop.Tests`。
- フィールドは `[SerializeField] private`。public フィールド禁止。
- コンポーネント参照は Inspector から注入。`GameObject.Find` / `FindObjectOfType` / `Resources.Load` は禁止。
- `Update` の中で `GetComponent` / LINQ / 文字列連結をしない。
- マジックナンバーは `[SerializeField]` か `const` にして Inspector で調整可能にする。
- ロジックは MonoBehaviour から分離する（例: `ChopSession` は純粋 C#、`StumpView` が表示）。
- 識別子・ファイル名は英語、コメントと Docs は日本語でよい。
- 新しいファイルには必ず対応する `.meta` が生成される（Unity に任せる）。

## フォルダ構成

```
Assets/
  _WoodChop/            # ゲーム本体（Unity 標準アセットと分離）
    Scripts/            # Runtime コード
    Editor/             # エディタ拡張
    Prefabs/
    Scenes/
    Materials/
    Audio/
    Art/
    Tests/
      EditMode/         # ロジックのテスト（必須）
      PlayMode/         # 必要な場合のみ
  Settings/             # URP 設定（テンプレート由来）
  Scenes/SampleScene.unity
```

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

## 完了条件（Definition of Done）

- Console: Error 0、新規 Warning 0
- 変更したロジックに対応する EditMode テストがある / 通る
- Play Mode で 1 回動作確認し、`read_console` で実行時エラーがない
- 変更内容・確認手順を日本語で 3 行以内に要約
- 必要なら `git add` / `git commit`（小さな単位で）

## Git

- ブランチ: `main` を直接壊さない。作業は `feat/...` または `fix/...`。
- コミットメッセージ例: `feat: 丸太を3回で割れるようにする`
- `Library/`, `Temp/`, `Logs/`, `UserSettings/` はコミットしない。
- シーン/Prefab の競合は Unity SmartMerge を使う（`tools/setup-git-smartmerge.sh`）。
- 2 人で同じシーンを同時に編集しない。作業前に必ず pull。

## やらないこと

- 外部アセットの無断インポート（ライセンス確認が必要）
- パッケージの一括アップデート
- ビルド設定・Player Settings の無断変更
- `Library/` や `ProjectSettings/` の手動編集（MCP / Unity UI 経由で行う）
