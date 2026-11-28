// Copyright © 2026 Козыро Ярослав Дмитриевич, Захарик Тимур Александрович. Все права защищены, подробности в LICENSE.

using PVZ.Core;

namespace PVZ.Catalog;

/// <summary>
/// Интерактивные сборники по английскому языку (классы 2–11) с заданиями
/// на выбор ответа, соответствие, короткий ответ и пропуски.
/// </summary>
public static class EnglishInteractiveCollections
{
    public static IReadOnlyList<TaskbookCollectionSeed> Build() => new List<TaskbookCollectionSeed>
    {
        // 2 класс
        new(2, "english-02-animals-matching.pvz", "Животные: перевод и выбор", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Соотнесите английское слово с переводом.",
                new[]
                {
                    new MatchPairSeed("cat", "кот", 15),
                    new MatchPairSeed("dog", "собака", 15),
                    new MatchPairSeed("bird", "птица", 15),
                    new MatchPairSeed("fish", "рыба", 15),
                }),
            new ChoiceCatalogTask(
                "Отметьте слова, которые обозначают животных.",
                new[]
                {
                    new ChoiceOptionSeed("fox", true, 15),
                    new ChoiceOptionSeed("rabbit", true, 15),
                    new ChoiceOptionSeed("table", false, 15),
                    new ChoiceOptionSeed("green", false, 15),
                }),
            new ShortAnswerCatalogTask(
                "Как по-английски «медведь»?",
                "bear|a bear",
                Points: 25),
        }),

        // 3 класс
        new(3, "english-03-family-quiz.pvz", "Семья и местоимения (выбор и пары)", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Соотнесите слова по теме «Семья» с русским переводом.",
                new[]
                {
                    new MatchPairSeed("mother", "мама", 15),
                    new MatchPairSeed("father", "папа", 15),
                    new MatchPairSeed("sister", "сестра", 15),
                    new MatchPairSeed("brother", "брат", 15),
                }),
            new ChoiceCatalogTask(
                "Отметьте грамматически верные предложения.",
                new[]
                {
                    new ChoiceOptionSeed("She is my sister.", true, 15),
                    new ChoiceOptionSeed("He are my brother.", false, 15),
                    new ChoiceOptionSeed("We are a happy family.", true, 15),
                    new ChoiceOptionSeed("I is nine years old.", false, 15),
                }),
            new ShortAnswerCatalogTask(
                "Переведите на английский слово «бабушка» (одно слово).",
                "grandmother|grandma|granny",
                Points: 25),
        }),

        // 4 класс
        new(4, "english-04-food-drinks.pvz", "Еда и напитки: лексика и грамматика", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Соотнесите названия продуктов с переводом.",
                new[]
                {
                    new MatchPairSeed("bread", "хлеб", 15),
                    new MatchPairSeed("cheese", "сыр", 15),
                    new MatchPairSeed("juice", "сок", 15),
                    new MatchPairSeed("apple", "яблоко", 15),
                }),
            new ChoiceCatalogTask(
                "Выберите неисчисляемые существительные (не употребляются с артиклем a/an).",
                new[]
                {
                    new ChoiceOptionSeed("milk", true, 15),
                    new ChoiceOptionSeed("banana", false, 15),
                    new ChoiceOptionSeed("sugar", true, 15),
                    new ChoiceOptionSeed("tea", true, 15),
                    new ChoiceOptionSeed("orange", false, 15),
                }),
            new ShortAnswerCatalogTask(
                "Вставьте нужный глагол: «There ___ some water in the glass.» (is / are)",
                "is",
                Points: 25),
        }),

        // 5 класс
        new(5, "english-05-daily-routine.pvz", "Распорядок дня и время", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Соотнесите английские выражения с их значением.",
                new[]
                {
                    new MatchPairSeed("wake up", "просыпаться", 15),
                    new MatchPairSeed("have breakfast", "завтракать", 15),
                    new MatchPairSeed("do homework", "делать домашнее задание", 15),
                    new MatchPairSeed("go to bed", "ложиться спать", 15),
                }),
            new ChoiceCatalogTask(
                "Отметьте верные предложения в Present Simple.",
                new[]
                {
                    new ChoiceOptionSeed("Tom gets up at 7 o'clock.", true, 15),
                    new ChoiceOptionSeed("Does she goes to school by bus?", false, 15),
                    new ChoiceOptionSeed("We do not watch TV in the morning.", true, 15),
                    new ChoiceOptionSeed("My friends plays football on Sunday.", false, 15),
                }),
            new ShortAnswerCatalogTask(
                "Какой предлог ставится перед точным временем суток («___ 8 o'clock»)?",
                "at",
                Points: 25),
        }),

        // 6 класс
        new(6, "english-06-irregular-verbs-match.pvz", "Неправильные глаголы: формы и тест", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Соотнесите начальную форму глагола (V1) с формой Past Simple (V2).",
                new[]
                {
                    new MatchPairSeed("go", "went", 15),
                    new MatchPairSeed("see", "saw", 15),
                    new MatchPairSeed("write", "wrote", 15),
                    new MatchPairSeed("take", "took", 15),
                    new MatchPairSeed("buy", "bought", 15),
                }),
            new ChoiceCatalogTask(
                "Выберите предложения, правильно построенные в Past Simple.",
                new[]
                {
                    new ChoiceOptionSeed("Did you visit London last year?", true, 15),
                    new ChoiceOptionSeed("He didn't went to school yesterday.", false, 15),
                    new ChoiceOptionSeed("She found her keys in the bag.", true, 15),
                    new ChoiceOptionSeed("We was at the museum on Saturday.", false, 15),
                }),
            new ShortAnswerCatalogTask(
                "Напишите форму Past Simple (V2) от глагола «speak».",
                "spoke",
                Points: 25),
        }),

        // 7 класс
        new(7, "english-07-synonyms-antonyms.pvz", "Антонимы и степени сравнения", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Подберите к каждому прилагательному его антоним.",
                new[]
                {
                    new MatchPairSeed("cheap", "expensive", 15),
                    new MatchPairSeed("noisy", "quiet", 15),
                    new MatchPairSeed("dangerous", "safe", 15),
                    new MatchPairSeed("ancient", "modern", 15),
                }),
            new ChoiceCatalogTask(
                "Отметьте верные формы степеней сравнения прилагательных.",
                new[]
                {
                    new ChoiceOptionSeed("good — better — the best", true, 15),
                    new ChoiceOptionSeed("bad — badder — the baddest", false, 15),
                    new ChoiceOptionSeed("far — farther — the farthest", true, 15),
                    new ChoiceOptionSeed("interesting — more interesting — the most interesting", true, 15),
                }),
            new ShortAnswerCatalogTask(
                "Напишите превосходную степень прилагательного «happy» (без артикля the).",
                "happiest",
                Points: 25),
        }),

        // 8 класс
        new(8, "english-08-reported-speech.pvz", "Косвенная речь и согласование времён", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Соотнесите слова прямой речи с их заменой в косвенной речи (при глаголе в прошлом).",
                new[]
                {
                    new MatchPairSeed("now", "then", 15),
                    new MatchPairSeed("today", "that day", 15),
                    new MatchPairSeed("tomorrow", "the next day", 15),
                    new MatchPairSeed("here", "there", 15),
                }),
            new ChoiceCatalogTask(
                "Выберите правильные варианты перевода в косвенную речь: Tom said, «I am reading now.»",
                new[]
                {
                    new ChoiceOptionSeed("Tom said that he was reading then.", true, 20),
                    new ChoiceOptionSeed("Tom said that he is reading now.", false, 20),
                    new ChoiceOptionSeed("Tom told me that he was reading then.", true, 20),
                    new ChoiceOptionSeed("Tom said me that he was reading then.", false, 20),
                }),
            new ShortAnswerCatalogTask(
                "Во что переходит модальный глагол «will» при согласовании времён в косвенной речи?",
                "would",
                Points: 25),
        }),

        // 9 класс
        new(9, "english-09-phrasal-verbs.pvz", "Фразовые глаголы: значение и практика", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Соотнесите фразовый глагол с его значением.",
                new[]
                {
                    new MatchPairSeed("give up", "сдаться / бросить", 15),
                    new MatchPairSeed("look for", "искать", 15),
                    new MatchPairSeed("put off", "отложить на потом", 15),
                    new MatchPairSeed("turn on", "включить", 15),
                }),
            new FillBlankCatalogTask(
                "Заполните пропуски предлогами: Please look _ the new word in the dictionary. Don't give _! We need to put _ the meeting until Friday. Turn _ the light, it is dark here.",
                new[] { "up", "up", "off", "on" },
                PointsPerBlank: 15),
            new ChoiceCatalogTask(
                "Выберите верное продолжение: «I'm looking forward ___ you soon.»",
                new[]
                {
                    new ChoiceOptionSeed("to seeing", true, 20),
                    new ChoiceOptionSeed("to see", false, 20),
                    new ChoiceOptionSeed("seeing", false, 20),
                    new ChoiceOptionSeed("for seeing", false, 20),
                }),
        }),

        // 10 класс
        new(10, "english-10-collocations.pvz", "Make vs Do и устойчивые выражения", new CatalogTaskSeed[]
        {
            new MatchingCatalogTask(
                "Соотнесите устойчивое выражение с переводом.",
                new[]
                {
                    new MatchPairSeed("make a decision", "принять решение", 15),
                    new MatchPairSeed("do research", "проводить исследование", 15),
                    new MatchPairSeed("make progress", "делать успехи", 15),
                    new MatchPairSeed("do a favour", "оказать услугу", 15),
                }),
            new ChoiceCatalogTask(
                "Выберите существительные, которые правильно сочетаются с глаголом MAKE.",
                new[]
                {
                    new ChoiceOptionSeed("a mistake", true, 15),
                    new ChoiceOptionSeed("homework", false, 15),
                    new ChoiceOptionSeed("a noise", true, 15),
                    new ChoiceOptionSeed("an effort", true, 15),
                    new ChoiceOptionSeed("the shopping", false, 15),
                }),
            new ShortAnswerCatalogTask(
                "Какой глагол (make или do) нужен в выражении «___ your best»?",
                "do",
                Points: 25),
        }),

        // 11 класс
        new(11, "english-11-exam-mix.pvz", "Экзаменационный микс: грамматика и лексика", new CatalogTaskSeed[]
        {
            new ChoiceCatalogTask(
                "Выберите грамматически правильные предложения (Conditionals & Inversion).",
                new[]
                {
                    new ChoiceOptionSeed("If I had known earlier, I would have called you.", true, 15),
                    new ChoiceOptionSeed("If I would have known earlier, I called you.", false, 15),
                    new ChoiceOptionSeed("Not only did she win the race, but she also broke the record.", true, 15),
                    new ChoiceOptionSeed("Despite of the rain, we went for a walk.", false, 15),
                }),
            new MatchingCatalogTask(
                "Соотнесите союзные слова с их значением.",
                new[]
                {
                    new MatchPairSeed("although", "хотя", 15),
                    new MatchPairSeed("unless", "если не", 15),
                    new MatchPairSeed("moreover", "более того", 15),
                    new MatchPairSeed("therefore", "следовательно", 15),
                }),
            new FillBlankCatalogTask(
                "Заполните пропуски: She is interested _ robotics. He apologized _ being late. This book consists _ five chapters. They succeeded _ solving the problem.",
                new[] { "in", "for", "of", "in" },
                PointsPerBlank: 15),
            new ShortAnswerCatalogTask(
                "Образуйте существительное от глагола «decide» (решение).",
                "decision",
                Points: 25),
        }),
    };

    public static TaskbookDocument CreateDocument(TaskbookCollectionSeed seed, string teacherPassword) =>
        TaskbookCollectionBuilder.CreateDocument(TaskbookCatalogSubjects.English, seed, teacherPassword);
}
