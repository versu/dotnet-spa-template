# Scripts

このディレクトリには、プロジェクトで使用するユーティリティスクリプトが含まれています。

## file-copy-util.ps1

設定ファイル（JSON）に基づいてファイルやフォルダを柔軟にコピーするPowerShellスクリプトです。

### 概要

- **目的**: 環境別の設定ファイルやビルド成果物を自動的にコピー
- **用途**: デプロイパイプライン、バックアップ、環境別設定の管理
- **対応**: ファイルとフォルダの両方に対応（フォルダは再帰的にコピー）

### 主な機能

#### 1. ファイル/フォルダのコピー

- ファイルとフォルダを自動判定
- フォルダは再帰的にコピー（サブディレクトリ含む）
- フォルダコピー時は、フォルダ名ごとコピー先に配置

**例**:
```
sourcePath: "assets"
destinationPath: "wwwroot"
結果: wwwroot/assets/... (assetsフォルダごとコピー)
```

#### 2. 作業ディレクトリ（workDir）の指定

各マッピングに `workDir` を指定することで、ルール内のパスの基準ディレクトリを変更できます。

```json
{
  "workDir": "../src/app",
  "rules": [
    {
      "sourcePath": "dist/output",  // ../src/app/dist/output
      "destinationPath": "deploy"    // ../src/app/deploy
    }
  ]
}
```

#### 3. 変数システム

##### 組み込み変数

| 変数名 | 説明 | 例 |
|---|---|---|
| `{{.CAL_VAR}}` | 現在の日時 (yyyy.MM.dd.HHmm 形式) | `2025.10.26.1530` |

##### カスタム変数

**varsセクションでデフォルト値を定義**:

```json
{
  "vars": [
    { "version": "{{.CAL_VAR}}" },
    { "env": "production" },
    { "deployPath": "deploy/{{.version}}" }
  ]
}
```

**変数の優先順位**:

1. **スクリプト引数** (最優先)
2. **varsセクションのデフォルト値**
3. **空文字列** (未定義の場合)

**多段階展開**:

変数のデフォルト値に他の変数を含めることができます。

```json
{
  "vars": [
    { "base": "deploy" },
    { "version": "v1.0" },
    { "fullPath": "{{.base}}/{{.version}}" }  // → "deploy/v1.0"
  ]
}
```

**変数の使用箇所**:

- `sourcePath`: ✅ 使用可能
- `destinationPath`: ✅ 使用可能

**例**:

```json
{
  "sourcePath": "build/{{.env}}",
  "destinationPath": "deploy/{{.version}}/app"
}
```

#### 4. コピー先ディレクトリの自動作成

`createDestinationDirectory` フィールドで制御:

- `true`: コピー先ディレクトリが存在しない場合、自動作成
- `false` (デフォルト): コピー先ディレクトリが存在しない場合、スキップ

```json
{
  "sourcePath": "build/output",
  "destinationPath": "deploy/2025.10.26",
  "createDestinationDirectory": true  // deploy/2025.10.26 を自動作成
}
```

### 使用方法

#### 基本的な使い方

```powershell
.\file-copy-util.ps1 -SourceType <sourceType> [-DestinationType <destinationType>] [-ConfigPath <path>] [-変数名 "値"]
```

#### パラメータ

| パラメータ | 必須 | 説明 |
|---|---|---|
| `-SourceType` | ✅ | コピー元のタイプ（copySettings.json の sourceType に対応） |
| `-DestinationType` | ❌ | コピー先のタイプ（省略時は全ての destinationType が対象） |
| `-ConfigPath` | ❌ | 設定ファイルのパス（省略時は `copySettings.json`） |
| `-変数名 "値"` | ❌ | カスタム変数の値を指定（複数指定可能） |

#### 実行例

##### 例1: デフォルト設定でコピー

```powershell
.\file-copy-util.ps1 -SourceType builded -DestinationType reportServer
```

##### 例2: 変数を上書き

```powershell
.\file-copy-util.ps1 -SourceType builded -DestinationType reportServer -version "v1.0.0" -env "staging"
```

##### 例3: カスタム設定ファイルを使用

```powershell
.\file-copy-util.ps1 -SourceType production -ConfigPath "../config/deploy-settings.json"
```

##### 例4: 全てのdestinationTypeにコピー

```powershell
.\file-copy-util.ps1 -SourceType builded
```

### 設定ファイル (copySettings.json)

#### 基本構造

```json
{
  "mappings": [
    {
      "sourceType": "builded",
      "destinationType": "reportServer",
      "workDir": "../src/psbee-report-server",
      "vars": [
        { "version": "{{.CAL_VAR}}" },
        { "env": "production" }
      ],
      "rules": [
        {
          "sourcePath": "dist/output",
          "destinationPath": "publish/{{.version}}",
          "createDestinationDirectory": true
        }
      ]
    }
  ]
}
```

#### フィールド定義

##### mappings (配列)

各マッピングは以下のフィールドを持ちます:

| フィールド | 必須 | 型 | 説明 |
|---|---|---|---|
| `sourceType` | ✅ | string | コピー元のタイプ（スクリプト実行時の `-SourceType` と一致） |
| `destinationType` | ✅ | string | コピー先のタイプ（スクリプト実行時の `-DestinationType` と一致） |
| `workDir` | ❌ | string | 作業ディレクトリ（スクリプトからの相対パス） |
| `vars` | ❌ | array | 変数のデフォルト値定義 |
| `rules` | ✅ | array | コピールールの配列 |

##### rules (配列)

各ルールは以下のフィールドを持ちます:

| フィールド | 必須 | 型 | 説明 |
|---|---|---|---|
| `sourcePath` | ✅ | string | コピー元のパス（変数使用可能） |
| `destinationPath` | ✅ | string | コピー先のパス（変数使用可能） |
| `createDestinationDirectory` | ❌ | boolean | コピー先ディレクトリの自動作成（デフォルト: `false`） |

##### vars (配列)

変数のデフォルト値を定義します。各要素はオブジェクト形式:

```json
{
  "vars": [
    { "変数名1": "デフォルト値1" },
    { "変数名2": "デフォルト値2" }
  ]
}
```

### 実行結果の例

```powershell
PS> .\file-copy-util.ps1 -SourceType builded -DestinationType reportServer -env "staging"

設定ファイルを読み込んでいます: C:\...\scripts\copySettings.json
対象のマッピング数: 1

[sourceType: builded, destinationType: reportServer]
  変数:
    env = staging
    version = 2025.10.26.1530
  作業ディレクトリ: C:\...\src\psbee-report-server
  [作成] コピー先ディレクトリを作成します: C:\...\publish\2025.10.26.1530
  [フォルダコピー] dist/output -> publish/2025.10.26.1530
             (元sourcePath: dist/output)
             (元destinationPath: publish/{{.version}})
  [ファイルコピー] package.json -> publish/2025.10.26.1530/package.json

================================
コピー処理が完了しました
================================
  総ルール数        : 2
  ファイルコピー成功: 1
  フォルダコピー成功: 1
  スキップ          : 0
  失敗              : 0
```

### エラーハンドリング

#### ソースが存在しない場合

```
[スキップ] ソースが存在しません: dist/output
```

→ 警告を出力してスキップ（処理は継続）

#### コピー先ディレクトリが存在しない場合

**`createDestinationDirectory: false` の場合**:
```
[スキップ] コピー先ディレクトリが存在しません: C:\...\publish
          (createDestinationDirectory が false または未設定です)
```

→ 警告を出力してスキップ（処理は継続）

**`createDestinationDirectory: true` の場合**:
```
[作成] コピー先ディレクトリを作成します: C:\...\publish
```

→ ディレクトリを自動作成してコピー実行

#### workDirが存在しない場合

```
[警告] workDir が存在しません: ../src/invalid
       このマッピングの全ルールをスキップします
```

→ マッピング全体をスキップ

### ユースケース

#### 1. ビルド成果物のデプロイ

```json
{
  "sourceType": "builded",
  "destinationType": "production",
  "workDir": "../dist",
  "vars": [
    { "timestamp": "{{.CAL_VAR}}" }
  ],
  "rules": [
    {
      "sourcePath": "app",
      "destinationPath": "../deploy/{{.timestamp}}",
      "createDestinationDirectory": true
    }
  ]
}
```

```powershell
.\file-copy-util.ps1 -SourceType builded -DestinationType production
```

#### 2. 環境別設定ファイルのコピー

```json
{
  "sourceType": "config",
  "destinationType": "app",
  "vars": [
    { "env": "production" }
  ],
  "rules": [
    {
      "sourcePath": "config/{{.env}}/appsettings.json",
      "destinationPath": "../App/appsettings.json",
      "createDestinationDirectory": false
    }
  ]
}
```

```powershell
# 本番環境
.\file-copy-util.ps1 -SourceType config -DestinationType app -env "production"

# ステージング環境
.\file-copy-util.ps1 -SourceType config -DestinationType app -env "staging"
```

#### 3. バックアップ（日時付きフォルダ）

```json
{
  "sourceType": "backup",
  "destinationType": "archive",
  "vars": [
    { "backupDate": "{{.CAL_VAR}}" }
  ],
  "rules": [
    {
      "sourcePath": "../App/data",
      "destinationPath": "../Backups/{{.backupDate}}",
      "createDestinationDirectory": true
    }
  ]
}
```

```powershell
.\file-copy-util.ps1 -SourceType backup -DestinationType archive
# 結果: ../Backups/2025.10.26.1530/data/...
```

#### 4. 複数環境への一括デプロイ

```json
{
  "mappings": [
    {
      "sourceType": "release",
      "destinationType": "server1",
      "rules": [...]
    },
    {
      "sourceType": "release",
      "destinationType": "server2",
      "rules": [...]
    },
    {
      "sourceType": "release",
      "destinationType": "server3",
      "rules": [...]
    }
  ]
}
```

```powershell
# 全サーバーに一括デプロイ
.\file-copy-util.ps1 -SourceType release
```

### ベストプラクティス

#### 1. workDir の活用

プロジェクトごとに `workDir` を設定して、ルール内のパスをシンプルに保ちます。

```json
{
  "workDir": "../src/MyApp",
  "rules": [
    {
      "sourcePath": "bin/Release",  // 簡潔なパス
      "destinationPath": "../../Deploy"
    }
  ]
}
```

#### 2. 変数の命名規則

- **組み込み変数**: 大文字（`CAL_VAR`）
- **カスタム変数**: キャメルケースまたはスネークケース（`version`, `deploy_path`）

#### 3. createDestinationDirectory の使い分け

- **デプロイ先が常に存在する場合**: `false` (安全性重視)
- **タイムスタンプ付きフォルダなど動的な場合**: `true` (利便性重視)

#### 4. 設定ファイルの分割

環境ごとに設定ファイルを分けることを推奨:

```
scripts/
  ├─ copySettings.json              # 開発環境
  ├─ copySettings.staging.json      # ステージング環境
  └─ copySettings.production.json   # 本番環境
```

```powershell
.\file-copy-util.ps1 -SourceType app -ConfigPath "copySettings.production.json"
```

### トラブルシューティング

#### Q: 変数が展開されない

**原因**: 変数名のスペルミス、または変数が定義されていない

**解決策**:
1. 変数名のスペルを確認（大文字小文字も区別される）
2. varsセクションで定義されているか確認
3. スクリプト引数で指定されているか確認
4. 実行時のログで「変数:」セクションを確認

#### Q: コピーがスキップされる

**原因1**: ソースが存在しない
- ログ: `[スキップ] ソースが存在しません`
- **解決策**: sourcePathが正しいか確認

**原因2**: コピー先ディレクトリが存在しない
- ログ: `[スキップ] コピー先ディレクトリが存在しません`
- **解決策**: `createDestinationDirectory: true` を設定

**原因3**: workDirが存在しない
- ログ: `[警告] workDir が存在しません`
- **解決策**: workDirのパスが正しいか確認

#### Q: 日本語が文字化けする

**原因**: スクリプトのエンコーディングの問題

**解決策**: スクリプトファイルがUTF-8で保存されているか確認

### 技術仕様

- **対応PowerShellバージョン**: 5.1以降
- **エンコーディング**: UTF-8
- **パスの形式**: Windows形式（`\`）、Unix形式（`/`）両方サポート
- **相対パスの基準**: スクリプトディレクトリ（`workDir`指定時はそのディレクトリ）
- **変数展開の最大深度**: 10回（循環参照防止）
- **終了コード**:
  - `0`: 成功
  - `1`: エラー発生（設定ファイル不在、コピー失敗など）

## rollback-migration.ps1

Entity Framework Core のマイグレーションをロールバックするPowerShellスクリプトです。

### 概要

- **目的**: データベースとマイグレーションファイルの両方を安全にロールバック
- **用途**: 開発中のマイグレーションの取り消し、特定の状態への復元
- **安全性**: 指定されたマイグレーションが過去のものでない場合は実行を中断

### 主な機能

#### 1. 厳格な検証機能

- 指定されたマイグレーションが存在するか確認
- 指定されたマイグレーションが現在より**過去のもの**であるか確認
- 過去のものでない場合は処理を中断（何も実行しない）

#### 2. 2段階ロールバック

1. **データベースのロールバック**: `dotnet ef database update` で指定マイグレーションまでDBを戻す
2. **マイグレーションファイルの削除**: `dotnet ef migrations remove` を適切な回数実行

#### 3. 安全性とログ機能

- 実行前の確認プロンプト
- 詳細なログ出力（タイムスタンプ付き）
- エラーハンドリングと適切な終了コード

### 使用方法

#### 基本的な使い方

```powershell
.\rollback-migration.ps1 -MigrationName <マイグレーション名>
```

#### パラメータ

| パラメータ | 必須 | 説明 |
|---|---|---|
| `-MigrationName` | ✅ | ロールバック先のマイグレーション名（タイムスタンプまたは名前） |
| `-ProjectPath` | ❌ | EFプロジェクトのパス（デフォルト: スクリプトディレクトリからの相対パス `../src/Goof.PsBee.Infrastructure`） |
| `-StartupProject` | ❌ | スタートアッププロジェクトのパス（デフォルト: スクリプトディレクトリからの相対パス `../src/Goof.PsBee.WebApp`） |
| `-SkipConfirmation` | ❌ | 確認プロンプトをスキップ |

#### 実行例

##### 例1: 特定のマイグレーションまでロールバック

```powershell
.\rollback-migration.ps1 -MigrationName "20251018191527_VariousUpdate"
```

##### 例2: マイグレーション名の一部を指定

```powershell
.\rollback-migration.ps1 -MigrationName "VariousUpdate"
```

##### 例3: 確認をスキップして実行

```powershell
.\rollback-migration.ps1 -MigrationName "InitialCreation" -SkipConfirmation
```

##### 例4: スタートアッププロジェクトを指定

```powershell
.\rollback-migration.ps1 -MigrationName "AddNewDataSourceType" -StartupProject "../src/Goof.PsBeeNext.Web"
```

##### 例5: カスタムプロジェクトパスとスタートアップを指定

```powershell
.\rollback-migration.ps1 -MigrationName "AddNewDataSourceType" -ProjectPath "../src/MyInfra" -StartupProject "../src/MyWeb"
```

##### 例6: 異なるディレクトリから実行

```powershell
# プロジェクトルートから実行
C:\MyProject> .\scripts\rollback-migration.ps1 -MigrationName "VariousUpdate"

# 任意のディレクトリから実行（パスは常にスクリプトディレクトリからの相対パス）
C:\temp> C:\MyProject\scripts\rollback-migration.ps1 -MigrationName "VariousUpdate"
```

### 動作例

#### 正常なロールバック

```powershell
PS> .\rollback-migration.ps1 -MigrationName "VariousUpdate"

[2024-12-02 10:30:00][INFO] === Entity Framework マイグレーションロールバック開始 ===
[2024-12-02 10:30:00][INFO] 対象マイグレーション: VariousUpdate
[2024-12-02 10:30:00][INFO] プロジェクトパス: C:\...\scripts\..\src\Goof.PsBee.Infrastructure
[2024-12-02 10:30:00][INFO] スタートアッププロジェクト: C:\...\scripts\..\src\Goof.PsBee.WebApp
[2024-12-02 10:30:00][INFO] プロジェクト パス解決: ../src/Goof.PsBee.Infrastructure -> C:\...\src\Goof.PsBee.Infrastructure
[2024-12-02 10:30:00][SUCCESS] プロジェクト パスを確認しました: C:\...\src\Goof.PsBee.Infrastructure
[2024-12-02 10:30:00][INFO] スタートアッププロジェクト パス解決: ../src/Goof.PsBee.WebApp -> C:\...\src\Goof.PsBee.WebApp
[2024-12-02 10:30:01][SUCCESS] スタートアッププロジェクト パスを確認しました: C:\...\src\Goof.PsBee.WebApp
[2024-12-02 10:30:02][INFO] マイグレーション履歴を取得しています...
[2024-12-02 10:30:02][INFO] 実行コマンド: dotnet ef migrations list --project "C:\...\src\Goof.PsBee.Infrastructure" --no-build -s "C:\...\src\Goof.PsBee.WebApp"
[2024-12-02 10:30:03][INFO] 取得したマイグレーション数: 4
[2024-12-02 10:30:03][SUCCESS] 検証結果:
[2024-12-02 10:30:03][SUCCESS]   対象マイグレーション: 20251018191527_VariousUpdate
[2024-12-02 10:30:03][SUCCESS]   現在の最新: 20251127071817_AddRulesEngine
[2024-12-02 10:30:03][SUCCESS]   ロールバック対象数: 2 個のマイグレーション
[2024-12-02 10:30:03][INFO] 以下の処理を実行します:
[2024-12-02 10:30:03][INFO]   1. データベースを '20251018191527_VariousUpdate' までロールバック
[2024-12-02 10:30:03][INFO]   2. 2 個のマイグレーションファイルを削除
[2024-12-02 10:30:03][INFO]   使用するプロジェクト: C:\...\src\Goof.PsBee.Infrastructure
[2024-12-02 10:30:03][INFO]   使用するスタートアッププロジェクト: C:\...\src\Goof.PsBee.WebApp
実行しますか？ (y/N): y
[2024-12-02 10:30:10][INFO] データベースをロールバックしています: 20251018191527_VariousUpdate
[2024-12-02 10:30:10][INFO] 実行コマンド: dotnet ef database update "20251018191527_VariousUpdate" --project "C:\...\src\Goof.PsBee.Infrastructure" -s "C:\...\src\Goof.PsBee.WebApp"
[2024-12-02 10:30:15][SUCCESS] データベースのロールバックが完了しました
[2024-12-02 10:30:15][INFO] マイグレーションファイルを削除しています（2 個）
[2024-12-02 10:30:16][INFO] マイグレーション削除 (1/2)
[2024-12-02 10:30:16][INFO] 実行コマンド: dotnet ef migrations remove --project "C:\...\src\Goof.PsBee.Infrastructure" --force -s "C:\...\src\Goof.PsBee.WebApp"
[2024-12-02 10:30:18][INFO] マイグレーション削除 (2/2)
[2024-12-02 10:30:18][INFO] 実行コマンド: dotnet ef migrations remove --project "C:\...\src\Goof.PsBee.Infrastructure" --force -s "C:\...\src\Goof.PsBee.WebApp"
[2024-12-02 10:30:20][SUCCESS] マイグレーションファイルの削除が完了しました
[2024-12-02 10:30:20][SUCCESS] === ロールバック処理が正常に完了しました ===
[2024-12-02 10:30:20][SUCCESS] ロールバック先: 20251018191527_VariousUpdate
[2024-12-02 10:30:20][SUCCESS] 削除したマイグレーション数: 2
```

#### 無効なマイグレーション指定時

```powershell
PS> .\rollback-migration.ps1 -MigrationName "20251127071817_AddRulesEngine"

[2024-12-02 10:35:00][WARN] 指定されたマイグレーションは最新です。ロールバックは不要です。
[2024-12-02 10:35:00][WARN] ロールバック処理を中断しました: 最新のマイグレーションが指定されました
```

### エラーハンドリング

#### マイグレーションが見つからない場合

```
[ERROR] 指定されたマイグレーションが見つかりません: InvalidMigration
```

#### プロジェクトパスが存在しない場合

```
[ERROR] プロジェクトパスが存在しません: ../invalid/path
```

#### データベース接続エラー

```
[ERROR] データベースのロールバックに失敗しました: Unable to connect to database
```

### 注意事項

1. **データの損失**: ロールバック時にデータが失われる可能性があります
2. **バックアップ**: 重要なデータは事前にバックアップを取ってください
3. **開発環境推奨**: 本番環境での使用は避けてください
4. **権限**: データベースへの適切な権限が必要です

### ユースケース

#### 1. 開発中のマイグレーションを取り消す

```powershell
# 最新のマイグレーションに問題があった場合
.\rollback-migration.ps1 -MigrationName "20251018191527_VariousUpdate"
```

#### 2. 特定の機能リリース前の状態に戻す

```powershell
# 特定のマイグレーション以降をすべて取り消す
.\rollback-migration.ps1 -MigrationName "InitialCreation"
```

#### 3. CI/CD パイプラインでの自動ロールバック

```powershell
# 自動実行（確認プロンプトなし）
.\rollback-migration.ps1 -MigrationName "StableVersion" -SkipConfirmation
```

### 技術仕様

- **対応PowerShellバージョン**: 5.1以降
- **必要なツール**: .NET CLI、Entity Framework Core CLI
- **パス解決**: `$PSScriptRoot`をベースとした相対パス解決により、実行場所に依存しない動作
- **対象プロジェクト**: `src/Goof.PsBee.Infrastructure`（デフォルト）
- **スタートアッププロジェクト**: `src/Goof.PsBee.WebApp`（デフォルト）
- **実行されるコマンド例**:
  ```bash
  dotnet ef database update [migration] --project [project] -s [startup]
  dotnet ef migrations remove --project [project] -s [startup] --force
  ```
- **終了コード**:
  - `0`: 成功またはロールバック不要
  - `1`: エラー発生

### ライセンス

このスクリプトはプロジェクト内部で使用するためのものです。
