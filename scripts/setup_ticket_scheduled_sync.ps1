# Setup scheduled task: Sync tickets every sprint (3 weeks)
# Run once with Admin privileges

$TaskName = "QA_Hub_Sync_Tickets"

$Action  = New-ScheduledTaskAction -Execute "PowerShell.exe" `
    -Argument "-ExecutionPolicy Bypass -File E:\Ericsson_QA_Hub_AI\scripts\run_ticket_sync.ps1"

# Trigger: start 7/7/2026 (next sprint), repeat every 21 days
$StartTime = Get-Date "2026-07-07 10:45:00"
$Trigger   = New-ScheduledTaskTrigger -Once -At $StartTime `
    -RepetitionInterval (New-TimeSpan -Days 21)

Register-ScheduledTask -TaskName $TaskName -Action $Action -Trigger $Trigger `
    -Description "Sync Ericsson tickets from Azure DevOps every sprint (3 weeks)" -Force

Write-Host "[DONE] Scheduled task created: $TaskName" -ForegroundColor Green
Write-Host "Next run: 7/7/2026 10:45, then every 21 days" -ForegroundColor Cyan
