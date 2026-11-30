# C# uni

[![CI](https://github.com/DimaDrukovskii/csharp-uni/actions/workflows/ci.yml/badge.svg)](https://github.com/DimaDrukovskii/csharp-uni/actions/workflows/ci.yml)

Учебные задания по C# (.NET 8), выполненные в рамках университетского курса.

> **Это учебный проект, а не production.** Код писался для сдачи лабораторных и
> отработки языка: консольный интерфейс, никакого сети, БД и GUI. Часть решений
> сознательно упрощена — это отражено в разделе «Ограничения».

## Что внутри

| Проект | Задание | Темы |
|---|---|---|
| [`src/ColorPaletteAnalyzer`](src/ColorPaletteAnalyzer) | **ColorPaletteAnalyzer** — поиск названий цветов в тексте и визуализация палитры в PNG | regex, LINQ (`GroupBy`/`ToDictionary`), `record`, морфологическая эвристика по суффиксам, `System.Drawing` |
| [`src/TextTask`](src/TextTask) | **TextTask** — обработка текста: сортировки, фильтрация, стоп-слова, XML, конкорданс | иерархия классов и полиморфизм, `XmlSerializer`, regex-парсер, `HashSet`/`SortedSet`/`SortedDictionary`, меню и валидация ввода |
| [`src/Task3`](src/Task3) | **Task3 — дневник питания (FoodDiary)** — калории и БЖУ, каталог продуктов с категориями в XML | предметная модель, сервисы, XML-хранилище, тесты, консольный запуск |

Третье задание — дневник питания. В VS Code его основной файл находится в
[`src/Task3/Program.cs`](src/Task3/Program.cs), а запускной проект называется
`Task3`.

### Проект 1 — ColorPaletteAnalyzer

Читает текстовый файл, находит упоминания цветов и рисует по ним палитру:
чем чаще цвет встречается, тем больше клеток он получает.

- 53 названия в `ColorMap` (`crimson`, `navy`, `ivory`, `golden`, …);
- поиск идёт не по точному слову, а по корню + белому списку суффиксов:
  `red` → `reds`, `redden`, `reddened`, `redding`, `reddish`, `redness`, `redly`;
- палитра — сетка 30×30 из 900 клеток, клетки перемешиваются, размер по частоте;
- результат — PNG. Данные для демонстрации лежат рядом: «Тихий Дон»
  (`quiet_don.txt`) и автобиография Франклина (`franklin_autobiography.txt`).

### Проект 2 — TextTask (лабораторная 3)

Консольное меню из 9 пунктов; модель ничего не печатает, весь `Console` — в `Program`.

| Пункт | Действие | Что тренирует |
|---|---|---|
| 1 | Загрузить текст из файла | `Token`/`Word`/`Punctuation`, `Sentence`, `Text` |
| 2 | Предложения по числу слов | `OrderBy` по вычисляемому ключу |
| 3 | Предложения по длине в символах | переопределённый `ToString()` как источник длины |
| 4 | Слова заданной длины в вопросительных предложениях | `Where`/`SelectMany`/`Distinct` |
| 5 | Удалить слова заданной длины на согласную | предикат + `RemoveAll`, чистка опустевших предложений |
| 6 | Заменить слова заданной длины в предложении | индексная операция, `bool` вместо исключения |
| 7 | Удалить стоп-слова | `HashSet` для O(1) |
| 8 | Экспорт в XML | `XmlSerializer`, `[XmlIgnore]` на вычисляемых свойствах |
| 9 | Конкорданс: слово → вхождения и номера строк | `Dictionary` + `SortedSet<int>` + бинарный поиск по смещениям строк |

## Структура

```
.
├── CSharpUni.sln                     решение на 9 проектов
├── .editorconfig                     форматирование (UTF-8, LF, 4 пробела)
├── .vscode/                          build / test / clean + три launch-профиля
├── .github/workflows/ci.yml          CI: restore → build → test на каждый push
│
├── src/
│   ├── ColorPaletteAnalyzer/         Лабораторная 1
│   │   ├── ColorPaletteAnalyzer.csproj
│   │   ├── Program.cs                ввод-вывод и печать статистики
│   │   ├── ColorMap.cs               53 корня → цвет
│   │   ├── ColorMention.cs           record: что нашли, где, чем
│   │   ├── TextAnalyzer.cs           корень + допустимый суффикс
│   │   ├── PaletteLayout.cs          раскладка сетки (чистая арифметика)
│   │   ├── ColorPaletteGenerator.cs  отрисовка PNG (единственный GDI+)
│   │   ├── quiet_don.txt, franklin_autobiography.txt     входные данные
│   │   └── quiet_don_palette.png, franklin_palette.png   результаты
│   │
│   ├── TextTask/                     Проект 2 — лабораторная 3
│   │   ├── TextTask.csproj
│   │   ├── Program.cs                меню, единственное место с Console
│   │   ├── Models.cs                 Token → Word / Punctuation, Sentence, Text
│   │   ├── TextParser.cs             regex-парсер + номера строк
│   │   ├── TextIO.cs                 StopWords.Load, XmlExporter.Save
│   │   ├── stopwords_en.txt          571 английское стоп-слово
│   │   └── monte_cristo.txt          входные данные, 2.8 МБ
│
│   └── Task3/                        Проект 3 — дневник питания
│       ├── Task3.csproj, Program.cs   запуск приложения
│       ├── Task3.sln                  решение проекта
│       ├── Domain/                    продукты, приёмы пищи, суточная норма
│       ├── DataAccess/                чтение каталога из XML
│       ├── Services/                  сценарии дневника
│       ├── data/catalog.xml           категории и продукты
│       └── tests/FoodDiary.Tests/     тесты проекта
│
└── tests/
    ├── TextTask.Tests/               41 тест
    └── ColorPaletteAnalyzer.Tests/   27 тестов
```

Слои в `TextTask`: `Program` (ввод-вывод) → `Text`/`Sentence` (домен) →
`TextParser` (строка в модель) → `TextIO` (стоп-слова и XML). Зависимости идут
только вниз: модель не знает ни про консоль, ни про файлы.

Граница в `ColorPaletteAnalyzer` проведена по GDI+: `PaletteLayout` считает
раскладку без рисования (и потому тестируется на любой ОС), а `ColorPaletteGenerator`
— единственное место, где используется `System.Drawing`.

## Как запустить

Нужен **.NET 8 SDK**. Проекты собираются отдельно или все сразу через решение.

```bash
dotnet build CSharpUni.sln

# Лабораторная 1 (по умолчанию quiet_don.txt → quiet_don_palette.png)
cd src/ColorPaletteAnalyzer
dotnet run
dotnet run -- franklin_autobiography.txt franklin_palette.png

# Лабораторная 3 (файлы ищутся относительно текущей папки)
cd src/TextTask
dotnet run

# Третье задание — дневник питания
cd src/Task3
dotnet run
```

На macOS `System.Drawing` работает через libgdiplus: `brew install mono-libgdiplus`.
Проект сам копирует библиотеку из `/opt/homebrew/lib` в выходную папку.

## Как посмотреть тесты

**На GitHub.** Вкладка [Actions](https://github.com/DimaDrukovskii/csharp-uni/actions/workflows/ci.yml)
— это прогон CI на каждый push в `main`. Внутри прогона шаг **Test** показывает
каждый тест построчно; зелёный бейдж в шапке README — его статус.

**Из терминала:**

```bash
dotnet test                     # из корня решения, все проекты
dotnet test tests/TextTask.Tests
dotnet test --filter "FullyQualifiedName~Concordance"
dotnet test --logger "console;verbosity=normal"   # подробно, с именами тестов
```

**В VS Code.** После установки расширения **C# Dev Kit** слева появляется панель
Testing (колба): все тесты видны деревом, запускаются по одному, с отладкой и
точкой останова. Горячая клавиша `Ctrl+Shift+P` → `Test: Run All Tests`.
Или `Cmd+Shift+B` для сборки и задача **test** из `.vscode/tasks.json`.

FoodDiary-тесты лежат в `src/Task3/tests/FoodDiary.Tests` и входят в корневое
решение `CSharpUni.sln`.

**Итого 68 тестов** для первых двух заданий: 41 на `TextTask` (парсер, модель,
конкорданс, XML, стоп-слова) и 27 на `ColorPaletteAnalyzer` (поиск корней с
суффиксами, раскладка палитры). У третьего задания отдельный набор тестов.

## Ограничения прототипа

- `System.Drawing.Common` официально поддерживается только на Windows: здесь
  версия 6.0.0 + `EnableUnixSupport`, предупреждения `CA1416` осознанно заглушены
  в csproj. Кроссплатформенность держится на libgdiplus;
- парсер предложений делит по `.` и потому ломается на сокращениях (`e.g.`, `Dr.`);
- апостроф и дефис внутри слова поддерживаются (`don't`, `well-known`), но
  пунктуация внутри — нет;
- `Sentence.WordCount` и `Sentence.Length` вычисляются на каждом обращении;
  сортировки это учитывают (ключ считается один раз), но другие вызовы — нет;
- замена слова на подстроку (пункт 6) может дать пустой `Word` — модель это
  переживает, но выглядит странно;
- в `TextAnalyzer` поиск линейный по 53 корням на каждое слово, без префиксного дерева;
- консольное меню без юнит-тестов на сам `Program`: тестами покрыта модель,
  ввод-вывод проверяется вручную.

## Зачем этот репозиторий

Чтобы видеть прогресс. `ColorPaletteAnalyzer` — это ещё «один файл, всё в `Main`
и рядом с ним». `TextTask` — уже попытка разделить домен, разбор и интерфейс,
ввести иерархию токенов, осознанно выбрать коллекции по сложности и объяснить
в комментариях, почему сделано именно так. Разница между этими двумя папками —
самое интересное, что здесь есть.
