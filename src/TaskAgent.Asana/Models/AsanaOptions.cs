namespace TaskAgent.Asana.Models;

public sealed class AsanaOptions()
{
    public const string SectionName = "Asana";

    public string? AccessToken { get; init; }
    public string? WorkspaceId { get; init; }
    public int ResultLimit { get; init; } = 100;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(AccessToken)
        && !string.IsNullOrWhiteSpace(WorkspaceId);
}

