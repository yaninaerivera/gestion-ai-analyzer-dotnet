using GestionAiAnalyzer.Models;
using GestionAiAnalyzer.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHttpClient<IGeminiService, GeminiService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/api/tickets/analizar", async (
    AnalisisRequest request,
    IGeminiService geminiService,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Texto))
    {
        return Results.BadRequest(new { error = "El campo texto es obligatorio." });
    }

    try
    {
        var resultado = await geminiService.AnalizarAsync(request, cancellationToken);
        return Results.Ok(resultado);
    }
    catch (GeminiServiceException ex)
    {
        return Results.Problem(
            detail: ex.Message,
            statusCode: (int)ex.StatusCode);
    }
});

app.Run();