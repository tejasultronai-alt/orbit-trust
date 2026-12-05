# Start the API server in background
$proc = Start-Process -FilePath "dotnet" -ArgumentList "run", "--urls", "http://localhost:8080" -WorkingDirectory "E:\Common Services\Orbit Trust\src\backend\src\Orbit.Trust.Api" -PassThru -WindowStyle Hidden

Write-Host "Started process: $($proc.Id)"
Start-Sleep -Seconds 5

# Test the health endpoint
try {
    $response = Invoke-RestMethod -Uri "http://localhost:8080/health" -Method Get -TimeoutSec 5
    Write-Host "Health check: $($response)"
} catch {
    Write-Host "Health check failed: $($_.Exception.Message)"
}

# Test token endpoint with old secret (should fail)
try {
    $response = Invoke-RestMethod -Uri "http://localhost:8080/connect/token" -Method Post -Body @{
        grant_type = "client_credentials"
        client_id = "orbit-insta-service"
        client_secret = "orbit-insta-secret"
    } -TimeoutSec 10
    Write-Host "Token endpoint (old secret): $($response | ConvertTo-Json)"
} catch {
    Write-Host "Token endpoint (old secret) failed: $($_.Exception.Message)"
}

# Stop the process
Stop-Process -Id $proc.Id -Force