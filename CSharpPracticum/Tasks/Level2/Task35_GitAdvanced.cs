using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(35)]
public sealed class Task35_GitAdvanced : ITask
{
    public string Title => "Git: .gitignore, PR, Conventional Commits, rebase";
    public string Description => "Продвинутый git-сценарий. Выполняется в терминале, результат — в git-notes.md.";
    public string[] Requirements => new[]
    {
        ".gitignore и .editorconfig отдельным коммитом",
        "Ветка feature/task-35 + 2–3 коммита",
        "Pull Request в main (squash)",
        "feature/rebase-demo + rebase -i (squash)",
        "git-notes.md с результатами"
    };

    public void Run()
    {
        Console.WriteLine("Задание 35 выполняется в терминале и на GitHub.");
        Console.WriteLine("См. git-notes.md, раздел Task 35 — Branches & PR.");
    }
}
