using TaskAgent.Asana;
using TaskAgent.Contracts.Models;

namespace TaskAgent.Application;

public sealed class AutomationService
{
    private readonly IAsanaClient _asana;

    public AutomationService(IAsanaClient asana) => _asana = asana;

    public async Task<IReadOnlyList<TaskItem>> GetUnassignedTasksAsync(
        CancellationToken cancellationToken)
    {
        return await _asana.SearchTasksAsync(
            new TaskSearchRequest(completed: false, unassigned: true),
            cancellationToken);
    }
}

