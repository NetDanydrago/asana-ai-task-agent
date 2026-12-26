using Microsoft.Extensions.AI;
using TaskAgent.Application;

namespace TaskAgent.Client.AI;

public sealed class FoundryChatClient(FoundryAgentService foundry) : IChatClient
{
    public async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var text = GetLastUserMessage(messages);
        var response = await foundry.AskAsync(text, cancellationToken);

        return new ChatResponse(new ChatMessage(ChatRole.Assistant, response));
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        [System.Runtime.CompilerServices.EnumeratorCancellation]
        CancellationToken cancellationToken = default)
    {
        var text = GetLastUserMessage(messages);
        var response = await foundry.AskAsync(text, cancellationToken);

        yield return new ChatResponseUpdate(ChatRole.Assistant, response);
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose()
    {
    }

    private static string GetLastUserMessage(IEnumerable<ChatMessage> messages) =>
        messages.LastOrDefault(message => message.Role == ChatRole.User)?.Text
        ?? throw new ArgumentException("No user message was provided.");
}

