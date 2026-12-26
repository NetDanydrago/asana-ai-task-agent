namespace TaskAgent.Contracts.Models;

public sealed class ChatRequest(string message)
{
    public string Message { get; } = message;
}

