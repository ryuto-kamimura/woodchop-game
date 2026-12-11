# WoodChop（巻き割りゲーム）

Unity 6.6 / URP / 3D の巻き割りゲーム。AI（OpenCode）と 2 人で開発するための環境がセットアップ済みです。

```
OpenCode (WSL) ── HTTP ──> MCP for Unity サーバー (:8080, WSL)
                                      ▲
                                      │ WebSocket
                                      │
                              Unity Editor (Windows)
```

![スターターシーン](Assets/Screenshots/starter-scene.png)

まずはこの地面と丸太を使って、`AGENTS.md` の「最小ループ」を AI と一緒に実装してください。

- プロジェクト: `D:\unity\WoodChop`（WSL からは `/mnt/d/unity/WoodChop`）
- Unity: `6000.6.0f1`
- パッケージ: URP, Input System, Test Framework, **MCP for Unity v10.3.0**
- AI 用ルール: [`AGENTS.md`](AGENTS.md)

## 毎日の開発の流れ

1. **Unity を開く**（Unity Hub で `WoodChop` を選択、または WSL から）
   ```bash
   /mnt/d/unity/WoodChop/tools/open-unity.sh
   ```
2. Unity の `Window > MCP for Unity` を開き、状態を確認する。
   - すでに `Connected` ならそのまま。
   - `No Session` なら **`Connect`** を押す。
   - ⚠️ **`Start Server` は押さない**（WSL 側でサーバーを動かしているため、Windows 側に別サーバーが立つと競合します）。
3. WSL でプロジェクトに移動して OpenCode を起動する。
   ```bash
   cd /mnt/d/unity/WoodChop
   opencode
   ```
4. AI に依頼する。例:
   > 丸太をクリックすると斧を振り、3 回で割れる最小実装を作って。完了したら Play Mode で確認して。

MCP サーバーは WSL の systemd ユーザーサービスとして常駐します。

```bash
systemctl --user status unity-mcp   # 状態
systemctl --user restart unity-mcp  # 再起動
curl http://127.0.0.1:8080/health   # ヘルスチェック
```

## よく使う操作

| やりたいこと | コマンド / 場所 |
| --- | --- |
| Unity を起動 | `tools/open-unity.sh` |
| MCP サーバー状態 | `systemctl --user status unity-mcp` |
| EditMode テスト（Unity を閉じてから） | `tools/run-tests.sh` |
| Git の SmartMerge 設定 | `tools/setup-git-smartmerge.sh` |
| AI に状態確認させる | `/unity-check`（OpenCode 内） |
| AI に Play テストさせる | `/unity-playtest`（OpenCode 内） |

## 2 人目（Windows 側）のセットアップ

このリポジトリはそのまま Windows で開けます。WSL は必須ではありません。

1. **Unity Hub** でこのフォルダを開く（Unity `6000.6.0f1`）。初回はパッケージ解決に数分かかる。
2. **Python 3.10+ と uv** を Windows に入れる。
   ```powershell
   winget install --id=astral-sh.uv -e
   ```
3. Unity の `Window > MCP for Unity` を開く。
   - Transport は **HTTP**、Scope は **Local**（`http://127.0.0.1:8080`）。
   - **`Start Server`** を押してサーバーを起動する（この PC では Unity がサーバーを管理）。
   - `Connect` を押して `Connected` にする。
4. **OpenCode for Windows** をインストールし、プロジェクト直下で起動する。
   ```powershell
   cd D:\unity\WoodChop
   opencode
   ```
   プロジェクト設定 `.opencode/opencode.json` が `http://127.0.0.1:8080/mcp` を指すため、追加設定は不要。

> 注意: 1 台の PC で「WSL サーバー」と「Windows サーバー」を同時に 8080 で動かさないこと。
> この PC（WSL 運用）では Unity の `Start Server` を押さない、が答えです。

## Git / 2 人での共有

リポジトリ: <https://github.com/ryuto-kamimura/woodchop-game>（Private）

### 2 人目（Windows）の初回クローン

1. GitHub でリポジトリの **コラボレーター招待** を承認しておく。
2. `D:\unity` にクローンする（Unity のプロジェクトパスを `D:\unity\WoodChop` に揃えるため）。

   ```powershell
   cd D:\unity
   git clone https://github.com/ryuto-kamimura/woodchop-game.git WoodChop
   ```

   > 別の場所に置いた場合は Unity Hub の「Add project from disk」でそのフォルダを追加してください。

3. 以降は「2 人目（Windows 側）のセットアップ」の手順へ。

### 毎日の流れ（2 人とも）

```bash
cd /mnt/d/unity/WoodChop   # Windows は D:\unity\WoodChop
git pull
# 作業する
git add <変更したファイル>
git commit -m "feat: ..."
git push
```

- Unity のシーン/Prefab は **UnityYAMLMerge（SmartMerge）** でマージします。各 PC で 1 回だけ:
  ```bash
  tools/setup-git-smartmerge.sh
  ```
- `Library/`, `Temp/`, `Logs/`, `UserSettings/` はコミットされません（`.gitignore` 済み）。
- **同じシーンを 2 人で同時に編集しない**。作業開始前に `git pull`、終わったら即コミット。
- 大きいバイナリ（psd/fbx/wav）が増えてきたら Git LFS を検討します（今は未設定）。

## トラブルシューティング

### Unity が `Connected` にならない
1. WSL で `curl http://127.0.0.1:8080/health` → `{"status":"healthy",...}` を確認。
2. だめなら `systemctl --user restart unity-mcp`。
3. Unity の MCP ウィンドウで URL が `http://127.0.0.1:8080`、Scope が `Local` か確認。
4. `Start Server` を押してしまった場合は、Unity 側のサーバーを Stop してから `Connect` し直す。

### OpenCode に `unity` のツールが出ない
- OpenCode を **プロジェクト直下**で起動しているか確認（`cd /mnt/d/unity/WoodChop`）。
- `.opencode/opencode.json` があるか確認。
- OpenCode を再起動する（MCP 設定は起動時に読み込まれます）。

### ポート 8080 が使用中
```bash
ss -ltnp | grep 8080
systemctl --user stop unity-mcp
```
別ポートにする場合は `~/.config/systemd/user/unity-mcp.service` の `--http-port` と、
Unity 側 URL / `.opencode/opencode.json` の URL を揃えて変更します。

### WSL 再起動後に Unity からつながらない
Windows → WSL の localhost 転送が一時的に切れることがあります。Windows 側で `wsl --shutdown` してから
Ubuntu を起動し直すと復旧します（Unity も再起動）。

### ライセンスエラー
Unity Hub にサインインし、Personal ライセンスを有効化してください。

## 参考

- MCP for Unity: <https://github.com/CoplayDev/unity-mcp>
- OpenCode: <https://opencode.ai>
- Unity SmartMerge: <https://docs.unity3d.com/Manual/SmartMerge.html>
