import sys
import xml.etree.ElementTree as ET
from pathlib import Path

NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
print("| Версия | Всего | Passed | Failed | Упавшие тесты |\n|---|---|---|---|---|")
for v in (1, 2, 3):
    path = Path(sys.argv[1]) / f"results-v{v}" / "results.trx"
    if not path.exists():
        print(f"| AI-v{v} | нет отчёта (ошибка сборки?) | | | |")
        continue
    root = ET.parse(path).getroot()
    c = root.find(".//t:Counters", NS).attrib
    failed = [r.get("testName") for r in root.findall(".//t:UnitTestResult", NS) if r.get("outcome") == "Failed"]
    names = ", ".join(failed).replace("|", "/") or "-"
    print(f"| AI-v{v} | {c['total']} | {c['passed']} | {c['failed']} | {names} |")
