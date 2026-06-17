# Arranque limpio del host Blazor (mata 5049, rebuild, dotnet run).
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$hostProj = Join-Path $root "edificio_digital\edificio_digital.csproj"

Write-Host "Deteniendo procesos en puerto 5049..."
Get-NetTCPConnection -LocalPort 5049 -ErrorAction SilentlyContinue |
    Select-Object -ExpandProperty OwningProcess -Unique |
    ForEach-Object { if ($_ -gt 0) { Stop-Process -Id $_ -Force -ErrorAction SilentlyContinue } }

Write-Host "Compilando solucion..."
dotnet build $hostProj -v q
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "Iniciando en http://localhost:5049 ..."
Set-Location (Join-Path $root "edificio_digital")
dotnet run --launch-profile http
