Param(
  # ビルド構成（例：Release、Sta）
  [string]$Configuration,
  # 環境名（例：Development、Production）
  [string]$Env,
  # ビルド成果物の出力パス
  [string]$OutputPath,
  # デプロイ先の環境（例: companyA, cmponyB, companyB-test ...etc）
  [string]$DeployEnv
)

# Background Job Server プロジェクトの名前
$backgroundJobServerProjectName = "TemplateCompany.TemplateProject.BackgroundJobServer"

# Background Job Server に登録する非同期ジョブが定義されているプロジェクト名
$backgroundJobProjectName = "TemplateCompany.TemplateProject.BackgroundJob"

# サービス名
$serviceNameBase = "TemplateProjectJobWorker"

#---------------------------------------------------------------------------------------------------------
# Background Job Server のビルド後処理を行うスクリプト
#---------------------------------------------------------------------------------------------------------

Set-Location $PSScriptRoot

# Background Job Server に登録する非同期ジョブのアセンブリパス
$jobAssemblyPath = Resolve-Path "../../$($backgroundJobProjectName)/bin/$($Configuration)/net9.0/$($backgroundJobProjectName).dll"
$jobServerOutputDir = $OutputPath

Write-Host "Env: $($Env)"
Write-Host "DeployEnv: $($DeployEnv)"
Write-Host "jobServerOutputDir: $($jobServerOutputDir)"

# ------------------------------------------------------------------------
# Background Job Server に登録する非同期ジョブのアセンブリのMVIDを取得
# ------------------------------------------------------------------------
$jobMvid = [System.Reflection.Assembly]::LoadFile($jobAssemblyPath).ManifestModule.ModuleVersionId.ToString()
Write-Host "JobMVID: $($jobMvid)"

# ------------------------------------------------------------------------
# JobServerのビルド成果物の出力ディレクトリ名をMVIDに変更
# ------------------------------------------------------------------------
$newPath = Join-Path (Split-Path $jobServerOutputDir -Parent) $jobMvid
# 新しいフォルダが既に存在する場合は削除する
if (Test-Path -Path $newPath) {
  Remove-Item -Path $newPath -Recurse -Force
}
Move-Item -Path $jobServerOutputDir -Destination $newPath -Force

Write-Host "Folder renamed to: $newPath"

# ------------------------------------------------------------------------
# デプロイ用のバッチテンプレートを書き換えて、ビルド成果物の出力ディレクトリに出力する
# ------------------------------------------------------------------------

# テンプレートファイルのパス
$templateFilePath = Resolve-Path "./install-jobserver-template.ps1"

# 出力先のディレクトリ
$outputDirectory = $newPath

# 出力先のパス
$outputFilePath = Join-Path -Path $outputDirectory -ChildPath "install-jobserver.ps1"

# テンプレートファイルの内容を読み込む
$templateContent = Get-Content -Path $templateFilePath

# windows サービスに登録するサービス名
$serviceName;
if ($DeployEnv) {
  $serviceName = "$($serviceNameBase)-$($DeployEnv)-$($jobMvid)"
}
else{
  $serviceName = "$($serviceNameBase)-$($jobMvid)"
}

# serviceName は 80 文字以内 に収める必要がある
# 理由: 80 文字を超えるサービス名のサービスを Start-Service, Stop-Service で登録・停止しようとすると、エラーとなる。
# これは PowerShell v5 系までの仕様であるため、PowerShell v7 系にアップグレードしたり、Start-Service, Stop-Serviceではなく、sc.exe で 登録・停止を行うようにすることで解決するらしいが、現状は 80 文字以内に収めるようにする。
if ($serviceName.Length -gt 80) {
  Write-Host "Error: Service name is too long ($($serviceName.Length) characters). Maximum is 80 characters." -ForegroundColor Red
  Write-Host "Service name: $($serviceName)" -ForegroundColor Red
  exit 1
}

# 置換する変数と新しい値を設定
$replacements = @{
  '{serviceName}' = "$($serviceName)"
  '{env}'         = "$($Env)"
  '{backgroundJobServerProjectName}' = "$($backgroundJobServerProjectName)"
}

# 変数の値を書き換える
foreach ($key in $replacements.Keys) {
  $templateContent = $templateContent -replace [regex]::Escape($key), $replacements[$key]
}

# 出力ディレクトリが存在しない場合は作成する
if (-not (Test-Path -Path $outputDirectory)) {
  New-Item -Path $outputDirectory -ItemType Directory | Out-Null
}

# 新しいスクリプトを指定したフォルダに保存する
$templateContent | Set-Content -Path $outputFilePath -Encoding UTF8

Write-Host "The script has been updated and saved to $outputFilePath"

# ------------------------------------------------------------------------
# 古いJobServerの停止・削除用スクリプトをビルド成果物の出力ディレクトリに出力にする
# ------------------------------------------------------------------------

# 古いJobServerの停止・削除用スクリプトテンプレートファイルのパス
$deleteOldJobServerTemplateFilePath = Resolve-Path "./delete-old-jobserver-template.ps1"

# 出力先のパス
$deleteOldJobServerOutputFilePath = Join-Path -Path $outputDirectory -ChildPath "delete-old-jobserver.ps1"

# テンプレートファイルの内容を読み込む
$deleteOldJobServerTemplateContent = Get-Content -Path $deleteOldJobServerTemplateFilePath

# 置換する変数と新しい値を設定
$deleteOldJobServerTemplateReplacements = @{
  '{serviceName}' = "$($serviceName)"
  '{backgroundJobServerProjectName}' = "$($backgroundJobServerProjectName)"
}

# 変数の値を書き換える
foreach ($key in $deleteOldJobServerTemplateReplacements.Keys) {
  $deleteOldJobServerTemplateContent = $deleteOldJobServerTemplateContent -replace [regex]::Escape($key), $deleteOldJobServerTemplateReplacements[$key]
}

# 新しいスクリプトを指定したフォルダに保存する
$deleteOldJobServerTemplateContent | Set-Content -Path $deleteOldJobServerOutputFilePath -Encoding UTF8

Write-Host "The script has been updated and saved to $deleteOldJobServerOutputFilePath"
