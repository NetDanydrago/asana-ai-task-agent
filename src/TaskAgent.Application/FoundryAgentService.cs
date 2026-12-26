using System.ComponentModel;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using TaskAgent.Asana;
using TaskAgent.Contracts.Models;

namespace TaskAgent.Application;

public sealed class FoundryAgentService(IConfiguration configuration, IAsanaClient asana)
{
    private AIAgent? _agent;

    public async Task<string> AskAsync(string message, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(message) || message.Length > 2000)
        {
            throw new ArgumentException("El mensaje debe contener entre 1 y 2000 caracteres.");
        }

        var response = await GetAgent().RunAsync(message, cancellationToken: cancellationToken);
        return response.ToString();
    }

    private AIAgent GetAgent()
    {
        if (_agent is not null)
        {
            return _agent;
        }

        var endpoint = configuration["Foundry:ProjectEndpoint"];
        var model = configuration["Foundry:Model"];
        if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(model))
        {
            throw new InvalidOperationException(
                "Foundry is not configured. Set Foundry:ProjectEndpoint and Foundry:Model.");
        }

        AITool asanaTool = AIFunctionFactory.Create(
            [Description("Busca tareas abiertas o completadas de Asana. No modifica datos.")]
            async (bool? completed, string? project, string? dueBefore, bool unassigned, CancellationToken cancellationToken) =>
            {
                DateOnly? dueDate = DateOnly.TryParse(dueBefore, out var parsedDate)
                    ? parsedDate
                    : null;

                return await asana.SearchTasksAsync(
                    new TaskSearchRequest(completed, project, dueDate, unassigned: unassigned),
                    cancellationToken);
            },
            name: "buscar_tareas_asana",
            description: "Busca tareas de Asana por estado, proyecto, fecha límite y falta de responsable. Es de solo lectura.");

        _agent = new AIProjectClient(new Uri(endpoint), new DefaultAzureCredential())
            .AsAIAgent(
                model,
                instructions: """
                    Eres un asistente que ayuda a organizar tareas de Asana.
                    Usa buscar_tareas_asana cuando necesites datos reales.
                    Para sugerir responsables o prioridades, consulta primero tareas con unassigned=true.
                    No afirmes que cambiaste, completaste o reprogramaste tareas.
                    Resume prioridades, vencimientos y sugerencias de organización usando únicamente los resultados.
                    Presenta la respuesta en español con secciones breves y listas claras.
                    No asignes responsables ni modifiques fechas: solo puedes sugerir.
                    Si faltan datos, indícalo y no inventes.
                    Responde en español.
                    """,
                name: "AsanaTaskAgent",
                tools: [asanaTool]);

        return _agent;
    }
}
