# Sync code from Azure DevOps to data/1_code/

# Load .env
Get-Content .env | ForEach-Object {
    if ($_ -match '^([^=]+)=(.+)$') {
        $key = $matches[1]
        $value = $matches[2]
        [Environment]::SetEnvironmentVariable($key, $value, 'Process')
    }
}

$REPO_URL = $env:AZURE_DEVOPS_REPO
$PAT = $env:AZURE_DEVOPS_PAT
$BRANCH = $env:AZURE_DEVOPS_BRANCH
$TARGET_DIR = ".\data\1_code"

# Inject PAT into URL
$REPO_URL = $REPO_URL -replace "https://", "https://${PAT}@"

Write-Host "=== Azure DevOps Code Sync ===" -ForegroundColor Cyan

if (Test-Path "$TARGET_DIR\.git") {
    Write-Host "[PULL] Updating existing repo..." -ForegroundColor Yellow
    cd $TARGET_DIR
    git pull origin $BRANCH
    cd ..\..
} else {
    Write-Host "[CLONE] First-time clone..." -ForegroundColor Green
    git clone --branch $BRANCH $REPO_URL $TARGET_DIR
}

# Clean up build artifacts
Write-Host "[CLEANUP] Removing bin/obj/node_modules..." -ForegroundColor Yellow
Get-ChildItem $TARGET_DIR -Recurse -Directory | Where-Object {
    $_.Name -in @('bin', 'obj', 'node_modules', '.vs', 'TestResults', 'coverage')
} | Remove-Item -Recurse -Force

Write-Host "[DONE] Code synced to $TARGET_DIR" -ForegroundColor Green
