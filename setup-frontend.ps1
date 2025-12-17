# エラーが発生した場合は停止
$ErrorActionPreference = "Stop"

try {
    # Git cloneを実行
    Write-Host "Cloning frontend template..." -ForegroundColor Yellow
    # git clone https://github.com/versu/frontend-spa-template.git $clientAppPath
    git clone https://github.com/versu/frontend-spa-template.git src/TemplateCompany.TemplateProject.Web/ClientApp
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Frontend template setup completed successfully!" -ForegroundColor Green
    } else {
        throw "Git clone failed with exit code $LASTEXITCODE"
    }
}
catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
