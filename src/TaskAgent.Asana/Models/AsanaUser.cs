using System.Text.Json.Serialization;

namespace TaskAgent.Asana.Models;

public sealed class AsanaUser(string? name)
{
    [JsonPropertyName("name")]
    public string? Name { get; } = name;
}

