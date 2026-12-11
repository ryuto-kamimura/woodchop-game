---
description: Unityのコンソール・シーン・コンパイル状態を確認する
---

Unity MCP を使って現在のプロジェクト状態を確認してください。

1. `read_console` で直近の Error / Warning を取得する（`types` に error, warning を指定）。
2. エラーがあれば原因を特定し、修正 → `refresh_unity` → `read_console` で解消を確認する。
3. `manage_scene` の `get_hierarchy` でアクティブシーンと主要オブジェクトを確認する。
4. 最後に「Error: N件 / Warning: N件 / アクティブシーン: 名前」の形式で日本語で要約する。

MCP が使えない場合は、その旨を報告して停止してください。シーンファイルを直接編集して回避しないこと。
