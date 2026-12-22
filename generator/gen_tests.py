#!/usr/bin/env python3
"""Генератор параметризованных NUnit-тестов по YAML-спецификации (нужен pyyaml)."""
import argparse
import json
from pathlib import Path

import yaml


def literal(value):
    """Значение из YAML -> строковый литерал C# (или null)."""
    return "null" if value is None else json.dumps(str(value), ensure_ascii=False)


def parse(name):
    return f"decimal.Parse({name}, CultureInfo.InvariantCulture)"


def method_code(method):
    name, out = method["name"], []
    setrate = method["signature"].startswith("void SetRate")
    throws = "throws" in method["cases"][0]
    for case in method["cases"]:
        args = [literal(v) for v in case["inputs"]]
        if not throws:
            args.append(literal(case["expected"]))
        out.append(f'        [TestCase({", ".join(args)}, TestName = "{name}_{case["id"]}")]')
    params = "string code, string rate" if setrate else "string amount, string from, string to"
    if not throws:
        params += ", string expected"
    out.append(f"        // Требования: {', '.join(method['req'])}")
    out.append(f"        // Pre: {method['pre']}")
    out.append(f"        // Post: {method['post']}")
    out.append(f"        public void {name}({params})")
    out.append("        {")
    out.append("            // Arrange: новый объект создаётся в SetUp")
    call = f"_sut.SetRate(code, {parse('rate')})" if setrate else f"_sut.Convert({parse('amount')}, from, to)"
    if throws:
        out.append("            // Act + Assert")
        out.append(f"            Assert.Throws<ArgumentException>(() => {call});")
        out.append("            Assert.That(_sut.GetHistory().Length, Is.EqualTo(0));")
    else:
        out.append("            // Act")
        out.append(f"            var result = {call};")
        out.append("            // Assert")
        out.append(f"            Assert.That(result, Is.EqualTo({parse('expected')}));")
    out.append("        }")
    return "\n".join(out)


def render(spec, source):
    body = "\n\n".join(method_code(m) for m in spec["methods"])
    module = spec["module"]
    return f"""// AUTO-GENERATED. DO NOT EDIT. Source: {source}
using System;
using System.Globalization;
using NUnit.Framework;
using Lab.Implementations;

namespace Module.Tests
{{
    [TestFixture]
    public class {module}GeneratedTests
    {{
        private {module} _sut;

        [SetUp]
        public void SetUp() {{ _sut = new {module}(); }}

{body}
    }}
}}
"""


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--config", default="config.yaml")
    config = yaml.safe_load(Path(parser.parse_args().config).read_text(encoding="utf-8"))
    spec = yaml.safe_load(Path(config["spec_path"]).read_text(encoding="utf-8"))
    target = Path(config["output_dir"]) / f"{spec['module']}Tests.Generated.cs"
    target.write_text(render(spec, config["spec_path"]), encoding="utf-8")
    print(f"Сгенерировано тестов: {sum(len(m['cases']) for m in spec['methods'])} -> {target}")


if __name__ == "__main__":
    main()
