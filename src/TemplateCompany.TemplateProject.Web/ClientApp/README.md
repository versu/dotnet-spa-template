# My App

React Router v7 + TypeScript + Tailwind CSS + shadcn/ui を使用したSPAテンプレートです。
バックエンドは別途APIサーバを立てる想定です。

## 技術スタック

- **Framework**: React Router v7
- **Language**: TypeScript
- **Styling**: Tailwind CSS v4
- **UI Components**: shadcn/ui (Radix UI primitives)
- **Package Manager**: npm

## 開発環境のセットアップ

### 前提条件

- Node.js 18.0.0 以上
- npm

### クイックスタート

```bash
# リポジトリをクローンまたはテンプレートから作成
git clone <your-repo-url>
cd <your-repo-name>

# 依存関係をインストール
npm i

# router の型定義生成
npm run typecheck
```
## オプション

### ベースパスを変更する

env.local
```
// sample-app を任意のベースパスに変更
VITE_WEB_API_BASE_URL=https://localhost:7220/sample-app
VITE_BASE_PATH=sample-app
```

### サイドバーの項目を変更する
app\components\pages\auth\layout.tsx

## ルーティング

各フォルダの役割とページの分類について説明します：

  _auth+/ フォルダ

  役割: 未認証ユーザー専用のページ（認証済みユーザーは自動的に認証済みエリアへリダイレクト）

  含むページ:
  - login.tsx - ログインページ
  - register.tsx - 新規登録ページ
  - forgot-password.tsx - パスワード忘れページ
  - reset-password.tsx - パスワードリセットページ

  _authenticated+/ フォルダ

  役割: 認証必須のページ（未認証ユーザーはログインページへリダイレクト）

  含むページ:
  - home.tsx - ダッシュボード/ホームページ
  - profile.tsx - プロフィール設定
  - settings.tsx - アプリケーション設定
  - dashboard.tsx - 管理画面
  - users/ - ユーザー管理関連ページ
  - その他業務機能のページ

  _public+/ フォルダ（オプション）

  役割: 認証に関係なく誰でもアクセス可能なページ

  含むページ:
  - about.tsx - 会社概要
  - contact.tsx - お問い合わせ
  - privacy.tsx - プライバシーポリシー
  - terms.tsx - 利用規約
  - help.tsx - ヘルプページ

  この分類により、認証状態に応じた明確なページ管理が実現できます。
