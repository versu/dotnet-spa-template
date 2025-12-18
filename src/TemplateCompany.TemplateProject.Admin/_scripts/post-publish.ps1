Param(
  # ビルド構成（例：Release、Sta）
  [string]$Configuration,
  # 環境名（例：Development、Production）
  [string]$Env,
  # ビルド成果物の出力パス
  [string]$OutputPath
)

#---------------------------------------------------------------------------------------------------------
# TemplateCompany.TemplateProject.Web の発行後処理を行うスクリプト
#---------------------------------------------------------------------------------------------------------

Set-Location $PSScriptRoot

Write-Host "Configuration: $($Configuration)"
Write-Host "Env: $($Env)"
Write-Host "OutputPath: $($OutputPath)"

# ClientAppのディレクトリ
$clientAppDir = Resolve-Path "../ClientApp"

# ------------------------------------------------------------------------
# ClientAppをビルド
# ------------------------------------------------------------------------
Write-Host "Building ClientApp..."
Set-Location $clientAppDir
if ($Env -eq "Development") {
  npm run build:dev
} else {
  npm run build
}

if ($LASTEXITCODE -ne 0) {
  Write-Error "ClientApp build failed"
  exit 1
}

# ------------------------------------------------------------------------
# ビルド成果物をpublish成果物フォルダにコピー
# ------------------------------------------------------------------------
$buildDir = Join-Path $clientAppDir "build"
$destinationClientAppDir = Join-Path $OutputPath "ClientApp"

Write-Host "Copying build artifacts from $buildDir to $destinationClientAppDir..."

# 既存のClientAppフォルダがある場合は削除
if (Test-Path $destinationClientAppDir) {
  Write-Host "Removing existing ClientApp directory..."
  Remove-Item -Path $destinationClientAppDir -Recurse -Force
}

# ClientAppディレクトリを作成
New-Item -Path $destinationClientAppDir -ItemType Directory | Out-Null

# ビルド成果物をコピー
Copy-Item -Path $buildDir -Destination $destinationClientAppDir -Recurse -Force

Write-Host "ClientApp build completed and copied successfully to $destinationClientAppDir/build"
