#!/bin/sh
# Запуск из корня репозитория после первого коммита в main (в Windows: Git Bash)
set -e
for n in 1 2 3; do
  git switch -c ai-version-$n main
  sed -i "s/GenCode1.CurrencyConverterGen1/GenCode$n.CurrencyConverterGen$n/" src/Module.Core/CurrencyConverter.cs
  git commit --allow-empty -am "AI version $n"
  git switch main
done
git push -u origin main ai-version-1 ai-version-2 ai-version-3
