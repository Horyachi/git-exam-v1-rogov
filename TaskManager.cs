namespace TodoApp;

public enum Priority { Low, Medium, High }

public class Task
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool Done { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
}

public class TaskManager
{
    private readonly List<Task> _tasks = new();
    private int _nextId = 1;

    public Task AddTask(string title, Priority priority = Priority.Medium)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Заголовок не может быть пустым", nameof(title));

        var task = new Task { Id = _nextId++, Title = title, Done = false, Priority = priority };
        _tasks.Add(task);
        return task;
    }

    public IReadOnlyList<Task> Tasks => _tasks;
}
