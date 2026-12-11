# SwiftLite - start the 4 APIs without opening Visual Studio Code.
# Prerequisites: .NET SDK installed; SQL Server, MongoDB, PostgreSQL and RabbitMQ already running.

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot

$services = @(
    @{ Name = 'Matching & Pricing'; Port = 5005; Project = 'src/MatchingPricingService/SwiftLite.MatchingPricing.Api/SwiftLite.MatchingPricing.Api.csproj' },
    @{ Name = 'Trip Service';       Port = 5008; Project = 'src/TripService/SwiftLite.TripService.Api/SwiftLite.TripService.Api.csproj' },
    @{ Name = 'Payment Service';    Port = 5099; Project = 'src/PaymentService/SwiftLite.Payment.Api/SwiftLite.Payment.Api.csproj' },
    @{ Name = 'API Gateway';        Port = 5114; Project = 'src/ApiGateway/SwiftLite.ApiGateway/SwiftLite.ApiGateway.csproj' }
)

Write-Host '=====================================' -ForegroundColor Cyan
Write-Host '       STARTING SWIFTLITE APIs       ' -ForegroundColor Cyan
Write-Host '=====================================' -ForegroundColor Cyan

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Host 'Khong tim thay .NET SDK. Hay cai .NET 10 SDK truoc.' -ForegroundColor Red
    Read-Host 'Nhan Enter de thoat'
    exit 1
}

foreach ($service in $services) {
    $projectPath = Join-Path $root $service.Project
    if (-not (Test-Path $projectPath)) {
        Write-Host "Khong tim thay project: $projectPath" -ForegroundColor Red
        Read-Host 'Nhan Enter de thoat'
        exit 1
    }

    $listener = Get-NetTCPConnection -LocalPort $service.Port -State Listen -ErrorAction SilentlyContinue
    if ($listener) {
        Write-Host "Port $($service.Port) dang duoc su dung. Bo qua $($service.Name)." -ForegroundColor Yellow
        continue
    }

    $command = "`$env:ASPNETCORE_ENVIRONMENT='Development'; `$env:ASPNETCORE_URLS='http://localhost:$($service.Port)'; Set-Location '$root'; dotnet run --no-launch-profile --project '$projectPath'"
    Start-Process -FilePath 'powershell.exe' -WorkingDirectory $root -ArgumentList @(
        '-NoExit', '-ExecutionPolicy', 'Bypass', '-Command', $command
    ) | Out-Null

    Write-Host "Da khoi dong $($service.Name) tren port $($service.Port)" -ForegroundColor Green
    Start-Sleep -Seconds 2
}

Write-Host ''
Write-Host 'Dang cho cac API san sang (toi da 60 giay)...' -ForegroundColor Cyan
foreach ($service in $services) {
    $ready = $false
    for ($i = 0; $i -lt 60; $i++) {
        $client = $null
        try {
            $client = [System.Net.Sockets.TcpClient]::new()
            $task = $client.ConnectAsync('localhost', [int]$service.Port)
            if ($task.Wait(500) -and $client.Connected) { $ready = $true; break }
        } catch {
        } finally {
            if ($client) { $client.Dispose() }
        }
        Start-Sleep -Seconds 1
    }

    if ($ready) {
        Write-Host "$($service.Name): READY - http://localhost:$($service.Port)" -ForegroundColor Green
    } else {
        Write-Host "$($service.Name): chua san sang. Kiem tra cua so PowerShell cua service." -ForegroundColor Yellow
    }
}

Write-Host ''
Write-Host 'Dang mo Swagger tren trinh duyet...' -ForegroundColor Cyan
Start-Process 'http://localhost:5008/swagger'
Start-Process 'http://localhost:5005/swagger'
Start-Process 'http://localhost:5099/swagger'

Write-Host ''
Write-Host 'Da hoan tat. Cac cua so PowerShell cua 4 API phai duoc giu mo.' -ForegroundColor Green
Write-Host 'Tat ca API se dung khi dong cac cua so PowerShell tuong ung.' -ForegroundColor Yellow
Read-Host 'Nhan Enter de dong cua so nay'
