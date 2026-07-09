# Setup scheduled task: Pull code every sprint (3 weeks)

$TaskName = "QA_Hub_Sync_Code"
$VenvPython = "E:\Ericsson_QA_Hub_AI\venv\Scripts\python.exe"

# Action: Run sync script
$Action = New-ScheduledTaskAction -Execute "PowerShell.exe" -Argument "-ExecutionPolicy Bypass -File E:\Ericsson_QA_Hub_AI\scripts\run_code_sync.ps1"

# Trigger: 16/6/2026 10:45 (GMT+7), repeat every 21 days
$StartTime = Get-Date "2026-06-16 10:45:00"
$Trigger = New-ScheduledTaskTrigger -Once -At $StartTime -RepetitionInterval (New-TimeSpan -Days 21)

# Register task
Register-ScheduledTask -TaskName $TaskName -Action $Action -Trigger $Trigger -Description "Sync Ericsson code from Azure DevOps every sprint (3 weeks)" -Force

Write-Host "[DONE] Scheduled task created: $TaskName" -ForegroundColor Green
Write-Host "Next run: 16/6/2026 10:45 (GMT+7), then every 21 days" -ForegroundColor Cyan
