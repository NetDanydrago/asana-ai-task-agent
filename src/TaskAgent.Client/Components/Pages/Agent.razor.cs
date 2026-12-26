using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.AI;
using Microsoft.Extensions.AI;

namespace TaskAgent.Client.Components.Pages;

public sealed partial class Agent : IDisposable
{
    private UIAgent _agent = default!;

    [Inject]
    public IChatClient ChatClient { get; init; } = default!;

    protected override void OnInitialized() =>
        _agent = new UIAgent(ChatClient);

    public void Dispose() =>
        _agent.Dispose();
}

