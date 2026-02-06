$host.ui.RawUI.WindowTitle = "CiviqueAI Launcher"

Write-Host "Starting CiviqueAI..." -ForegroundColor Cyan

# Check if LM Studio is running (optional check, just a warning)
$lmStudioPort = 1234
$tcpConnection = Test-NetConnection -ComputerName localhost -Port $lmStudioPort -InformationLevel Quiet
if (-not $tcpConnection) {
    Write-Host "WARNING: LM Studio does not seem to be running on port $lmStudioPort." -ForegroundColor Yellow
    Write-Host "Please ensure your Local LLM is running and acceptable to connections." -ForegroundColor Yellow
}

# Start Backend
Write-Host "Starting .NET Backend..." -ForegroundColor Green
Start-Process dotnet -ArgumentList "run --project CiviqueAI.API" -WorkingDirectory "$PSScriptRoot"

# Start Frontend
Write-Host "Starting React Frontend..." -ForegroundColor Green
Start-Process npm -ArgumentList "run dev" -WorkingDirectory "$PSScriptRoot\civique-ai-client"

Write-Host "Both services started! Frontend should be at http://localhost:5173" -ForegroundColor Cyan
