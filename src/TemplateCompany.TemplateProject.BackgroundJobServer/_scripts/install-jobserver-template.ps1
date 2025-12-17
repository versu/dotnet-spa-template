# サービス名
$serviceName = "{serviceName}"
$env = "{env}"
$backgroundJobServerProjectName = "{backgroundJobServerProjectName}"

# jobserverのパス
$exePath = "$($PSScriptRoot)/$($backgroundJobServerProjectName).exe"

# サービスを作成
$scCommand = "sc.exe create $serviceName binPath= `"`"$exePath`" --environment=$env`" start= auto"
Invoke-Expression $scCommand

# サービスが作成されるまで少し待つ
# ※sc.exe は サービスの作成要求をService Control Manager（SCM）に送信 します。コマンドの戻り値が返る時点で、登録処理が「リクエスト済み」なだけで、SCM側の内部更新が完全に反映されていない瞬間がごく短時間発生することがあるので、少し待機します。
Start-Sleep -Seconds 3

# サービスを開始
Start-Service $serviceName

# サービス作成の結果を表示
if ((Get-Service -Name $serviceName -ErrorAction SilentlyContinue) -ne $null) {
  Write-Host "Service '$serviceName' created successfully."
}
else {
  Write-Host "Failed to create service '$serviceName'."
}
