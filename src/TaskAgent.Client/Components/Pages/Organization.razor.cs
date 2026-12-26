using TaskAgent.Contracts.Models;

namespace TaskAgent.Client.Components.Pages;

public sealed partial class Organization
{
    private List<TaskItem> _tasks = [];
    private bool _loading;
    private string? _error;

    protected override async Task OnInitializedAsync()
    {
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        _loading = true;
        _error = null;

        try
        {
            _tasks = [.. await Automation.GetUnassignedTasksAsync(CancellationToken.None)];
        }
        catch (Exception ex)
        {
            _error = $"No fue posible consultar Asana: {ex.Message}";
        }
        finally
        {
            _loading = false;
        }
    }
}
