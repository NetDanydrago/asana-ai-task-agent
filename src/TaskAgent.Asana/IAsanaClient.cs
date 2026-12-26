using TaskAgent.Contracts.Models;

namespace TaskAgent.Asana;

public interface IAsanaClient
{
    Task<IReadOnlyList<TaskItem>> SearchTasksAsync(
        TaskSearchRequest request,
        CancellationToken cancellationToken);
}

