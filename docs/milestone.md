# 初期マイルストーン

最初に、次のループだけを動かす。演出、BGM、UI の作り込みはこのループのあと。

1. 画面中央に丸太（Stump）が立っている
2. クリック（または Space）で斧を振る
3. 丸太に 3 回当たると割れる（2 つの破片とスコア +1）
4. 次の丸太が出現する

入力は Unity の Input System を使う。このプロジェクトは Input System だけが有効で、古い `Input.GetKey` は動かない。操作を足すときは `Assets/InputSystem_Actions.inputactions` にアクションを追加する。
