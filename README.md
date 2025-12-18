# Clean Architecture Monorepo Template

PSBeeプロジェクトを参考に作成されたClean Architectureパターンのdotnet newカスタムテンプレートです。

## 特徴

- **Clean Architecture** - Domain、UseCase、Infrastructure層による明確な責任分離
- **React Router v7** - SPAフロントエンド
- **ASP.NET Core Web API** - OpenAPI/Swagger対応のバックエンドAPI
- **Background Jobs** - Hangfire統合によるバックグラウンド処理
- **Structured Logging** - Serilog設定
- **Windows Service** - バックグラウンドジョブサーバー
- **中央集約パッケージ管理** - Directory.Packages.props使用

## プロジェクト構成

```
{CompanyName}.{ProjectName}/
├── .template.config/
├── src/
│   ├── {CompanyName}.{ProjectName}.Web/          # Web API + React SPA
│   ├── {CompanyName}.{ProjectName}.Domain/       # ドメイン層
│   ├── {CompanyName}.{ProjectName}.UseCase/      # アプリケーション層
│   ├── {CompanyName}.{ProjectName}.Infrastructure/ # インフラストラクチャ層
│   ├── {CompanyName}.{ProjectName}.Common/       # 共通ライブラリ
│   ├── {CompanyName}.{ProjectName}.OpenApi/      # OpenAPI設定
│   ├── {CompanyName}.{ProjectName}.Logging/      # ログ設定
│   ├── {CompanyName}.{ProjectName}.Hangfire/     # Hangfire設定
│   ├── {CompanyName}.{ProjectName}.BackgroundJobServer/ # Windows Service
│   ├── {CompanyName}.{ProjectName}.BackgroundJob/ # Job定義
│   ├── Directory.Build.props
│   ├── Directory.Packages.props
│   ├── sharedsettings.json
│   ├── Taskfile.yml
│   └── {CompanyName}.{ProjectName}.sln
├── global.json
└── NuGet.config
```

## 使用方法

### 1. テンプレートのインストール

```bash
cd dotnet-spa-template
dotnet new install .
```

### 2. プロジェクトの作成

```bash
dotnet new dotnet-spa -n {MyCompany.MyProject} --DBName={DatabaseName} --ProjectName={ProjectName}
```

## 使用可能なオプション

```bash
// 使用可能なオプションの確認
dotnet new dotnet-spa -h
```

| オプション   | 値                     | デフォルト値 | 使用例              | 説明    |
| ------------ | ---------------------- | ------------ | ------------------- | --- |
| db           | sqlserver</br>postgres | postgres     | --db=sqlserver      | 使用するDBを選択します    |
| useJobWorker | true  or false         | false        | --useJobWorker=true | Hangfireによる非同期ジョブワーカーを使用するかを指定します    |

