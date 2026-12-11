# 開発の進め方

`main` は、いつでも Unity で開いてプレイできる状態にします。作業は短いブランチで行い、Pull Request で `main` に戻します。この形は GitHub Flow です。

人間向けの手順はこのファイル、AI 向けの実装ルールは [AGENTS.md](AGENTS.md) です。

## ブランチ

最新の `main` から切ります。名前は英語のケバブケースで、`種類/内容` にします。

| 種類 | 例 | 使うとき |
| --- | --- | --- |
| `feat` | `feat/chop-on-click` | 遊びに見える機能 |
| `fix` | `fix/score-not-reset` | 不具合 |
| `test` | `test/chop-session` | テストの追加・修正 |
| `docs` | `docs/contributing` | ドキュメントだけ |
| `chore` | `chore/editor-settings` | 環境や整理。遊びは変わらない |

一つのブランチでは一つのことだけをします。長くても数日で Pull Request にします。

```powershell
git checkout main
git pull
git checkout -b feat/chop-on-click
```

## コミット

1 行目は `種類: 日本語で、なぜ変えたか` です。種類はブランチと同じ語を使います。

```
feat: 丸太を3回で割れるようにする
fix: 割ったあとも丸太が残る
docs: Windows での開発手順を書く
```

## Issue

機能とバグは、実装の前に Issue を作ります。誤字だけの修正は Pull Request だけでもかまいません。

GitHub の **New issue** でテンプレートを選びます。

| テンプレート | ラベル | 書くこと |
| --- | --- | --- |
| バグ | `bug` | 何が起きたか、期待したこと、再現手順 |
| タスク | `enhancement` | やりたいこと、Play Mode でどうなれば完了か |

タイトルは短い日本語にします。例: `割ったあとにスコアが増えない`

## Pull Request

- タイトルはコミットと同じ形にします。例: `feat: 丸太を3回で割れるようにする`
- 本文の確認欄を埋め、関連 Issue に `Closes #番号` を書きます。
- 作者以外が内容を確認してからマージします。
- マージは GitHub の **Merge pull request** を使います。マージ後、そのブランチは消します。

目に見える変化があるときは、Game ビューのスクリーンショットを貼ります。

## 毎日の流れ

1. `main` を `git pull` する。
2. Issue を作り、ブランチを切る。
3. Unity Hub でこのフォルダを開く。
4. 作業する。ロジックを変えたら EditMode テストを足す。
5. `Window > General > Test Runner` の EditMode を実行する。
6. Play Mode で触り、Console に新しい Error がないことを確認する。
7. push して Pull Request を作る。

## シーンと Prefab

同じシーンや同じ Prefab を、2 人で同時に編集しません。作業の開始時に `git pull` し、終わったら早めに Pull Request にします。

競合したときのマージには UnityYAMLMerge を使います。各 PC で一度だけ、次を実行します。

```powershell
.\tools\setup-git-smartmerge.ps1
```

`Library/`、`Temp/`、`Logs/`、`UserSettings/` はコミットしません。
