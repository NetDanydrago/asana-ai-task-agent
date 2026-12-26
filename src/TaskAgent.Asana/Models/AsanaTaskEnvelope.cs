using System.Text.Json.Serialization;

namespace TaskAgent.Asana.Models;

public sealed class AsanaTaskEnvelope(
    IReadOnlyList<AsanaTask> data)
{
    [JsonPropertyName("data")]
    public IReadOnlyList<AsanaTask> Data { get; } = data;
}

