# deobf — деобфускация C# идентификаторов 6.1.4

Roslyn-инструмент, который заменяет обфусцированные имена (типы, методы, поля, свойства,
события, параметры, локальные) на структурные (`Method00001`, `Type00042`, …), сохраняя
overload/override/interface-группы, и обновляет ссылки в YAML/сценах и runtime-строках.

## Файлы

| Файл | Что это |
|---|---|
| `Program.cs` | сам инструмент (Roslyn): `apply` — переименование, `check` — контроль ошибок компиляции и остатков обф-токенов |
| `Deobf.csproj` | проект под .NET SDK (в репо добавлен через `git add -f`, т.к. `*.csproj` в `.gitignore`) |
| `gen_mapping.py` | генератор `mapping.tsv` из инвентаря идентификаторов |
| `mapping.tsv` | итоговая таблица: 35 224 строки (Method 12 420, Parameter 11 640, Field 5 475, Local 3 690, NamedType 1 090, Property 873, Event 28, RangeVariable 8) |
| `mapping.tsv.applied.tsv` | таблица, реально применённая к launch-копии (коммит `9e0e898b`, ветка `deobf/6.1.4-launch`) |

## Результат применения

787 файлов / 206 730 правок; YAML — 222 файла / 920 223 ключа (0 unmatched);
1412 переименованных `.cs` + `.cs.meta` (GUID не менялись). `check`: `compileErrors=0`,
`remainingObfTokenOccurrences=0`. Unity-прогон launch-харнессом: `errors=0` до `MainTutorial`.

Подробности и что осталось: память репозитория, `ход-деобф.md`.
