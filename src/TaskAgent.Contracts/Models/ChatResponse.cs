namespace TaskAgent.Contracts.Models;

public sealed class ChatResponse(string message)
{
    public string Message { get; } = message;
}

