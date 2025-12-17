#Requires -Version 5.1

<#
.SYNOPSIS
    copySettings.json の設定内容に基づいてファイルやフォルダをコピーするユーティリティスクリプト

.DESCRIPTION
    指定された sourceType と destinationType に基づいて、設定ファイルで定義されたファイル/フォルダコピーを実行します。
    各ルールの createDestinationDirectory 設定に従って、コピー先ディレクトリの自動作成を制御します。

    ファイルとフォルダは自動判定され、フォルダの場合は再帰的にコピーされます。
    フォルダコピーの場合、destinationPath にフォルダ名ごとコピーされます。
    例: sourcePath "hoge/fuga" を destinationPath "hoge2" にコピーすると "hoge2/fuga/..." となります。

    各マッピングに workDir を指定することで、ルール内のパスの基準ディレクトリを変更できます。
    workDir が指定されている場合、sourcePath と destinationPath は workDir からの相対パスとして処理されます。
    workDir はスクリプトディレクトリからの相対パスで指定します。

    sourcePath と destinationPath では変数を使用できます。変数は {{.変数名}} の形式で指定します。

    組み込み変数:
      {{.CAL_VAR}} - 現在の日時 (yyyy.MM.dd.HHmm 形式、例: 2025.10.26.1011)

    カスタム変数:
      各マッピングの vars セクションで変数のデフォルト値を定義できます。
      vars セクションのデフォルト値には、組み込み変数や他の変数を使用できます（多段階展開）。
      スクリプト実行時に -変数名 "値" の形式で変数を指定すると、デフォルト値を上書きできます。
      vars セクションで定義されていない変数も使用でき、その場合は空文字列として扱われます。

    変数の優先順位:
      1. スクリプト引数（最優先）
      2. vars セクションのデフォルト値
      3. 空文字列（未定義の場合）

.PARAMETER SourceType
    コピー元のタイプ (必須)。copySettings.json の sourceType に対応します。

.PARAMETER DestinationType
    コピー先のタイプ (任意)。指定しない場合、指定された sourceType の全ての destinationType が対象となります。

.PARAMETER ConfigPath
    設定ファイルのパス (任意)。指定しない場合、スクリプトと同じディレクトリの copySettings.json を使用します。
    絶対パスまたは相対パス (スクリプトディレクトリからの相対) を指定できます。

.EXAMPLE
    .\file-copy-util.ps1 -SourceType builded -DestinationType reportServer
    デフォルトの変数値を使用してコピー

.EXAMPLE
    .\file-copy-util.ps1 -SourceType builded -DestinationType reportServer -hoge "customValue"
    変数 hoge の値を "customValue" に上書きしてコピー

.EXAMPLE
    .\file-copy-util.ps1 -SourceType builded -DestinationType reportServer -version "v1.0.0" -env "staging"
    複数の変数を指定してコピー

.EXAMPLE
    .\file-copy-util.ps1 -SourceType fujiplus -ConfigPath "copySettings.production.json"
    カスタム設定ファイルを使用 (相対パス)
#>

[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$SourceType,

    [Parameter(Mandatory = $false)]
    [string]$DestinationType,

    [Parameter(Mandatory = $false)]
    [string]$ConfigPath,

    [Parameter(ValueFromRemainingArguments = $true)]
    [string[]]$ExtraParams
)

# エラー時に停止
$ErrorActionPreference = "Stop"

# スクリプトのディレクトリを取得
$scriptDir = $PSScriptRoot

# 組み込み変数の定義
$builtInVariables = @{
    "CAL_VAR" = Get-Date -Format "yyyy.MM.dd.HHmm"
}

# スクリプト引数から変数を抽出
$scriptVariables = @{}
if ($ExtraParams) {
    for ($i = 0; $i -lt $ExtraParams.Count; $i += 2) {
        if ($ExtraParams[$i] -match "^-(.+)$") {
            $varName = $Matches[1]
            if ($i + 1 -lt $ExtraParams.Count) {
                $varValue = $ExtraParams[$i + 1]
                $scriptVariables[$varName] = $varValue
            }
        }
    }
}

# 変数置換関数（多段階展開対応）
function Expand-Variables {
    param(
        [string]$Template,
        [hashtable]$Variables
    )

    if ([string]::IsNullOrEmpty($Template)) {
        return $Template
    }

    $result = $Template
    $maxIterations = 10  # 循環参照防止
    $iteration = 0

    # 変数が含まれなくなるまで繰り返し置換
    while ($result -match '\{\{\.[\w_]+\}\}' -and $iteration -lt $maxIterations) {
        $changed = $false
        foreach ($key in $Variables.Keys) {
            $pattern = "\{\{\.${key}\}\}"
            if ($result -match $pattern) {
                $value = $Variables[$key]
                if ($null -eq $value) {
                    $value = ""
                }
                $result = $result -replace $pattern, $value
                $changed = $true
            }
        }
        if (-not $changed) {
            break
        }
        $iteration++
    }

    # 未解決の変数を空文字列に置換
    $result = $result -replace '\{\{\.[\w_]+\}\}', ''

    return $result
}

# 設定ファイルのパスを決定
if ($ConfigPath) {
    # パラメータで指定された場合
    if ([System.IO.Path]::IsPathRooted($ConfigPath)) {
        # 絶対パスの場合はそのまま使用
        $configPath = $ConfigPath
    } else {
        # 相対パスの場合はスクリプトディレクトリからの相対パスとして解決
        $configPath = Join-Path $scriptDir $ConfigPath
    }
} else {
    # パラメータ未指定の場合はデフォルト (copySettings.json)
    $configPath = Join-Path $scriptDir "copySettings.json"
}

# 設定ファイルの存在確認
if (-not (Test-Path $configPath)) {
    Write-Error "設定ファイルが見つかりません: $configPath"
    exit 1
}

Write-Host "設定ファイルを読み込んでいます: $configPath" -ForegroundColor Cyan

# JSON設定ファイルを読み込み
try {
    $config = Get-Content $configPath -Raw -Encoding UTF8 | ConvertFrom-Json
}
catch {
    Write-Error "設定ファイルの読み込みに失敗しました: $_"
    exit 1
}

# マッピングの検索
$mappings = $config.mappings | Where-Object { $_.sourceType -eq $SourceType }

if ($DestinationType) {
    $mappings = $mappings | Where-Object { $_.destinationType -eq $DestinationType }
}

if (-not $mappings) {
    Write-Warning "指定された条件に一致するマッピングが見つかりませんでした。"
    Write-Warning "  SourceType: $SourceType"
    if ($DestinationType) {
        Write-Warning "  DestinationType: $DestinationType"
    }
    exit 0
}

# 一意性の検証 (DestinationType が指定されている場合)
if ($DestinationType) {
    $matchCount = @($mappings).Count
    if ($matchCount -gt 1) {
        Write-Error "sourceType '$SourceType' と destinationType '$DestinationType' の組み合わせが一意ではありません。(${matchCount}件見つかりました)"
        exit 1
    }
}

# 配列に変換 (単一の場合も配列として扱う)
$mappings = @($mappings)

Write-Host "対象のマッピング数: $($mappings.Count)" -ForegroundColor Cyan

# 統計情報
$stats = @{
    TotalRules = 0
    CopiedFiles = 0
    CopiedDirectories = 0
    Skipped = 0
    Failed = 0
}

# 各マッピングを処理
foreach ($mapping in $mappings) {
    Write-Host "`n[sourceType: $($mapping.sourceType), destinationType: $($mapping.destinationType)]" -ForegroundColor Green

    # ========================================
    # 変数の解決
    # ========================================

    # 1. 組み込み変数から開始
    $resolvedVariables = $builtInVariables.Clone()

    # 2. vars セクションのデフォルト値を適用
    if ($mapping.PSObject.Properties.Name -contains "vars" -and $mapping.vars) {
        foreach ($varDef in $mapping.vars) {
            foreach ($prop in $varDef.PSObject.Properties) {
                $varName = $prop.Name
                $varValue = $prop.Value

                # デフォルト値に変数が含まれる場合は展開
                if ($varValue -match '\{\{\.[\w_]+\}\}') {
                    $varValue = Expand-Variables -Template $varValue -Variables $resolvedVariables
                }

                $resolvedVariables[$varName] = $varValue
            }
        }
    }

    # 3. スクリプト引数で上書き（最優先）
    foreach ($scriptVarName in $scriptVariables.Keys) {
        $resolvedVariables[$scriptVarName] = $scriptVariables[$scriptVarName]
    }

    # デバッグ: 解決された変数を表示
    if ($resolvedVariables.Count -gt 1) {  # 組み込み変数以外がある場合のみ表示
        Write-Host "  変数:" -ForegroundColor DarkCyan
        foreach ($varName in ($resolvedVariables.Keys | Sort-Object)) {
            if ($varName -ne "CAL_VAR") {
                Write-Host "    $varName = $($resolvedVariables[$varName])" -ForegroundColor DarkGray
            }
        }
    }

    # ========================================
    # workDir の処理
    # ========================================
    if ($mapping.PSObject.Properties.Name -contains "workDir" -and $mapping.workDir) {
        # workDir が指定されている場合
        $workDirRelative = $mapping.workDir
        $baseDir = Join-Path $scriptDir $workDirRelative

        # baseDir の存在確認
        if (-not (Test-Path $baseDir)) {
            Write-Warning "  [警告] workDir が存在しません: $workDirRelative"
            Write-Warning "         このマッピングの全ルールをスキップします"
            continue
        }

        # 正規化された絶対パスを取得
        try {
            $baseDir = Convert-Path $baseDir
            Write-Host "  作業ディレクトリ: $baseDir" -ForegroundColor DarkCyan
        }
        catch {
            Write-Warning "  [警告] workDir の解決に失敗しました: $workDirRelative"
            Write-Warning "         このマッピングの全ルールをスキップします"
            continue
        }
    } else {
        # workDir が未指定の場合は、スクリプトディレクトリを基準とする
        $baseDir = $scriptDir
    }

    foreach ($rule in $mapping.rules) {
        $stats.TotalRules++

        # ========================================
        # sourcePath の変数置換
        # ========================================
        $sourceRelativePathOriginal = $rule.sourcePath
        $sourceRelativePath = Expand-Variables -Template $sourceRelativePathOriginal -Variables $resolvedVariables
        $sourceAbsolutePath = Join-Path $baseDir $sourceRelativePath

        # ソースの存在確認
        if (-not (Test-Path $sourceAbsolutePath)) {
            Write-Warning "  [スキップ] ソースが存在しません: $sourceRelativePath"
            $stats.Skipped++
            continue
        }

        # Convert-Path でソースの正規化された絶対パスを取得
        try {
            $sourceAbsolutePath = Convert-Path $sourceAbsolutePath
        }
        catch {
            Write-Warning "  [スキップ] ソースパスの解決に失敗しました: $sourceRelativePath ($_)"
            $stats.Skipped++
            continue
        }

        # ソースがディレクトリかファイルかを判定
        $isDirectory = Test-Path $sourceAbsolutePath -PathType Container

        # ========================================
        # destinationPath の変数置換
        # ========================================
        $destRelativePathOriginal = $rule.destinationPath
        $destRelativePath = Expand-Variables -Template $destRelativePathOriginal -Variables $resolvedVariables
        $destAbsolutePath = Join-Path $baseDir $destRelativePath

        # コピー先ディレクトリのパスとコピータイプを決定
        if ($isDirectory) {
            # フォルダの場合: destinationPath 自体がコピー先親ディレクトリ
            # Copy-Item -Recurse は、コピー先にソースフォルダ名のディレクトリを自動作成する
            $destDirectory = $destAbsolutePath
            $copyType = "フォルダコピー"
        } else {
            # ファイルの場合: destinationPath の親ディレクトリがコピー先ディレクトリ
            $destDirectory = Split-Path -Parent $destAbsolutePath
            $copyType = "ファイルコピー"
        }

        # コピー先ディレクトリの存在確認
        if (-not (Test-Path $destDirectory)) {
            # createDestinationDirectory の設定を確認 (デフォルトは false)
            $createDir = $false
            if ($rule.PSObject.Properties.Name -contains "createDestinationDirectory") {
                $createDir = $rule.createDestinationDirectory
            }

            if ($createDir) {
                # ディレクトリを作成
                try {
                    Write-Host "  [作成] コピー先ディレクトリを作成します: $destDirectory" -ForegroundColor Yellow
                    New-Item -Path $destDirectory -ItemType Directory -Force | Out-Null
                }
                catch {
                    Write-Error "  [失敗] ディレクトリの作成に失敗しました: $destDirectory ($_)"
                    $stats.Failed++
                    continue
                }
            }
            else {
                Write-Warning "  [スキップ] コピー先ディレクトリが存在しません: $destDirectory"
                Write-Warning "            (createDestinationDirectory が false または未設定です)"
                $stats.Skipped++
                continue
            }
        }

        # ファイル/フォルダをコピー
        try {
            # 変数が置換された場合は元のパスも表示
            $pathChanged = ($sourceRelativePathOriginal -ne $sourceRelativePath) -or ($destRelativePathOriginal -ne $destRelativePath)

            if ($pathChanged) {
                Write-Host "  [$copyType] $sourceRelativePath -> $destRelativePath" -ForegroundColor Cyan
                if ($sourceRelativePathOriginal -ne $sourceRelativePath) {
                    Write-Host "             (元sourcePath: $sourceRelativePathOriginal)" -ForegroundColor DarkGray
                }
                if ($destRelativePathOriginal -ne $destRelativePath) {
                    Write-Host "             (元destinationPath: $destRelativePathOriginal)" -ForegroundColor DarkGray
                }
            } else {
                Write-Host "  [$copyType] $sourceRelativePath -> $destRelativePath" -ForegroundColor Cyan
            }

            if ($isDirectory) {
                # フォルダコピー (再帰的)
                Copy-Item -Path $sourceAbsolutePath -Destination $destDirectory -Recurse -Force
                $stats.CopiedDirectories++
            } else {
                # ファイルコピー
                Copy-Item -Path $sourceAbsolutePath -Destination $destAbsolutePath -Force
                $stats.CopiedFiles++
            }
        }
        catch {
            Write-Error "  [失敗] ${copyType}に失敗しました: $_"
            $stats.Failed++
        }
    }
}

# 結果サマリーを表示
Write-Host "`n================================" -ForegroundColor Cyan
Write-Host "コピー処理が完了しました" -ForegroundColor Cyan
Write-Host "================================" -ForegroundColor Cyan
Write-Host "  総ルール数        : $($stats.TotalRules)"
Write-Host "  ファイルコピー成功: $($stats.CopiedFiles)" -ForegroundColor Green
Write-Host "  フォルダコピー成功: $($stats.CopiedDirectories)" -ForegroundColor Green
Write-Host "  スキップ          : $($stats.Skipped)" -ForegroundColor Yellow
Write-Host "  失敗              : $($stats.Failed)" -ForegroundColor Red

if ($stats.Failed -gt 0) {
    exit 1
}
