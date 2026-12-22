# Конвертер валют (вариант 7)

Нужны: .NET 8 SDK, Git, Python 3 с пакетом pyyaml. GUI запускается только в Windows.

1. `pip install pyyaml` и `python generator/gen_tests.py`
2. `dotnet test tests/Module.Tests` — ожидается 33 из 33.
3. `dotnet test IntegrationTests` — ожидается 15 из 18 (дефекты Gen2 и Gen3 намеренные).
4. `dotnet run --project CurrencyGUI`
5. Создайте пустой репозиторий на GitHub, затем:
   `git init -b main && git add . && git commit -m "Initial commit" && git remote add origin <URL>`
   `sh scripts/make_branches.sh` (в Windows: Git Bash)
6. GitHub -> Actions -> Comparative Test Report -> Run workflow.
   Задачи AI-v2, AI-v3 и интеграционные тесты будут красными: так и задумано.

Перед сдачей: замените реализации на код от разных ИИ, если это требуется,
заполните поля в квадратных скобках в reports/ и вставьте свои скриншоты.
