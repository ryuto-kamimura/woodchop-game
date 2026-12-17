# WoodChop（巻き割りゲーム）

Unity 6.6 / URP / 3D の巻き割りゲームです。Windows で、2 人と AI エージェントで開発します。

![スターターシーン](Assets/Screenshots/starter-scene.png)

読む順は、最初の目標 [docs/goal.md](docs/goal.md)、ゲーム仕様 [docs/game.md](docs/game.md)、動作確認 [docs/check.md](docs/check.md)、用語 [docs/words.md](docs/words.md) です。

## 必要なもの

- Windows
- Git
- Unity Hub と Unity `6000.6.0f1`
- AI を使うときは Cursor または OpenCode

## プロジェクトを開く

```powershell
git clone https://github.com/ryuto-kamimura/woodchop-game.git
```

Unity Hub の **Add project from disk** で、クローンしたフォルダを開きます。置き場所は任意です。

## Unity と AI をつなぐ

MCP サーバーは Unity が起動します。

```
Cursor / OpenCode ── HTTP ──> Unity の MCP サーバー (127.0.0.1:8080)
```

1. Unity で `Window > MCP for Unity` を開く。
2. Transport は **HTTP**、Scope は **Local**、URL は `http://127.0.0.1:8080`。
3. **Start Server** を押し、そのあと **Connect** を押して `Connected` にする。

OpenCode を使うときは、プロジェクトのフォルダで起動します。`.opencode/opencode.json` が同じ URL を指しています。

## 最初の一回だけ

シーンのマージ用に、PowerShell で次を実行します。

```powershell
.\tools\setup-git-smartmerge.ps1
```

日々の進め方は [CONTRIBUTING.md](CONTRIBUTING.md)、AI 向けのルールは [AGENTS.md](AGENTS.md) です。

## テスト

Unity の `Window > General > Test Runner` を開き、**EditMode** で Run します。

エディタを閉じているときは、PowerShell で次を実行します。完了まで数分かかることがあります。

```powershell
.\tools\run-tests.ps1
```

## 困ったとき

### MCP が Connected にならない

1. MCP のウィンドウで **Start Server** を押し、そのあと **Connect** を押す。
2. URL が `http://127.0.0.1:8080`、Scope が Local か確認する。
3. ポートが使用中のときは、同じウィンドウで Stop してから Start Server を押し直す。

```powershell
netstat -ano | findstr :8080
```

### ライセンスエラー

Unity Hub にサインインし、Personal ライセンスを有効にします。

## 参考

- リポジトリ: <https://github.com/ryuto-kamimura/woodchop-game>
- MCP for Unity: <https://github.com/CoplayDev/unity-mcp>
- Unity SmartMerge: <https://docs.unity3d.com/Manual/SmartMerge.html>
