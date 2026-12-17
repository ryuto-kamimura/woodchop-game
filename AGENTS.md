# WoodChop — AI への作業指示

Unity 6.6（URP / 3D）の巻き割りゲーム。Windows で、AI が実装し、人が仕様と動作確認を決める。

## 読むもの

| ファイル | 中身 |
| --- | --- |
| [docs/game.md](docs/game.md) | ゲーム仕様。数値の正本 |
| [docs/goal.md](docs/goal.md) | 今仕上げる範囲 |
| [docs/architecture.md](docs/architecture.md) | クラスの担当 |
| [docs/check.md](docs/check.md) | 動作確認の手順 |
| [docs/words.md](docs/words.md) | 用語 |
| [docs/art.md](docs/art.md) | 3D モデルの作り方（Blender → Unity） |
| [CONTRIBUTING.md](CONTRIBUTING.md) | ブランチ、Issue、Pull Request |

仕様とコードが違うときは人が決める。AI は頼まれるまで、どちらかへ勝手に揃えない。差は `docs/game.md` の「実装との差」に書いてある。

## コマンド

エディタを閉じているときの EditMode テスト:

```powershell
.\tools\run-tests.ps1
```

Unity がこのプロジェクトを開いているときは起動を中止する。そのときは Test Runner か、下の MCP を使う。完了まで数分かかることがある。

文書の相対リンクと、`docs/check.md` の確認番号:

```powershell
.\tools\check-docs.ps1
```

文書を変えた Pull Request では、こちらも実行する。GitHub Actions の Docs が同じ検査をする。

## 着手前

1. Unity MCP（`manage_scene`、`manage_gameobject`、`read_console` など）が使えるか確認する。
2. 使えないときは、作業で分ける。
   - C# のロジックと EditMode テスト: エディタを閉じたまま `tools/run-tests.ps1` を実行する。
   - シーン、Prefab、Material、Play Mode: ファイルを直接直さず、ユーザーに次を確認してもらう。
     - Unity でこのプロジェクトが開いている
     - `Window > MCP for Unity` が Connected
     - `Start Server` のあと `Connect`。Transport は HTTP、Scope は Local、URL は `http://127.0.0.1:8080`
3. Play Mode 中なら、作業前に `manage_editor` で stop する。

## MCP

| 目的 | ツール |
| --- | --- |
| シーン | `manage_scene` |
| GameObject / コンポーネント | `manage_gameobject`、`manage_components` |
| Prefab | `manage_prefabs` |
| Material などのアセット | `manage_asset`、`manage_material` |
| C# の作成と編集 | `create_script`、`manage_script`、`script_apply_edits` |
| コンパイルと Console | `read_console`、`refresh_unity` |
| Play / Stop | `manage_editor` |
| テスト | `manage_tools` で `testing` を有効化 |
| スクリーンショット | `manage_scene` の `scene_view_frame`。Game View は `manage_camera` |

人が手元でテストするときは、`Window > General > Test Runner` の EditMode。

## 守ること

- シーン、Prefab、Material は MCP で編集する。`.unity` / `.prefab` をテキストで書き換えない。
- `.meta` を手で編集・削除しない。アセットの移動と削除は `manage_asset` を使う。
- 変更後は `read_console` で Error 0 を確認する。新しい Warning は原因を調べる。
- シーン削除、大量のアセット削除、パッケージ追加、ProjectSettings の変更は、実行前にユーザーへ確認する。
- 既存の未コミット変更を、頼まれずに削除しない。
- Enter Play Mode Options はオフのままにする。Domain Reload も Scene Reload も切らない。
- namespace は `WoodChop`。テストは `WoodChop.Tests`。
- フィールドは `[SerializeField] private`。public フィールドは禁止。
- 参照は Inspector から渡す。`GameObject.Find` / `FindObjectOfType` / `Resources.Load` は禁止。
- `Update` の中で `GetComponent`、LINQ、文字列連結をしない。
- 新しい数値は [docs/game.md](docs/game.md) と数値アセットに置く。C# へ直書きしない。
- 計算を変えたら EditMode テストを同じ変更に含める。
- `Scripts/Core` は Unity を参照しない。`WoodChop.Core` のアセンブリ定義が、参照した時点でコンパイルエラーにする。道具のアセットを受け取る処理は `Scripts/Config` に置く。
- 入力は Input System のみ。操作は `Assets/InputSystem_Actions.inputactions` に足す。
- 識別子とファイル名は英語。コメントと文書は日本語。
- 新しいファイルの `.meta` は Unity に作らせる。
- WSL 用のスクリプトは足さない。
- 外部アセットの無断インポート、パッケージの一括アップデート、ビルド設定の無断変更をしない。
- `Library/` や `ProjectSettings/` を手動編集しない。

## 完了

- EditMode テストが通る。エディタを閉じているときは `tools/run-tests.ps1`。
- Play Mode の確認が必要なら、[docs/check.md](docs/check.md) の番号を Pull Request に書く。実行は人が行う。
- 変更と確認手順を日本語で 3 行以内にまとめる。
- コミットと Pull Request は、ユーザーが頼んだときだけ行う。

## Git

- `main` では作業しない。ブランチは `feat/` `fix/` `test/` `docs/` `chore/`。
- `main` へは Pull Request で入れる。
- コミットの 1 行目は `種類: 日本語で、なぜ変えたか`。例: `feat: 丸太を3回で割れるようにする`
- `Library/`、`Temp/`、`Logs/`、`UserSettings/` はコミットしない。
- Blender の元データは `ArtSource/` に置く。`*.blend` `*.fbx` `*.png` は Git LFS で扱う。
- シーンと Prefab の競合は `tools/setup-git-smartmerge.ps1` の SmartMerge を使う。
- 2 人で同じシーンを同時に編集しない。
