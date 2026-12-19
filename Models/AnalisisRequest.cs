using System.ComponentModel.DataAnnotations;

namespace GestionAiAnalyzer.Models;

public sealed class AnalisisRequest
{
    [Required(ErrorMessage = "El texto del ticket es obligatorio.")]
    [StringLength(2000, MinimumLength = 1, ErrorMessage = "El texto debe tener entre 1 y 2000 caracteres.")]
    public string Texto { get; set; } = string.Empty;
}