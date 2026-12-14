@echo off
setlocal
cd /d %~dp0
if "%SEED_ADMIN_PASSWORD%"=="" set SEED_ADMIN_PASSWORD=ChangeMe-LocalDev-Only
echo Starting Global ERP Web...
dotnet --version >nul 2>&1 || (echo Install .NET 8 SDK from https://dotnet.microsoft.com/download/dotnet/8.0 & pause & exit /b 1)
dotnet restore
dotnet build
dotnet run --project src\GlobalErp.Web --urls http://127.0.0.1:5299
