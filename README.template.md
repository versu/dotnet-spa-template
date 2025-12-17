# TemplateCompany.TemplateProject

TODO: Projectの概要

## 特徴

- **Clean Architecture** - Domain、UseCase、Infrastructure層による明確な責任分離
- **React Router v7** - 現代的なSPAフロントエンド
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
│   ├── {CompanyName}.{ProjectName}.Domain/       # ドメイン層 (未完成)
│   ├── {CompanyName}.{ProjectName}.UseCase/      # アプリケーション層 (未完成)
│   ├── {CompanyName}.{ProjectName}.Infrastructure/ # インフラストラクチャ層 (未完成)
│   ├── {CompanyName}.{ProjectName}.Common/       # 共通ライブラリ (未完成)
│   ├── {CompanyName}.{ProjectName}.OpenApi/      # OpenAPI設定 (未完成)
│   ├── {CompanyName}.{ProjectName}.Logging/      # ログ設定 (未完成)
│   ├── {CompanyName}.{ProjectName}.Hangfire/     # Hangfire設定 (未完成)
│   ├── {CompanyName}.{ProjectName}.BackgroundJobServer/ # Windows Service (未完成)
│   ├── {CompanyName}.{ProjectName}.BackgroundJob/ # Job定義 (未完成)
│   ├── Directory.Build.props
│   ├── Directory.Packages.props
│   ├── sharedsettings.json
│   ├── Taskfile.yml
│   └── {CompanyName}.{ProjectName}.sln
├── global.json
└── NuGet.config
```

## 使用方法

TBD
