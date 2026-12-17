---
description: Play Modeで動作確認し、実行時エラーと画面をチェックする
---

Unity MCP を使って Play Mode で動作確認してください。

1. 未保存の変更がないか確認する。必要ならユーザーに保存してよいか聞く。
2. アクティブシーンを `manage_scene` で保存する。
3. `manage_editor` の `play` で Play Mode に入る。
4. `sleep 3` 相当の待機のあと、`read_console` で実行時エラー・警告を取得する。
5. 可能なら Game View のスクリーンショットを取得して画面を確認する（`manage_tools` で使えるツールを確認）。
6. `manage_editor` の `stop` で Play Mode を終了する。
7. 成功したかどうかは [docs/check.md](../../docs/check.md) の番号で判断する。
8. 「実行時エラー: N件 / 確認した番号 / 気づいた問題」を日本語で要約し、修正案を提示する。

確認なしにシーンや Prefab を上書きしないこと。
