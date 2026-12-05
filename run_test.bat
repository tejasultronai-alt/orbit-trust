@echo off
cd /d "E:\Common Services\Orbit Trust\src\backend\src\Orbit.Trust.Api"
start "OrbitTrustAPI" /B dotnet run --urls "http://localhost:8080"
timeout /t 10
curl -s http://localhost:8080/health
echo.
curl -s -X POST http://localhost:8080/connect/token -d "grant_type=client_credentials&client_id=orbit-insta-service&client_secret=orbit-insta-secret"
echo.
taskkill /F /FI "WINDOWTITLE eq OrbitTrustAPI" /T