using GestionAiAnalyzer.Models;

namespace GestionAiAnalyzer.Services;

public interface IGeminiService
{
    Task<AnalisisResponse> AnalizarAsync(AnalisisRequest request, CancellationToken cancellationToken = default);
}