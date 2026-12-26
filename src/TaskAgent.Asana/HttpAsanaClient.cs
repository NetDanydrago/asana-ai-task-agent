using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using TaskAgent.Asana.Models;
using TaskAgent.Contracts.Models;

namespace TaskAgent.Asana;

public sealed class HttpAsanaClient(
    HttpClient httpClient,
    IOptions<AsanaOptions> options) : IAsanaClient
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly AsanaOptions _options = options.Value;

    public async Task<IReadOnlyList<TaskItem>> SearchTasksAsync(
        TaskSearchRequest request,
        CancellationToken cancellationToken)
    {
        if (!_options.IsConfigured)
        {
            throw new InvalidOperationException(
                "Asana is not configured. Set Asana:AccessToken and Asana:WorkspaceId.");
        }

        var completed = request.Completed ?? false;
        var route = request.Unassigned
            ? $"workspaces/{Uri.EscapeDataString(_options.WorkspaceId!)}/tasks/search"
            : "tasks";
        var query = new List<string>
        {
            $"limit={Math.Clamp(_options.ResultLimit, 1, 100)}",
            "opt_fields=gid,name,completed,due_on,assignee.name,projects.name"
        };

        if (request.Unassigned)
        {
            query.Add($"completed={completed.ToString().ToLowerInvariant()}");
            query.Add("sort_by=created_at");
        }
        else
        {
            query.Add($"workspace={Uri.EscapeDataString(_options.WorkspaceId!)}");
            query.Add("assignee=me");
            query.Add($"completed_since={Uri.EscapeDataString(
                completed ? "now" : "2020-01-01T00:00:00+00:00")}");
        }

        var response = await _httpClient.GetAsync(
            $"https://app.asana.com/api/1.0/{route}?{string.Join('&', query)}",
            cancellationToken);

        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            throw new InvalidOperationException(
                "Asana rejected the access token or it does not have permission to read tasks.");
        }

        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<AsanaTaskEnvelope>(
            cancellationToken)
            ?? throw new InvalidOperationException("Asana returned an empty response.");

        var today = DateOnly.FromDateTime(DateTime.Today);
        return payload.Data
            .Where(task => task.Completed == completed)
            .Where(task => !request.Unassigned || task.Assignee is null)
            .Where(task => string.IsNullOrWhiteSpace(request.Assignee)
                           || task.Assignee?.Name?.Contains(
                               request.Assignee,
                               StringComparison.OrdinalIgnoreCase) == true)
            .Where(task => string.IsNullOrWhiteSpace(request.Project)
                           || task.Projects.Any(project =>
                               project.Name.Contains(request.Project, StringComparison.OrdinalIgnoreCase)))
            .Where(task => request.DueBefore is null
                           || DateOnly.TryParse(task.DueOn, out var dueOn)
                           && dueOn < request.DueBefore)
            .Select(task => new TaskItem(
                task.Gid,
                task.Name,
                task.Projects.FirstOrDefault()?.Name ?? "Sin proyecto",
                task.Assignee?.Name,
                DateOnly.TryParse(task.DueOn, out var dueOn) ? dueOn : null,
                task.Completed,
                DateOnly.TryParse(task.DueOn, out dueOn)
                    && !task.Completed
                    && dueOn < today))
            .ToArray();
    }

}

