# Run sync task (called by Task Scheduler)

$ProjectDir = "E:\Ericsson_QA_Hub_AI"
$LogFile = "$ProjectDir\data\sync_code.log"
Start-Transcript -Path $LogFile -Append
$GitExe = "C:\Program Files\Git\cmd\git.exe"
$PythonExe = "E:\Ericsson_QA_Hub_AI\venv\Scripts\python.exe"

# Load .env
Get-Content "$ProjectDir\.env" | ForEach-Object {
    if ($_ -match '^([^=]+)=(.+)$') {
        [Environment]::SetEnvironmentVariable($matches[1], $matches[2], 'Process')
    }
}

$REPO_URL = $env:AZURE_DEVOPS_REPO -replace "https://", "https://$($env:AZURE_DEVOPS_PAT)@"
$BRANCH = $env:AZURE_DEVOPS_BRANCH

# Sync code
$CodeDir = "$ProjectDir\data\1_code"
if (Test-Path "$CodeDir\.git") {
    cd $CodeDir
    $PullOutput = & $GitExe pull origin $BRANCH 2>&1
    Write-Host $PullOutput
    cd $ProjectDir
} else {
    & $GitExe clone --branch $BRANCH $REPO_URL $CodeDir
    $PullOutput = "cloned"
}

# Only ingest if there were actual changes
if ($PullOutput -match "Already up to date") {
    Write-Host "[SKIP] No new commits. Skipping ingestion."
} else {
    Write-Host "[RUN] New commits detected. Running incremental ingest..."
    & $PythonExe src\ingest_incremental.py
}

Stop-Transcript
