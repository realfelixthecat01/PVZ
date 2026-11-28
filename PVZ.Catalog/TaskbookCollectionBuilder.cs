// Copyright © 2026 Козыро Ярослав Дмитриевич, Захарик Тимур Александрович. Все права защищены, подробности в LICENSE.

using PVZ.Core;

namespace PVZ.Catalog;

/// <summary>
/// Базовое описание задания для программной сборки задачников каталога.
/// </summary>
public abstract record CatalogTaskSeed;

/// <summary>Задание с пропусками «_» в тексте.</summary>
public sealed record FillBlankCatalogTask(
    string Text,
    string[] Answers,
    int PointsPerBlank = 10,
    int BonusPoints = 10,
    bool ShowToStudent = true) : CatalogTaskSeed;

/// <summary>Один вариант ответа в задании с выбором.</summary>
public sealed record ChoiceOptionSeed(string Text, bool Correct, int Points = 20);

/// <summary>Задание с выбором одного или нескольких верных вариантов.</summary>
public sealed record ChoiceCatalogTask(
    string Description,
    ChoiceOptionSeed[] Options,
    int BonusPoints = 10) : CatalogTaskSeed;

/// <summary>Одна пара в задании на соответствие.</summary>
public sealed record MatchPairSeed(string Left, string Right, int Points = 15);

/// <summary>Задание на сопоставление левой и правой колонок.</summary>
public sealed record MatchingCatalogTask(
    string Description,
    MatchPairSeed[] Pairs,
    int BonusPoints = 10) : CatalogTaskSeed;

/// <summary>Задание с коротким ответом (варианты допускаются через «|»).</summary>
public sealed record ShortAnswerCatalogTask(
    string Description,
    string Answer,
    int Points = 25,
    int BonusPoints = 10,
    bool ShowToStudent = true) : CatalogTaskSeed;

/// <summary>Один тест ввода-вывода для задачи с кодом.</summary>
public sealed record TestCaseSeed(
    string Input,
    string Output,
    bool ShowToStudent = false,
    int Points = 25);

/// <summary>Задача на программирование с проверкой по тестам ввода-вывода.</summary>
public sealed record CodeTestsCatalogTask(
    string Description,
    TestCaseSeed[] Tests,
    int BonusPoints = 10) : CatalogTaskSeed;

/// <summary>
/// Описание одного сборника каталога с поддержкой любых типов заданий.
/// </summary>
public sealed record TaskbookCollectionSeed(
    int ClassNumber,
    string FileName,
    string Title,
    CatalogTaskSeed[] Tasks,
    TaskbookCompilerFlags AllowedCompilers = TaskbookCompilerFlags.All,
    bool SequentialUnlock = true);

/// <summary>
/// Собирает <see cref="TaskbookDocument"/> из типизированных описаний заданий
/// (пропуски, выбор, соответствие, короткий ответ, код и тесты) и проверяет корректность структуры.
/// </summary>
public static class TaskbookCollectionBuilder
{
    public static TaskbookDocument CreateDocument(string subject, TaskbookCollectionSeed seed, string teacherPassword)
    {
        ArgumentNullException.ThrowIfNull(seed);
        if (!TaskbookCatalogSubjects.IsValidClass(subject, seed.ClassNumber))
        {
            throw new ArgumentException(
                $"Недопустимый предмет «{subject}» или класс {seed.ClassNumber} для сборника «{seed.FileName}».",
                nameof(seed));
        }

        if (string.IsNullOrWhiteSpace(seed.FileName))
            throw new ArgumentException("Не задано имя файла сборника.", nameof(seed));
        if (seed.Tasks.Length == 0)
            throw new InvalidDataException($"Сборник «{seed.FileName}» не содержит ни одного задания.");

        var (hash, salt) = PasswordUtil.CreateHash(teacherPassword);
        var document = new TaskbookDocument
        {
            Subject = subject,
            ClassNumber = seed.ClassNumber,
            TeacherPasswordHash = hash,
            TeacherPasswordSalt = salt,
            SequentialUnlock = seed.SequentialUnlock,
            AllowedCompilers = seed.AllowedCompilers,
            Tasks = new List<TaskbookTaskDto>(seed.Tasks.Length),
        };

        for (var index = 0; index < seed.Tasks.Length; index++)
            document.Tasks.Add(BuildTask(seed.FileName, index + 1, seed.Tasks[index]));

        return document;
    }

    public static TaskbookDocumentBuilder Create(string subject, int classNumber) =>
        new(subject, classNumber);

    internal static TaskbookTaskDto BuildFillInBlanksTask(
        string collectionName,
        int taskNumber,
        string text,
        string[] answers,
        int pointsPerBlank = 10,
        int bonusPoints = 10,
        bool showToStudent = true)
    {
        RequireText(collectionName, taskNumber, text, "текст задания с пропусками");
        var blankCount = FillBlankRules.CountBlanks(text);
        if (blankCount == 0)
            throw new InvalidDataException($"Сборник «{collectionName}», задание {taskNumber}: в тексте нет ни одного пропуска «_».");
        if (blankCount != answers.Length)
        {
            throw new InvalidDataException(
                $"Сборник «{collectionName}», задание {taskNumber}: в тексте {blankCount} пропусков, а ответов {answers.Length}.");
        }

        var task = new TaskbookTaskDto
        {
            Kind = TaskbookTaskKind.FillInBlanks,
            Description = text,
            BonusPointsForAllTests = bonusPoints,
        };

        foreach (var rawAnswer in answers)
            task.Blanks.Add(CreateBlank(collectionName, taskNumber, rawAnswer, pointsPerBlank, showToStudent));

        return task;
    }

    private static TaskbookTaskDto BuildTask(string collectionName, int taskNumber, CatalogTaskSeed seed) =>
        seed switch
        {
            FillBlankCatalogTask fill => BuildFillInBlanksTask(
                collectionName,
                taskNumber,
                fill.Text,
                fill.Answers,
                fill.PointsPerBlank,
                fill.BonusPoints,
                fill.ShowToStudent),
            ChoiceCatalogTask choice => BuildChoiceTask(collectionName, taskNumber, choice),
            MatchingCatalogTask matching => BuildMatchingTask(collectionName, taskNumber, matching),
            ShortAnswerCatalogTask shortAnswer => BuildShortAnswerTask(collectionName, taskNumber, shortAnswer),
            CodeTestsCatalogTask code => BuildCodeTestsTask(collectionName, taskNumber, code),
            _ => throw new NotSupportedException($"Неизвестный тип задания в сборнике «{collectionName}»."),
        };

    private static TaskbookTaskDto BuildChoiceTask(string collectionName, int taskNumber, ChoiceCatalogTask seed)
    {
        RequireText(collectionName, taskNumber, seed.Description, "условие задания с выбором");
        if (seed.Options.Length < 2)
            throw new InvalidDataException($"Сборник «{collectionName}», задание {taskNumber}: нужно минимум 2 варианта ответа.");
        if (!seed.Options.Any(o => o.Correct))
            throw new InvalidDataException($"Сборник «{collectionName}», задание {taskNumber}: должен быть хотя бы один верный вариант.");

        var task = new TaskbookTaskDto
        {
            Kind = TaskbookTaskKind.Choice,
            Description = seed.Description,
            BonusPointsForAllTests = seed.BonusPoints,
        };

        foreach (var option in seed.Options)
        {
            RequireText(collectionName, taskNumber, option.Text, "текст варианта ответа");
            task.Options.Add(new ChoiceOptionDto
            {
                Text = option.Text,
                Correct = option.Correct,
                Points = option.Points,
            });
        }

        return task;
    }

    private static TaskbookTaskDto BuildMatchingTask(string collectionName, int taskNumber, MatchingCatalogTask seed)
    {
        RequireText(collectionName, taskNumber, seed.Description, "условие задания на соответствие");
        if (seed.Pairs.Length < 2)
            throw new InvalidDataException($"Сборник «{collectionName}», задание {taskNumber}: нужно минимум 2 пары для сопоставления.");

        var leftSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var rightSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var task = new TaskbookTaskDto
        {
            Kind = TaskbookTaskKind.Matching,
            Description = seed.Description,
            BonusPointsForAllTests = seed.BonusPoints,
        };

        foreach (var pair in seed.Pairs)
        {
            RequireText(collectionName, taskNumber, pair.Left, "левая часть пары");
            RequireText(collectionName, taskNumber, pair.Right, "правая часть пары");
            if (!leftSeen.Add(pair.Left.Trim()))
                throw new InvalidDataException($"Сборник «{collectionName}», задание {taskNumber}: повторяется левая часть «{pair.Left}».");
            if (!rightSeen.Add(pair.Right.Trim()))
                throw new InvalidDataException($"Сборник «{collectionName}», задание {taskNumber}: повторяется правая часть «{pair.Right}».");

            task.Pairs.Add(new MatchPairDto
            {
                Left = pair.Left,
                Right = pair.Right,
                Points = pair.Points,
            });
        }

        return task;
    }

    private static TaskbookTaskDto BuildShortAnswerTask(string collectionName, int taskNumber, ShortAnswerCatalogTask seed)
    {
        RequireText(collectionName, taskNumber, seed.Description, "условие задания с коротким ответом");
        var task = new TaskbookTaskDto
        {
            Kind = TaskbookTaskKind.ShortAnswer,
            Description = seed.Description,
            BonusPointsForAllTests = seed.BonusPoints,
        };
        task.Blanks.Add(CreateBlank(collectionName, taskNumber, seed.Answer, seed.Points, seed.ShowToStudent));
        return task;
    }

    private static TaskbookTaskDto BuildCodeTestsTask(string collectionName, int taskNumber, CodeTestsCatalogTask seed)
    {
        RequireText(collectionName, taskNumber, seed.Description, "условие задачи с кодом");
        if (seed.Tests.Length == 0)
            throw new InvalidDataException($"Сборник «{collectionName}», задание {taskNumber}: нужен хотя бы один тест.");

        var task = new TaskbookTaskDto
        {
            Kind = TaskbookTaskKind.CodeTests,
            Description = seed.Description,
            BonusPointsForAllTests = seed.BonusPoints,
        };

        foreach (var test in seed.Tests)
        {
            task.Tests.Add(new TestCaseDto
            {
                Input = test.Input ?? "",
                Output = test.Output ?? "",
                ShowToStudent = test.ShowToStudent,
                Points = test.Points,
            });
        }

        return task;
    }

    private static FillBlankDto CreateBlank(
        string collectionName,
        int taskNumber,
        string rawAnswer,
        int points,
        bool showToStudent)
    {
        var (answer, extraVariants) = FillBlankRules.SplitAnswerVariants(rawAnswer);
        if (string.IsNullOrWhiteSpace(answer))
            throw new InvalidDataException($"Сборник «{collectionName}», задание {taskNumber}: пустой эталонный ответ.");

        return new FillBlankDto
        {
            Answer = answer,
            AcceptedAnswers = extraVariants.ToList(),
            Points = points,
            ShowToStudent = showToStudent,
        };
    }

    private static void RequireText(string collectionName, int taskNumber, string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidDataException($"Сборник «{collectionName}», задание {taskNumber}: не заполнено поле «{fieldName}».");
    }
}

/// <summary>
/// Текучий построитель (fluent builder) для пошаговой сборки одного <see cref="TaskbookDocument"/>.
/// </summary>
public sealed class TaskbookDocumentBuilder
{
    private readonly string _subject;
    private readonly int _classNumber;
    private readonly List<CatalogTaskSeed> _tasks = new();
    private TaskbookCompilerFlags _allowedCompilers = TaskbookCompilerFlags.All;
    private bool _sequentialUnlock = true;
    private bool _topMost;
    private bool _fullScreen;
    private bool _killExplorer;

    public TaskbookDocumentBuilder(string subject, int classNumber)
    {
        if (!TaskbookCatalogSubjects.IsValidClass(subject, classNumber))
            throw new ArgumentException($"Недопустимый предмет «{subject}» или класс {classNumber}.");

        _subject = subject;
        _classNumber = classNumber;
    }

    public TaskbookDocumentBuilder WithCompilers(TaskbookCompilerFlags compilers)
    {
        _allowedCompilers = compilers;
        return this;
    }

    public TaskbookDocumentBuilder WithSequentialUnlock(bool sequentialUnlock = true)
    {
        _sequentialUnlock = sequentialUnlock;
        return this;
    }

    public TaskbookDocumentBuilder WithExamRestrictions(bool topMost = false, bool fullScreen = false, bool killExplorer = false)
    {
        _topMost = topMost;
        _fullScreen = fullScreen;
        _killExplorer = killExplorer;
        return this;
    }

    public TaskbookDocumentBuilder AddFillBlanks(
        string text,
        string[] answers,
        int pointsPerBlank = 10,
        int bonusPoints = 10,
        bool showToStudent = true)
    {
        _tasks.Add(new FillBlankCatalogTask(text, answers, pointsPerBlank, bonusPoints, showToStudent));
        return this;
    }

    public TaskbookDocumentBuilder AddChoice(string description, ChoiceOptionSeed[] options, int bonusPoints = 10)
    {
        _tasks.Add(new ChoiceCatalogTask(description, options, bonusPoints));
        return this;
    }

    public TaskbookDocumentBuilder AddMatching(string description, MatchPairSeed[] pairs, int bonusPoints = 10)
    {
        _tasks.Add(new MatchingCatalogTask(description, pairs, bonusPoints));
        return this;
    }

    public TaskbookDocumentBuilder AddShortAnswer(
        string description,
        string answer,
        int points = 25,
        int bonusPoints = 10,
        bool showToStudent = true)
    {
        _tasks.Add(new ShortAnswerCatalogTask(description, answer, points, bonusPoints, showToStudent));
        return this;
    }

    public TaskbookDocumentBuilder AddCodeTests(string description, TestCaseSeed[] tests, int bonusPoints = 10)
    {
        _tasks.Add(new CodeTestsCatalogTask(description, tests, bonusPoints));
        return this;
    }

    public TaskbookDocument Build(string teacherPassword, string collectionName = "custom.pvz")
    {
        var seed = new TaskbookCollectionSeed(
            _classNumber,
            collectionName,
            collectionName,
            _tasks.ToArray(),
            _allowedCompilers,
            _sequentialUnlock);
        var document = TaskbookCollectionBuilder.CreateDocument(_subject, seed, teacherPassword);
        document.TopMost = _topMost;
        document.FullScreen = _fullScreen;
        document.KillExplorer = _killExplorer;
        return document;
    }

    public void SavePackage(string outputPath, string teacherPassword)
    {
        var document = Build(teacherPassword, Path.GetFileName(outputPath));
        TaskbookPackageIO.Save(outputPath, document);
    }
}
