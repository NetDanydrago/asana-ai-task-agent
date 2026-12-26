using System.Text.Json.Serialization;

namespace TaskAgent.Asana.Models;

public sealed class AsanaTask(
    string gid,
    string name,
    bool completed,
    string? dueOn = null,
    AsanaUser? assignee = null,
    IReadOnlyList<AsanaProject>? projects = null)
{
    [JsonPropertyName("gid")]
    public string Gid { get; } = gid;

    [JsonPropertyName("name")]
    public string Name { get; } = name;

    [JsonPropertyName("completed")]
    public bool Completed { get; } = completed;

    [JsonPropertyName("due_on")]
    public string? DueOn { get; } = dueOn;

    [JsonPropertyName("assignee")]
    public AsanaUser? Assignee { get; } = assignee;

    [JsonPropertyName("projects")]
    public IReadOnlyList<AsanaProject> Projects { get; } = projects ?? [];
}

