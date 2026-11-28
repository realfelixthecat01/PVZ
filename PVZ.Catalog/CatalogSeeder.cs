// Copyright © 2026 Козыро Ярослав Дмитриевич, Захарик Тимур Александрович. Все права защищены, подробности в LICENSE.

using PVZ.Core;

namespace PVZ.Catalog;

/// <summary>
/// Единое описание сборника каталога для генерации и вывода списка в утилитах.
/// </summary>
public sealed record CatalogCollectionEntry(
    string Subject,
    int ClassNumber,
    string FileName,
    string Title,
    Func<string, TaskbookDocument> BuildDocument);

/// <summary>
/// Раскладывает стандартные задачники по предметам и классам.
/// Используется консольным PVZ.CatalogSeed.
/// </summary>
public static class CatalogSeeder
{
    /// <summary>Сколько сборников всего лежит в каталоге после наполнения.</summary>
    public static int TotalCollections => AllCollections().Count;

    /// <summary>Возвращает все сборники каталога по всем предметам.</summary>
    public static IReadOnlyList<CatalogCollectionEntry> AllCollections()
    {
        var entries = new List<CatalogCollectionEntry>();
        AddFillBlankEntries(entries, TaskbookCatalogSubjects.Math, MathCollections.Build());
        AddFillBlankEntries(entries, TaskbookCatalogSubjects.English, EnglishCollections.Build());
        AddCollectionEntries(entries, TaskbookCatalogSubjects.English, EnglishInteractiveCollections.Build());
        AddFillBlankEntries(entries, TaskbookCatalogSubjects.Informatics, InformaticsCollections.Build());
        AddCollectionEntries(entries, TaskbookCatalogSubjects.Informatics, InformaticsInteractiveCollections.Build());
        return entries;
    }

    /// <summary>Возвращает сборники каталога для указанного предмета.</summary>
    public static IReadOnlyList<CatalogCollectionEntry> GetCollections(string subject) =>
        AllCollections()
            .Where(entry => string.Equals(entry.Subject, subject, StringComparison.OrdinalIgnoreCase))
            .ToList();

    /// <summary>
    /// Наполняет каталог стандартными сборниками. Существующие файлы не трогаются,
    /// если <paramref name="overwrite"/> не задан.
    /// </summary>
    public static int Ensure(string outputRoot, string teacherPassword, bool overwrite = false)
    {
        if (string.IsNullOrWhiteSpace(outputRoot))
            throw new ArgumentException("Не задана папка каталога.", nameof(outputRoot));

        var created = 0;
        foreach (var entry in AllCollections())
        {
            var directory = Path.Combine(outputRoot, entry.Subject, entry.ClassNumber.ToString());
            var path = Path.Combine(directory, entry.FileName);
            if (!overwrite && File.Exists(path))
                continue;

            var document = entry.BuildDocument(teacherPassword);
            Directory.CreateDirectory(directory);
            TaskbookPackageIO.Save(path, document);
            created++;
        }

        return created;
    }

    private static void AddFillBlankEntries(
        List<CatalogCollectionEntry> target,
        string subject,
        IReadOnlyList<FillBlankCollectionSeed> seeds)
    {
        foreach (var seed in seeds)
        {
            target.Add(new CatalogCollectionEntry(
                subject,
                seed.ClassNumber,
                seed.FileName,
                seed.Title,
                password => FillBlankCollectionBuilder.CreateDocument(subject, seed, password)));
        }
    }

    private static void AddCollectionEntries(
        List<CatalogCollectionEntry> target,
        string subject,
        IReadOnlyList<TaskbookCollectionSeed> seeds)
    {
        foreach (var seed in seeds)
        {
            target.Add(new CatalogCollectionEntry(
                subject,
                seed.ClassNumber,
                seed.FileName,
                seed.Title,
                password => TaskbookCollectionBuilder.CreateDocument(subject, seed, password)));
        }
    }
}
