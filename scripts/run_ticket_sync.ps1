# Run ticket sync task (called by Task Scheduler)

$ProjectDir = "E:\Ericsson_QA_Hub_AI"
$LogFile    = "$ProjectDir\data\sync_tickets.log"
Start-Transcript -Path $LogFile -Append

$PythonExe = "E:\Ericsson_QA_Hub_AI\venv\Scripts\python.exe"

# Load .env
Get-Content "$ProjectDir\.env" | ForEach-Object {
    if ($_ -match '^([^=]+)=(.+)$') {
        [Environment]::SetEnvironmentVariable($matches[1], $matches[2], 'Process')
    }
}

cd $ProjectDir

Write-Host "[RUN] Syncing and embedding tickets for current sprint..."
& $PythonExe scripts\sync_and_embed_tickets.py

Stop-Transcript
