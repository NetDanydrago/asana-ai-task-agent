namespace TaskAgent.Contracts.Models;

public sealed class TaskSearchRequest(
    bool? completed = null,
    string? project = null,
    DateOnly? dueBefore = null,
    string? assignee = null,
    bool unassigned = false)
{
    public bool? Completed { get; } = completed;
    public string? Project { get; } = project;
    public DateOnly? DueBefore { get; } = dueBefore;
    public string? Assignee { get; } = assignee;
    public bool Unassigned { get; } = unassigned;
}

