# Run on a PC with .NET 8 SDK installed
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
python -m pip install pyyaml
python generator/gen_tests.py --config config.yaml
dotnet test tests/Module.Tests
dotnet test IntegrationTests
Write-Host "GUI: dotnet run --project CurrencyGUI"
