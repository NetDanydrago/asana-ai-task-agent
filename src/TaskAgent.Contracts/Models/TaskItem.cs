namespace TaskAgent.Contracts.Models;

public sealed class TaskItem(
    string id,
    string name,
    string projectName,
    string? assignee,
    DateOnly? dueOn,
    bool completed,
    bool overdue)
{
    public string Id { get; } = id;
    public string Name { get; } = name;
    public string ProjectName { get; } = projectName;
    public string? Assignee { get; } = assignee;
    public DateOnly? DueOn { get; } = dueOn;
    public bool Completed { get; } = completed;
    public bool Overdue { get; } = overdue;
}

