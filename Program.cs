using TodoApp;

var manager = new TaskManager();
manager.AddTask("Изучить Git");
manager.AddTask("Сдать экзамен");

Console.WriteLine("Задачи:");
foreach (var t in manager.Tasks)
    Console.WriteLine($"[{t.Id}] {t.Title} (Done: {t.Done})");
