@echo off
setlocal
cd /d "%~dp0"
echo [1/4] Python deps...
python -m pip install pyyaml
echo.
echo [2/4] Generate tests...
python generator/gen_tests.py --config config.yaml
echo.
echo [3/4] Module tests...
dotnet test tests/Module.Tests
echo.
echo [4/4] Integration tests...
dotnet test IntegrationTests
echo.
echo GUI (manual): dotnet run --project CurrencyGUI
pause
