# این فایل رو با Run as Administrator اجرا کنید
# Right-click -> Run with PowerShell (as Administrator)

Write-Host "=== نصب .NET 9 ASP.NET Core Runtime ===" -ForegroundColor Cyan

# دانلود و نصب runtime
$url = "https://download.visualstudio.microsoft.com/download/pr/dotnet9-runtime/9.0.18/dotnet-runtime-9.0.18-win-x64.exe"
$aspnetUrl = "https://download.visualstudio.microsoft.com/download/pr/dotnet9-aspnet/9.0.18/dotnet-hosting-9.0.18-win.exe"

Write-Host "در حال دانلود ASP.NET Core 9.0.18..." -ForegroundColor Yellow
$aspnetFile = "$env:TEMP\dotnet-aspnetcore-9.exe"
Invoke-WebRequest -Uri $aspnetUrl -OutFile $aspnetFile -UseBasicParsing

Write-Host "در حال نصب..." -ForegroundColor Yellow
Start-Process -FilePath $aspnetFile -ArgumentList "/install","/quiet","/norestart" -Wait -NoNewWindow

Write-Host ""
Write-Host "=== نصب با موفقیت انجام شد ===" -ForegroundColor Green
Write-Host "حالا می‌تونید پروژه رو در Visual Studio اجرا کنید." -ForegroundColor Green
Write-Host ""

# بررسی نصب
$dotnetPath = "C:\Program Files\dotnet\dotnet.exe"
if (Test-Path $dotnetPath) {
    Write-Host "Runtime نصب شده:" -ForegroundColor Cyan
    & $dotnetPath --list-runtimes
} else {
    Write-Host "dotnet.exe پیدا نشد. لطفاً دوباره تلاش کنید." -ForegroundColor Red
}

Read-Host "برای بستن Enter بزنید"
