using TodoApp;

var manager = new TaskManager();
manager.AddTask("Изучить Git", Priority.High);
manager.AddTask("Сдать экзамен", Priority.Medium);
manager.MarkDone(1);

Console.WriteLine("Задачи:");
foreach (var t in manager.Tasks)
    Console.WriteLine($"[{t.Id}] {t.Title} (Priority: {t.Priority}, Done: {t.Done})");
