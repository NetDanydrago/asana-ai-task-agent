using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.AI;
using TaskAgent.Client.Components;
using TaskAgent.Client.AI;
using TaskAgent.Client.Configuration;
using TaskAgent.Application;
using TaskAgent.Asana;
using TaskAgent.Asana.Models;
using TaskAgent.Contracts.Models;

var builder = WebApplication.CreateBuilder(args);
DotEnvLoader.Load(Path.Combine(builder.Environment.ContentRootPath, ".env"));
builder.Configuration.AddEnvironmentVariables();

builder.Services.AddOpenApi();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.Configure<AsanaOptions>(
    builder.Configuration.GetSection(AsanaOptions.SectionName));

var asanaOptions = builder.Configuration
    .GetSection(AsanaOptions.SectionName)
    .Get<AsanaOptions>();
if (asanaOptions?.IsConfigured != true)
{
    throw new InvalidOperationException(
        "Asana is not configured. Set Asana:AccessToken and Asana:WorkspaceId.");
}

builder.Services.AddHttpClient<IAsanaClient, HttpAsanaClient>((services, client) =>
{
    var options = services.GetRequiredService<IOptions<AsanaOptions>>().Value;
    client.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", options.AccessToken);
});

builder.Services.AddScoped<AutomationService>();
builder.Services.AddScoped<FoundryAgentService>();
builder.Services.AddScoped<IChatClient, FoundryChatClient>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features
            .Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()
            ?.Error;

        var (status, title) = exception switch
        {
            ArgumentException => (StatusCodes.Status400BadRequest, "Invalid request"),
            InvalidOperationException when exception.Message.Contains("Foundry")
                => (StatusCodes.Status503ServiceUnavailable, "Foundry is not configured"),
            InvalidOperationException => (StatusCodes.Status502BadGateway, "Asana error"),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected error")
        };

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = app.Environment.IsDevelopment() ? exception?.Message : null
        });
    });
});

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.MapStaticAssets();

app.MapGet("/api/asana/unassigned", async (
    AutomationService service,
    CancellationToken cancellationToken) =>
    Results.Ok(await service.GetUnassignedTasksAsync(cancellationToken)))
    .WithName("GetUnassignedAsanaTasks")
    .WithDescription("Obtiene tareas abiertas sin responsable.")
    .WithTags("Asana");

app.MapPost("/api/agent/chat", async (
    ChatRequest request,
    FoundryAgentService service,
    CancellationToken cancellationToken) =>
    Results.Ok(new TaskAgent.Contracts.Models.ChatResponse(
        await service.AskAsync(request.Message, cancellationToken))))
    .WithName("ChatWithAsanaAgent")
    .WithDescription("Interpreta una solicitud y consulta Asana mediante una herramienta de solo lectura.")
    .WithTags("Agent");

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

