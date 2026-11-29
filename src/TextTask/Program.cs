namespace TextTask;

// UI — единственное место с Console. Модели ничего не печатают.
public static class Program
{
    // Файлы стоп-слов. Если назовёшь иначе — поправь здесь, больше нигде.
    private static readonly string[] StopWordFiles = { "stopwords_en.txt" };

    public static void Main()
    {
        // Почему local, а не static field? Компилятор отслеживает null для локальных переменных точнее.
        // После проверки "text is null" ниже он знает, что дальше text не null.
        Text? text = null;
        bool running = true;

        while (running)
        {
            PrintMenu();
            int choice = ReadInt("Выбор: ");

            // Пункты 2–9 требуют загруженного текста. Проверка до switch,
            // а не в каждом пункте отдельно: одно место, без дублирования.
            if (choice is > 1 and <= 9 && text is null)
            {
                Console.WriteLine("Сначала загрузите текст (пункт 1).");
                continue;
            }

            switch (choice)
            {
                case 1:
                    text = LoadText() ?? text;
                    break;
                case 2:
                    PrintSentences(text!.OrderByWordCount());
                    break;
                case 3:
                    PrintSentences(text!.OrderByLength());
                    break;
                case 4:
                    FindWordsInQuestions(text!);
                    break;
                case 5:
                    RemoveWordsStartingWithConsonant(text!);
                    break;
                case 6:
                    ReplaceWords(text!);
                    break;
                case 7:
                    RemoveStopWords(text!);
                    break;
                case 8:
                    ExportXml(text!);
                    break;
                case 9:
                    PrintConcordance(text!);
                    break;
                case 0:
                    running = false;
                    break;
                default:
                    Console.WriteLine("Такого пункта нет.");
                    break;
            }
        }

        Console.WriteLine("Выход.");
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== МЕНЮ ===");
        Console.WriteLine("1. Загрузить текст из файла");
        Console.WriteLine("2. Предложения по количеству слов");
        Console.WriteLine("3. Предложения по длине");
        Console.WriteLine("4. Слова заданной длины в вопросительных предложениях");
        Console.WriteLine("5. Удалить слова заданной длины на согласную");
        Console.WriteLine("6. Заменить слова заданной длины в предложении");
        Console.WriteLine("7. Удалить стоп-слова");
        Console.WriteLine("8. Экспорт в XML");
        Console.WriteLine("9. Построить конкорданс");
        Console.WriteLine("0. Выход");
    }

    // LBYL: проверяем ввод до использования.
    // В C# нет hasNextInt(), аналог — int.TryParse.
    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
            {
                Environment.Exit(0);
            }
            if (int.TryParse(input, out int value))
            {
                return value;
            }
            Console.WriteLine("Ошибка: нужно целое число.");
        }
    }

    // Возвращает null, если файл не найден. Тогда старый текст не трогаем (см. "?? text" в Main).
    private static Text? LoadText()
    {
        Console.Write("Путь к файлу с текстом: ");
        string path = Console.ReadLine() ?? string.Empty;

        if (!File.Exists(path))
        {
            Console.WriteLine("Файл не найден.");
            return null;
        }

        Text text = TextParser.Parse(File.ReadAllText(path));
        Console.WriteLine($"Загружено предложений: {text.Sentences.Count}");
        return text;
    }

    // Почему метод принимает IEnumerable, а не Text?
    // Печатать можно любую последовательность предложений, это не привязано к классу Text.
    private static void PrintSentences(IEnumerable<Sentence> sentences)
    {
        foreach (Sentence sentence in sentences)
        {
            Console.WriteLine($"[слов: {sentence.WordCount}, символов: {sentence.Length}] {sentence}");
        }
    }

    private static void FindWordsInQuestions(Text text)
    {
        int length = ReadInt("Длина слова: ");
        List<string> words = text.FindWordsInQuestions(length).ToList();

        if (words.Count == 0)
        {
            Console.WriteLine("Таких слов в вопросительных предложениях нет.");
            return;
        }
        Console.WriteLine(string.Join(", ", words));
    }

    private static void RemoveWordsStartingWithConsonant(Text text)
    {
    int length = ReadInt("Длина слова: ");
    text.RemoveWordsStartingWithConsonant(length);
    PrintRemaining(text);
    }

    private static void ReplaceWords(Text text)
    {
        // Номер для пользователя с 1, внутри с 0. Перевод делаем здесь, в одном месте.
        int number = ReadInt("Номер предложения (см. пункт 2 или 3): ");
        int length = ReadInt("Длина заменяемых слов: ");

        Console.Write("Подстрока для замены: ");
        string replacement = Console.ReadLine() ?? string.Empty;

        if (!text.ReplaceWords(number - 1, length, replacement))
        {
            Console.WriteLine("Предложения с таким номером нет.");
            return;
        }
        Console.WriteLine("Готово.");
    }

private static void RemoveStopWords(Text text)
{
    // Проверяем файлы до загрузки. Иначе File.ReadAllText упадёт с исключением.
    string? missing = StopWordFiles.FirstOrDefault(f => !File.Exists(f));
    if (missing is not null)
    {
        Console.WriteLine($"Не найден файл стоп-слов: {missing}");
        return;
    }

    text.RemoveStopWords(StopWords.Load(StopWordFiles));
    PrintRemaining(text);
}

private static void PrintRemaining(Text text) =>
    Console.WriteLine($"Готово. Осталось предложений: {text.Sentences.Count}");

    private static void ExportXml(Text text)
    {
        Console.Write("Имя XML-файла (Enter = text.xml): ");
        string input = Console.ReadLine() ?? string.Empty;
        string path = string.IsNullOrWhiteSpace(input) ? "text.xml" : input;

        XmlExporter.Save(text, path);
        Console.WriteLine($"Сохранено: {Path.GetFullPath(path)}");
    }

    // Task 7 (Assignment 4). Печатаем слово, число вхождений и номера строк через пробел,
    // как в примере из задания ("piper....4: 1 2 3"). Порядок уже задан моделью (алфавитный).
    private static void PrintConcordance(Text text)
    {
        SortedDictionary<string, ConcordanceEntry> concordance = text.BuildConcordance();

        foreach ((string word, ConcordanceEntry entry) in concordance)
        {
            string lines = string.Join(" ", entry.Lines);
            Console.WriteLine($"{word,-15}{entry.Count}: {lines}");
        }
    }
}