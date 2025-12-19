#Requires -Version 5.1
<#
.SYNOPSIS
Entity Framework Core マイグレーションロールバックスクリプト

.DESCRIPTION
指定されたマイグレーションまでDBとマイグレーションファイルの両方をロールバックします。
安全性のため、指定されたマイグレーションが過去のものでない場合は何も実行しません。
Initialize オプションを指定すると、すべてのマイグレーションを削除しデータベースをDropします。

.PARAMETER MigrationName
ロールバック先のマイグレーション名（タイムスタンプまたはマイグレーション名）
Initialize オプション使用時は不要

.PARAMETER ProjectPath
Entity Framework プロジェクトのパス（スクリプトディレクトリからの相対パス で指定）

.PARAMETER StartupProject
スタートアッププロジェクトのパス（スクリプトディレクトリからの相対パス で指定）

.PARAMETER Initialize
初期状態への完全ロールバック（すべてのマイグレーション削除 + データベースDrop）

.PARAMETER SkipConfirmation
確認プロンプトをスキップする

.EXAMPLE
.\rollback-migration.ps1 -MigrationName "20251018191527_VariousUpdate"

.EXAMPLE
.\rollback-migration.ps1 -MigrationName "InitialCreation" -ProjectPath "../src/HogeProject.Infrastructure"

.EXAMPLE
.\rollback-migration.ps1 -MigrationName "VariousUpdate" -StartupProject "../src/HogeProject.Web"

.EXAMPLE
.\rollback-migration.ps1 -Initialize -ProjectPath "../src/HogeProject.Infrastructure" -StartupProject "../src/HogeProject.Web"
#>

param(
    [Parameter(Mandatory = $false, HelpMessage = "ロールバック先のマイグレーション名を指定してください（Initialize オプション使用時は不要）")]
    [string]$MigrationName,

    [Parameter(Mandatory = $true, HelpMessage = "Entity Framework プロジェクト(DBContextが含まれるプロジェクト)のパスを本スクリプトからの相対パスで指定してください")]
    [string]$ProjectPath,

    [Parameter(Mandatory = $true, HelpMessage = "スタートアッププロジェクトのパスを本スクリプトからの相対パスで指定してください")]
    [string]$StartupProject,

    [Parameter(Mandatory = $false)]
    [switch]$Initialize,

    [Parameter(Mandatory = $false)]
    [switch]$SkipConfirmation
)

# エラー時の動作設定
$ErrorActionPreference = "Stop"

# ログ出力関数
function Write-Log {
    param([string]$Message, [string]$Level = "INFO")
    $timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
    $color = switch ($Level) {
        "ERROR" { "Red" }
        "WARN"  { "Yellow" }
        "SUCCESS" { "Green" }
        default { "White" }
    }
    Write-Host "[$timestamp][$Level] $Message" -ForegroundColor $color
}

# パス解決関数
function Resolve-ProjectPath {
    param([string]$Path, [string]$Description)

    # PSScriptRootからの相対パスとして解決
    if (-not [System.IO.Path]::IsPathRooted($Path)) {
        $resolvedPath = Join-Path $PSScriptRoot $Path
        $resolvedPath = [System.IO.Path]::GetFullPath($resolvedPath)
    } else {
        $resolvedPath = $Path
    }

    Write-Log "$Description パス解決: $Path -> $resolvedPath"
    return $resolvedPath
}

# プロジェクトパスの検証
function Test-ProjectPath {
    param([string]$Path, [string]$Description = "プロジェクト")

    $resolvedPath = Resolve-ProjectPath $Path $Description

    if (-not (Test-Path $resolvedPath)) {
        Write-Log "$Description パスが存在しません: $resolvedPath" "ERROR"
        return @{ IsValid = $false; ResolvedPath = $resolvedPath }
    }

    $csprojFiles = Get-ChildItem -Path $resolvedPath -Filter "*.csproj" -ErrorAction SilentlyContinue
    if ($csprojFiles.Count -eq 0) {
        Write-Log "指定された$Description パスに.csprojファイルが見つかりません: $resolvedPath" "ERROR"
        return @{ IsValid = $false; ResolvedPath = $resolvedPath }
    }

    Write-Log "$Description パスを確認しました: $resolvedPath" "SUCCESS"
    return @{ IsValid = $true; ResolvedPath = $resolvedPath }
}

# マイグレーション履歴の取得
function Get-MigrationList {
    param([string]$ProjectPath, [string]$StartupProject)

    try {
        Write-Log "マイグレーション履歴を取得しています..."
        $command = "dotnet ef migrations list --project `"$ProjectPath`" --no-build"
        if ($StartupProject) {
            $command += " -s `"$StartupProject`""
        }
        Write-Log "実行コマンド: $command"

        $result = if ($StartupProject) {
            & dotnet ef migrations list --project $ProjectPath --no-build -s $StartupProject 2>&1
        } else {
            & dotnet ef migrations list --project $ProjectPath --no-build 2>&1
        }

        if ($LASTEXITCODE -ne 0) {
            Write-Log "マイグレーション履歴の取得に失敗しました: $result" "ERROR"
            return $null
        }

        # 出力から実際のマイグレーション名のみを抽出
        $migrations = @()
        $result | ForEach-Object {
            if ($_ -match "^\s*(\d{14}_\w+)") {
                $migrations += $matches[1]
            }
        }

        Write-Log "取得したマイグレーション数: $($migrations.Count)"
        return $migrations
    }
    catch {
        Write-Log "マイグレーション履歴の取得中にエラーが発生しました: $($_.Exception.Message)" "ERROR"
        return $null
    }
}

# マイグレーションの検証
function Test-MigrationRollback {
    param([string[]]$Migrations, [string]$TargetMigration)

    if ($Migrations.Count -eq 0) {
        Write-Log "マイグレーションが存在しません" "ERROR"
        return @{ IsValid = $false; Message = "マイグレーションが存在しません" }
    }

    # 対象マイグレーションがリストに存在するか確認
    $targetIndex = -1
    for ($i = 0; $i -lt $Migrations.Count; $i++) {
        if ($Migrations[$i] -eq $TargetMigration -or $Migrations[$i] -like "*$TargetMigration*") {
            $targetIndex = $i
            $TargetMigration = $Migrations[$i]  # 完全なマイグレーション名に更新
            break
        }
    }

    if ($targetIndex -eq -1) {
        Write-Log "指定されたマイグレーションが見つかりません: $TargetMigration" "ERROR"
        return @{ IsValid = $false; Message = "指定されたマイグレーションが見つかりません" }
    }

    # 最新のマイグレーションかどうかチェック
    $latestIndex = $Migrations.Count - 1
    if ($targetIndex -eq $latestIndex) {
        Write-Log "指定されたマイグレーションは最新です。ロールバックは不要です。" "WARN"
        return @{ IsValid = $false; Message = "最新のマイグレーションが指定されました" }
    }

    if ($targetIndex -gt $latestIndex) {
        Write-Log "指定されたマイグレーションは現在より新しいです: $TargetMigration" "ERROR"
        return @{ IsValid = $false; Message = "未来のマイグレーションが指定されました" }
    }

    # ロールバック対象の数を計算
    $rollbackCount = $latestIndex - $targetIndex

    Write-Log "検証結果:" "SUCCESS"
    Write-Log "  対象マイグレーション: $TargetMigration"
    Write-Log "  現在の最新: $($Migrations[$latestIndex])"
    Write-Log "  ロールバック対象数: $rollbackCount 個のマイグレーション"

    return @{
        IsValid = $true
        TargetMigration = $TargetMigration
        RollbackCount = $rollbackCount
        Migrations = $Migrations
    }
}

# データベースのロールバック
function Invoke-DatabaseRollback {
    param([string]$ProjectPath, [string]$TargetMigration, [string]$StartupProject)

    try {
        Write-Log "データベースをロールバックしています: $TargetMigration"
        $command = "dotnet ef database update `"$TargetMigration`" --project `"$ProjectPath`""
        if ($StartupProject) {
            $command += " -s `"$StartupProject`""
        }
        Write-Log "実行コマンド: $command"

        $result = if ($StartupProject) {
            & dotnet ef database update $TargetMigration --project $ProjectPath -s $StartupProject 2>&1
        } else {
            & dotnet ef database update $TargetMigration --project $ProjectPath 2>&1
        }

        if ($LASTEXITCODE -ne 0) {
            Write-Log "データベースのロールバックに失敗しました: $result" "ERROR"
            return $false
        }

        Write-Log "データベースのロールバックが完了しました" "SUCCESS"
        return $true
    }
    catch {
        Write-Log "データベースのロールバック中にエラーが発生しました: $($_.Exception.Message)" "ERROR"
        return $false
    }
}

# マイグレーションファイルの削除
function Remove-MigrationFiles {
    param([string]$ProjectPath, [int]$Count, [string]$StartupProject)

    try {
        Write-Log "マイグレーションファイルを削除しています（$Count 個）"

        for ($i = 0; $i -lt $Count; $i++) {
            Write-Log "マイグレーション削除 ($($i + 1)/$Count)"
            $command = "dotnet ef migrations remove --project `"$ProjectPath`" --force"
            if ($StartupProject) {
                $command += " -s `"$StartupProject`""
            }
            Write-Log "実行コマンド: $command"

            $result = if ($StartupProject) {
                & dotnet ef migrations remove --project $ProjectPath --force -s $StartupProject 2>&1
            } else {
                & dotnet ef migrations remove --project $ProjectPath --force 2>&1
            }

            if ($LASTEXITCODE -ne 0) {
                Write-Log "マイグレーションファイルの削除に失敗しました: $result" "ERROR"
                return $false
            }
        }

        Write-Log "マイグレーションファイルの削除が完了しました" "SUCCESS"
        return $true
    }
    catch {
        Write-Log "マイグレーションファイルの削除中にエラーが発生しました: $($_.Exception.Message)" "ERROR"
        return $false
    }
}

# 初期状態への完全ロールバック
function Invoke-InitializeRollback {
    param([string]$ProjectPath, [string]$StartupProject)

    try {
        Write-Log "初期状態への完全ロールバックを開始します"

        # 全てのマイグレーションを削除
        Write-Log "全てのマイグレーションファイルを削除しています..."

        $migrationRemoved = $true
        $removeCount = 0

        while ($migrationRemoved) {
            $removeCount++
            Write-Log "マイグレーション削除試行 ($removeCount)"

            $command = "dotnet ef migrations remove --project `"$ProjectPath`" --force"
            if ($StartupProject) {
                $command += " -s `"$StartupProject`""
            }
            Write-Log "実行コマンド: $command"

            $result = if ($StartupProject) {
                & dotnet ef migrations remove --project $ProjectPath --force -s $StartupProject 2>&1
            } else {
                & dotnet ef migrations remove --project $ProjectPath --force 2>&1
            }

            if ($LASTEXITCODE -ne 0) {
                # エラーが発生した場合、マイグレーションが残っていないと判断
                $migrationRemoved = $false
                Write-Log "マイグレーション削除完了（削除数: $($removeCount - 1)）"
            } else {
                Write-Log "マイグレーション削除成功 ($removeCount)"
            }
        }

        # データベースをDrop
        Write-Log "データベースをDropしています..."
        $command = "dotnet ef database drop --project `"$ProjectPath`" --force"
        if ($StartupProject) {
            $command += " -s `"$StartupProject`""
        }
        Write-Log "実行コマンド: $command"

        $result = if ($StartupProject) {
            & dotnet ef database drop --project $ProjectPath --force -s $StartupProject 2>&1
        } else {
            & dotnet ef database drop --project $ProjectPath --force 2>&1
        }

        if ($LASTEXITCODE -ne 0) {
            Write-Log "データベースのDropに失敗しました: $result" "ERROR"
            return $false
        }

        Write-Log "初期状態への完全ロールバックが完了しました" "SUCCESS"
        Write-Log "削除したマイグレーション数: $($removeCount - 1)"
        return $true
    }
    catch {
        Write-Log "初期状態ロールバック中にエラーが発生しました: $($_.Exception.Message)" "ERROR"
        return $false
    }
}

# メイン処理
function Main {
    Write-Log "=== Entity Framework マイグレーションロールバック開始 ==="

    if ($Initialize) {
        Write-Log "モード: 初期状態への完全ロールバック"
    } else {
        Write-Log "モード: 指定マイグレーションまでのロールバック"
        Write-Log "対象マイグレーション: $MigrationName"
    }
    Write-Log "プロジェクトパス: $ProjectPath"
    Write-Log "スタートアッププロジェクト: $StartupProject"

    # Initialize モードでは MigrationName の検証をスキップ
    if (-not $Initialize -and [string]::IsNullOrWhiteSpace($MigrationName)) {
        Write-Log "MigrationName が指定されていません。Initialize モードでない場合は必須です。" "ERROR"
        exit 1
    }

    # プロジェクトパスの検証
    $projectValidation = Test-ProjectPath $ProjectPath "プロジェクト"
    if (-not $projectValidation.IsValid) {
        exit 1
    }
    $resolvedProjectPath = $projectValidation.ResolvedPath

    # スタートアッププロジェクトパスの検証
    $startupValidation = Test-ProjectPath $StartupProject "スタートアッププロジェクト"
    if (-not $startupValidation.IsValid) {
        exit 1
    }
    $resolvedStartupPath = $startupValidation.ResolvedPath

    # Initialize モードの処理
    if ($Initialize) {
        # 確認プロンプト（初期化の警告）
        if (-not $SkipConfirmation) {
            Write-Log "=== 警告: 初期状態への完全ロールバック ===" "WARN"
            Write-Log "以下の処理を実行します:"
            Write-Log "  1. 全てのマイグレーションファイルを削除"
            Write-Log "  2. データベースを完全に削除 (Drop)"
            Write-Log "  使用するプロジェクト: $resolvedProjectPath"
            Write-Log "  使用するスタートアッププロジェクト: $resolvedStartupPath"
            Write-Log ""
            Write-Log "この操作により、データベースと全てのデータが失われます。" "WARN"
            Write-Log "本当に実行してもよろしいですか？" "WARN"
            $confirmation = Read-Host "実行しますか？ (y/N)"
            if ($confirmation -ne "y" -and $confirmation -ne "Y") {
                Write-Log "処理をキャンセルしました" "WARN"
                exit 0
            }
        }

        # 初期状態への完全ロールバック実行
        if (-not (Invoke-InitializeRollback $resolvedProjectPath $resolvedStartupPath)) {
            Write-Log "初期状態ロールバックに失敗しました" "ERROR"
            exit 1
        }

        Write-Log "=== 初期状態ロールバック処理が正常に完了しました ===" "SUCCESS"
    } else {
        # 通常のロールバック処理

        # マイグレーション履歴の取得
        $migrations = Get-MigrationList $resolvedProjectPath $resolvedStartupPath
        if (-not $migrations) {
            exit 1
        }

        # マイグレーションの検証
        $validationResult = Test-MigrationRollback $migrations $MigrationName
        if (-not $validationResult.IsValid) {
            Write-Log "ロールバック処理を中断しました: $($validationResult.Message)" "WARN"
            exit 0
        }

        # 確認プロンプト
        if (-not $SkipConfirmation) {
            Write-Log "以下の処理を実行します:"
            Write-Log "  1. データベースを '$($validationResult.TargetMigration)' までロールバック"
            Write-Log "  2. $($validationResult.RollbackCount) 個のマイグレーションファイルを削除"
            Write-Log "  使用するプロジェクト: $resolvedProjectPath"
            Write-Log "  使用するスタートアッププロジェクト: $resolvedStartupPath"
            Write-Log ""
            $confirmation = Read-Host "実行しますか？ (y/N)"
            if ($confirmation -ne "y" -and $confirmation -ne "Y") {
                Write-Log "処理をキャンセルしました" "WARN"
                exit 0
            }
        }

        # データベースのロールバック実行
        if (-not (Invoke-DatabaseRollback $resolvedProjectPath $validationResult.TargetMigration $resolvedStartupPath)) {
            Write-Log "データベースのロールバックに失敗しました" "ERROR"
            exit 1
        }

        # マイグレーションファイルの削除実行
        if (-not (Remove-MigrationFiles $resolvedProjectPath $validationResult.RollbackCount $resolvedStartupPath)) {
            Write-Log "マイグレーションファイルの削除に失敗しました" "ERROR"
            exit 1
        }

        Write-Log "=== ロールバック処理が正常に完了しました ===" "SUCCESS"
        Write-Log "ロールバック先: $($validationResult.TargetMigration)"
        Write-Log "削除したマイグレーション数: $($validationResult.RollbackCount)"
    }
}

# スクリプト実行
try {
    Main
}
catch {
    Write-Log "予期しないエラーが発生しました: $($_.Exception.Message)" "ERROR"
    exit 1
}
