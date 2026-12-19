namespace GestionAiAnalyzer.Models;

public sealed class AnalisisResponse
{
    public string Categoria { get; set; } = string.Empty;
    public string Urgencia { get; set; } = string.Empty;
    public string Resumen { get; set; } = string.Empty;
    public string AccionSugerida { get; set; } = string.Empty;
    public int? TokensEstimados { get; set; }
}