$serviceName = "{serviceName}"
$backgroundJobServerProjectName = "{backgroundJobServerProjectName}"

Stop-Service -Name $serviceName -Force

# サービスが停止するまで少し待つ
Start-Sleep -Seconds 3

sc.exe delete $serviceName
