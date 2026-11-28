// Copyright © 2026 Козыро Ярослав Дмитриевич, Захарик Тимур Александрович. Все права защищены, подробности в LICENSE.

using PVZ.Core;

namespace PVZ.Catalog;

/// <summary>
/// Интерактивные сборники по информатике (классы 6–11): задачи с кодом и тестами (Python / PascalABC.NET),
/// выбор ответа, сопоставление, короткий ответ и пропуски.
/// </summary>
public static class InformaticsInteractiveCollections
{
    public static IReadOnlyList<TaskbookCollectionSeed> Build() => new List<TaskbookCollectionSeed>
    {
        // 6 класс
        new(6, "informatics-06-devices-matching.pvz", "Устройства и форматы файлов (тест и пары)", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Соотнесите расширение файла с типом данных, которые он хранит.",
                new[]
                {
                    new MatchPairSeed(".txt", "обычный текст", 15),
                    new MatchPairSeed(".png", "растровое изображение", 15),
                    new MatchPairSeed(".mp3", "звуковая запись", 15),
                    new MatchPairSeed(".zip", "сжатый архив", 15),
                }),
            new ChoiceCatalogTask(
                "Выберите устройства вывода информации.",
                new[]
                {
                    new ChoiceOptionSeed("Монитор", true, 15),
                    new ChoiceOptionSeed("Сканер", false, 15),
                    new ChoiceOptionSeed("Принтер", true, 15),
                    new ChoiceOptionSeed("Микрофон", false, 15),
                    new ChoiceOptionSeed("Наушники", true, 15),
                }),
            new ShortAnswerCatalogTask(
                "Сколько байт в 1 Килобайте (1 КиБ)?",
                "1024",
                Points: 25),
        }),

        // 7 класс
        new(7, "informatics-07-systems-practice.pvz", "Системы счисления и блок-схемы", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Соотнесите десятичное число с его двоичной записью.",
                new[]
                {
                    new MatchPairSeed("5", "101", 15),
                    new MatchPairSeed("9", "1001", 15),
                    new MatchPairSeed("12", "1100", 15),
                    new MatchPairSeed("15", "1111", 15),
                }),
            new ChoiceCatalogTask(
                "Отметьте верные утверждения о свойствах алгоритма и блок-схемах.",
                new[]
                {
                    new ChoiceOptionSeed("Блок проверки условия изображается ромбом.", true, 15),
                    new ChoiceOptionSeed("Начало и конец алгоритма изображаются прямоугольником.", false, 15),
                    new ChoiceOptionSeed("Дискретность означает разбиение алгоритма на отдельные шаги.", true, 15),
                    new ChoiceOptionSeed("Исполнитель может выполнять любые команды без ограничений.", false, 15),
                }),
            new ShortAnswerCatalogTask(
                "Переведите двоичное число 10110 в десятичную систему счисления.",
                "22",
                Points: 25),
        }),

        // 8 класс — программирование (линейные алгоритмы)
        new(8, "informatics-08-linear-code.pvz", "Линейные алгоритмы (код и тесты)", new CatalogTaskSeed[]
        {
            new CodeTestsCatalogTask(
                "На вход подаются два целых числа a и b (по одному в строке). Выведите их сумму (a + b) и разность (a - b) через пробел.",
                new[]
                {
                    new TestCaseSeed("7\n3", "10 4", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("10\n15", "25 -5", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("-4\n6", "2 -10", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("0\n0", "0 0", ShowToStudent: false, Points: 25),
                }),
            new CodeTestsCatalogTask(
                "Дано целое неотрицательное число n. Выведите его последнюю цифру.",
                new[]
                {
                    new TestCaseSeed("123", "3", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("40", "0", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("9", "9", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("2026", "6", ShowToStudent: false, Points: 25),
                }),
            new ShortAnswerCatalogTask(
                "Чему равен результат целочисленного деления 17 на 5 (17 // 5 в Python или 17 div 5 в Pascal)?",
                "3",
                Points: 25),
        }),

        // 8 класс — ветвления (код и тесты)
        new(8, "informatics-08-branching-code.pvz", "Условный оператор (код и тесты)", new CatalogTaskSeed[]
        {
            new CodeTestsCatalogTask(
                "Дано целое число n. Выведите EVEN, если число чётное, и ODD, если число нечётное.",
                new[]
                {
                    new TestCaseSeed("8", "EVEN", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("15", "ODD", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("0", "EVEN", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("-3", "ODD", ShowToStudent: false, Points: 25),
                }),
            new CodeTestsCatalogTask(
                "На вход подаются два целых числа (по одному в строке). Выведите большее из них.",
                new[]
                {
                    new TestCaseSeed("4\n9", "9", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("12\n-5", "12", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("7\n7", "7", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("-10\n-3", "-3", ShowToStudent: false, Points: 25),
                }),
            new ChoiceCatalogTask(
                "Какие логические выражения истинны при x = 6?",
                new[]
                {
                    new ChoiceOptionSeed("x > 0 и x < 10", true, 15),
                    new ChoiceOptionSeed("x % 2 == 0 (остаток от деления на 2 равен 0)", true, 15),
                    new ChoiceOptionSeed("x < 5 или x > 10", false, 15),
                    new ChoiceOptionSeed("не (x == 6)", false, 15),
                }),
        }),

        // 9 класс — циклы (код и тесты)
        new(9, "informatics-09-loops-code.pvz", "Циклы в программировании (код и тесты)", new CatalogTaskSeed[]
        {
            new CodeTestsCatalogTask(
                "Дано натуральное число N. Выведите сумму всех целых чисел от 1 до N включительно.",
                new[]
                {
                    new TestCaseSeed("5", "15", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("1", "1", ShowToStudent: false, Points: 20),
                    new TestCaseSeed("10", "55", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("100", "5050", ShowToStudent: false, Points: 25),
                }),
            new CodeTestsCatalogTask(
                "На первой строке дано число N, затем N целых чисел (каждое в новой строке). Выведите количество чётных чисел среди них.",
                new[]
                {
                    new TestCaseSeed("4\n1\n2\n3\n4", "2", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("3\n5\n7\n9", "0", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("5\n0\n-2\n8\n3\n10", "4", ShowToStudent: false, Points: 25),
                }),
            new ShortAnswerCatalogTask(
                "Сколько раз выполнится тело цикла, перебирающего целые числа от 2 до 6 включительно?",
                "5",
                Points: 25),
        }),

        // 9 класс — алгебра логики
        new(9, "informatics-09-logic-quiz.pvz", "Алгебра логики: законы и таблицы истинности", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Соотнесите логическую операцию с её названием.",
                new[]
                {
                    new MatchPairSeed("A ∧ B (И)", "конъюнкция", 15),
                    new MatchPairSeed("A ∨ B (ИЛИ)", "дизъюнкция", 15),
                    new MatchPairSeed("¬A (НЕ)", "инверсия", 15),
                    new MatchPairSeed("A → B", "импликация", 15),
                }),
            new ChoiceCatalogTask(
                "При каких значениях X истинно выражение: (X > 5) И НЕ (X > 10)?",
                new[]
                {
                    new ChoiceOptionSeed("X = 6", true, 15),
                    new ChoiceOptionSeed("X = 10", true, 15),
                    new ChoiceOptionSeed("X = 5", false, 15),
                    new ChoiceOptionSeed("X = 11", false, 15),
                }),
            new ShortAnswerCatalogTask(
                "Чему равно значение выражения (1 ИЛИ 0) И (НЕ 0)? Ответьте 0 или 1.",
                "1",
                Points: 25),
        }),

        // 10 класс — строки и массивы (код и тесты)
        new(10, "informatics-10-arrays-strings-code.pvz", "Строки и последовательности (код и тесты)", new CatalogTaskSeed[]
        {
            new CodeTestsCatalogTask(
                "На первой строке дано натуральное число N, затем N целых чисел (по одному в строке). Выведите наибольшее из них.",
                new[]
                {
                    new TestCaseSeed("4\n3\n9\n2\n7", "9", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("3\n-10\n-3\n-20", "-3", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("1\n42", "42", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("5\n5\n5\n5\n5\n5", "5", ShowToStudent: false, Points: 25),
                }),
            new CodeTestsCatalogTask(
                "Дана непустая строка из строчных латинских букв. Выведите количество гласных букв (a, e, i, o, u) в этой строке.",
                new[]
                {
                    new TestCaseSeed("informatics", "4", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("sky", "0", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("education", "5", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("hello", "2", ShowToStudent: false, Points: 25),
                }),
            new ChoiceCatalogTask(
                "Отметьте верные утверждения о массивах и строках.",
                new[]
                {
                    new ChoiceOptionSeed("В Python индексация элементов списка и строки начинается с 0.", true, 15),
                    new ChoiceOptionSeed("Поиск элемента перебором в неотсортированном массиве имеет сложность O(N).", true, 15),
                    new ChoiceOptionSeed("Строки в Python можно изменять по индексу напрямую (s[0] = 'a').", false, 15),
                    new ChoiceOptionSeed("Бинарный поиск применим к любому неотсортированному массиву.", false, 15),
                }),
        }),

        // 10 класс — сети
        new(10, "informatics-10-protocols-matching.pvz", "Компьютерные сети и протоколы", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Соотнесите сетевой протокол с его основным назначением.",
                new[]
                {
                    new MatchPairSeed("HTTPS", "защищённая передача веб-страниц", 15),
                    new MatchPairSeed("DNS", "преобразование доменных имён в IP-адреса", 15),
                    new MatchPairSeed("SMTP", "отправка электронной почты", 15),
                    new MatchPairSeed("DHCP", "автоматическая выдача IP-адресов в сети", 15),
                }),
            new ChoiceCatalogTask(
                "Выберите корректные записи IPv4-адресов.",
                new[]
                {
                    new ChoiceOptionSeed("192.168.1.1", true, 15),
                    new ChoiceOptionSeed("10.0.0.255", true, 15),
                    new ChoiceOptionSeed("256.100.50.1", false, 15),
                    new ChoiceOptionSeed("172.16.0", false, 15),
                }),
            new ShortAnswerCatalogTask(
                "Сколько бит занимает один IPv4-адрес?",
                "32",
                Points: 25),
        }),

        // 11 класс — классические алгоритмы (код и тесты)
        new(11, "informatics-11-algorithms-code.pvz", "Классические алгоритмы (код и тесты)", new CatalogTaskSeed[]
        {
            new CodeTestsCatalogTask(
                "Даны два натуральных числа a и b (по одному в строке). Найдите и выведите их наибольший общий делитель (НОД).",
                new[]
                {
                    new TestCaseSeed("12\n18", "6", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("17\n5", "1", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("48\n36", "12", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("100\n25", "25", ShowToStudent: false, Points: 25),
                }),
            new CodeTestsCatalogTask(
                "Дано целое число N (N >= 1). Выведите YES, если число простое, и NO — если составное или равно 1.",
                new[]
                {
                    new TestCaseSeed("7", "YES", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("1", "NO", ShowToStudent: true, Points: 20),
                    new TestCaseSeed("12", "NO", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("2", "YES", ShowToStudent: false, Points: 25),
                    new TestCaseSeed("97", "YES", ShowToStudent: false, Points: 25),
                }),
            new MatchingCatalogTask(
                "Соотнесите алгоритм с его временной сложностью.",
                new[]
                {
                    new MatchPairSeed("Линейный поиск в массиве", "O(N)", 15),
                    new MatchPairSeed("Бинарный поиск в отсортированном массиве", "O(log N)", 15),
                    new MatchPairSeed("Сортировка пузырьком (в среднем и худшем)", "O(N²)", 15),
                    new MatchPairSeed("Обращение к элементу массива по индексу", "O(1)", 15),
                }),
        }),

        // 11 класс — базы данных и SQL
        new(11, "informatics-11-sql-quiz.pvz", "Реляционные базы данных и SQL", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Соотнесите ключевое слово SQL с его назначением.",
                new[]
                {
                    new MatchPairSeed("SELECT", "выбор столбцов результата", 15),
                    new MatchPairSeed("WHERE", "фильтрация строк по условию", 15),
                    new MatchPairSeed("ORDER BY", "сортировка результатов", 15),
                    new MatchPairSeed("JOIN", "объединение строк из нескольких таблиц", 15),
                }),
            new ChoiceCatalogTask(
                "Отметьте верные утверждения о реляционных базах данных.",
                new[]
                {
                    new ChoiceOptionSeed("Первичный ключ (PRIMARY KEY) однозначно определяет каждую запись таблицы.", true, 15),
                    new ChoiceOptionSeed("Внешний ключ (FOREIGN KEY) служит для связи таблиц между собой.", true, 15),
                    new ChoiceOptionSeed("В одной таблице может быть несколько столбцов с одинаковыми именами.", false, 15),
                    new ChoiceOptionSeed("Значение первичного ключа может повторяться в разных строках.", false, 15),
                }),
            new ShortAnswerCatalogTask(
                "Какое ключевое слово SQL используется для группировки строк перед агрегатными функциями (например, COUNT)?",
                "GROUP BY",
                Points: 25),
        }),
    };

    public static TaskbookDocument CreateDocument(TaskbookCollectionSeed seed, string teacherPassword) =>
        TaskbookCollectionBuilder.CreateDocument(TaskbookCatalogSubjects.Informatics, seed, teacherPassword);
}
