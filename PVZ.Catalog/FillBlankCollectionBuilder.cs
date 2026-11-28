// Copyright © 2026 Козыро Ярослав Дмитриевич, Захарик Тимур Александрович. Все права защищены, подробности в LICENSE.

using PVZ.Core;

namespace PVZ.Catalog;

public sealed record FillBlankTaskSeed(string Text, string[] Answers);

public sealed record FillBlankCollectionSeed(int ClassNumber, string FileName, string Title, FillBlankTaskSeed[] Tasks);

/// <summary>
/// Собирает .pvz-задачник со заданиями на пропуски («_») для указанного предмета.
/// Количество ответов обязано совпадать с количеством «_»; иначе сборка падает.
/// </summary>
public static class FillBlankCollectionBuilder
{
    public static TaskbookDocument CreateDocument(string subject, FillBlankCollectionSeed seed, string teacherPassword)
    {
        var (hash, salt) = PasswordUtil.CreateHash(teacherPassword);
        var document = new TaskbookDocument
        {
            Subject = subject,
            ClassNumber = seed.ClassNumber,
            TeacherPasswordHash = hash,
            TeacherPasswordSalt = salt,
            SequentialUnlock = true,
            Tasks = new List<TaskbookTaskDto>(),
        };

        for (var index = 0; index < seed.Tasks.Length; index++)
        {
            var taskSeed = seed.Tasks[index];
            document.Tasks.Add(TaskbookCollectionBuilder.BuildFillInBlanksTask(
                seed.FileName,
                index + 1,
                taskSeed.Text,
                taskSeed.Answers));
        }

        return document;
    }
}
