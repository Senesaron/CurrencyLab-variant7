CurrencyLab, вариант 7 — выполнено и проверено на этом ПК
=========================================================
.NET SDK: 8.0.428 (установлен пользовательски в %LOCALAPPDATA%\Microsoft\dotnet)
Python: PyYAML установлен
Генератор: python generator/gen_tests.py --config config.yaml -> 14 [TestCase]
Module.Tests: dotnet test -> 33/33 Pass (TRX: tests/Module.Tests/TestResults/results.trx)
IntegrationTests: dotnet test -> 15/18 Pass, 3 Fail (ожидаемые дефекты Gen2/Gen3)
  (TRX: IntegrationTests/TestResults/results.trx)
CurrencyGUI: запущен на Windows 10, сценарии S1–S5 пройдены, M1/M2 пройдены
Скриншоты: screenshots/ (S0_main.png, S1_result.png, S1_cleared.png,
  S2_error.png, S3_rate.png, S4_comma.png, S5_history100.png,
  M1_double.png, M2_tab_enter.png, dotnet_test_module.png, dotnet_test_integration.png)
Отчёты: reports/ПР5..ПР8_*.odt (в стиле МИВлГУ) и reports/LR*.docx,
  с реальными результатами и вставленными скриншотами.
ЛР4/CI: пропущена по запросу пользователя.
