# コードの置き場所

ゲーム仕様の数値は [game.md](game.md)。このファイルは、どのクラスが何を担当するかを書く。
クラス名がここからずれたら、このファイルを同じ Pull Request で直す。

## フォルダ

```
Assets/_WoodChop/
  Scripts/
    Core/        計算。画面を知らない
    Config/      値段やダメージなどの数値アセット
    Gameplay/    伐採、進行、木の配置
    Player/      移動、視点、入力
    UI/          HUD、ショップ、クリア画面
  Tests/EditMode/  計算のテスト。再生ボタンは不要
  Scenes/Main.unity
  Config/        Tool、Ability、Economy、Shop のアセット
  Prefabs/
  Materials/
```

`Assets/Settings/SampleSceneProfile.asset` は名前がテンプレートのままだが、描画設定が参照している。削除しない。

計算クラスは `MonoBehaviour` にしない。理由は [decisions/0003-logic-and-view.md](decisions/0003-logic-and-view.md)。

## アセンブリ

参照は下へだけ向ける。循環するとコンパイルできない。

| アセンブリ | 中身 | 参照してよいもの |
| --- | --- | --- |
| `WoodChop.Core` | `Scripts/Core` の計算 | なし。Unity も参照しない |
| `WoodChop.Config` | 数値アセット、`ShopLogic`、`ToolLoadout` | `WoodChop.Core` |
| `WoodChop` | 画面と操作 | Core、Config、Input System、UI |
| `WoodChop.Tests.EditMode` | テスト | 上の 3 つ。プレイヤー向けビルドには入らない |

`ShopLogic` と `ToolLoadout` は道具のアセット型を使うので Config に置く。Core に置くと、数値アセットと計算が互いに参照し合う。

## 計算（Scripts/Core）

| 型 | 役割 |
| --- | --- |
| `Wallet` | 所持金。加算、消費、不足の判定 |
| `LogInventory` | 所持ログ、運搬量、空き、獲得、全消し |
| `AbilityKind` | 能力の種類 |
| `AbilityLevels` | 能力レベルと、レベルから効果値を求める |
| `AbilityMath` | 振り間隔の下限 |
| `TreeState` | 1 本の木の HP と、ヒットしたときの減少 |
| `IslandProgress` | 残り本数とクリア判定 |
| `RunStats` | 経過時間、獲得ログ、使った金額 |
| `ChopMath` | 1 ヒットで取れるログ量 |
| `ShopMath` | 能力の価格と、購入ボタンの文言 |
| `Economy` | ログをすべて売る |
| `HudMath` | 伐採率 |
| `ClearMath` | クリア画面のタイム表示 |

## 数値アセット（Scripts/Config）

[decisions/0002-config-assets.md](decisions/0002-config-assets.md) のとおり、値段とダメージはコードに直書きしない。

| 型 | 役割 |
| --- | --- |
| `ToolDefinition` | 道具の名前、ダメージ、間隔、リーチ、価格 |
| `AbilityDefinition` | 能力の名前、初期コスト、成長率、レベルごとの効果 |
| `EconomyConfig` | ログ単価と、初期の運搬量 |
| `ShopCatalog` | ショップに並べる道具と能力。初期装備もここ |
| `ShopLogic` | 道具と能力の購入。足りなければ何も変えない |
| `ToolLoadout` | 持っている道具と、装備中の道具 |

アセットファイルは `Assets/_WoodChop/Config/`。

## 画面と操作

コンポーネントの参照は Inspector から渡す。`GameObject.Find`、`FindObjectOfType`、`Resources.Load` は使わない。

| 型 | 役割 |
| --- | --- |
| `PlayerInputReader` | Input System の入力を読む |
| `PlayerMotor` | 移動 |
| `PlayerLook` | 視点 |
| `PlayerState` | お金、ログ、島の進行、記録を 1 か所に持つ |
| `PlayerProgression` | 購入結果を移動と伐採へ反映する |
| `ChopController` | 木を切る。売り場では `E` で売る |
| `TreeSpawner` | 島に木を並べる。位置・向き・ログ量・見た目はシーンの `placements` に 1 本ずつ持つ。本数の正本は [game.md](game.md) |
| `TreeTarget` | 1 本の木の HP と、切られたときの縮小と消滅 |
| `GameHud` | 所持金、ログ、残りの木、伐採率 |
| `HudFont` | HUD の文字 |
| `ShopView` | ショップ |
| `ClearView` | クリア画面と「もう一度」 |

## 決めた理由

- [decisions/0001-input-system.md](decisions/0001-input-system.md)
- [decisions/0002-config-assets.md](decisions/0002-config-assets.md)
- [decisions/0003-logic-and-view.md](decisions/0003-logic-and-view.md)
