# Input System だけを使う

- 状態: 採用
- 日付: 2026-12-17

## 決めたこと

キーボードとマウスの入力は、Unity の Input System だけを使う。`Input.GetKey` と `Input.GetMouseButton` は使わない。

## 理由

このプロジェクトは Input System だけが有効になっている。古い書き方は再生しても反応しない。

## 影響

操作を足すときは `Assets/InputSystem_Actions.inputactions` にアクションを追加する。
