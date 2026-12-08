using System.ComponentModel.DataAnnotations;

namespace api.Dtos;

public class ConsultarHistoricoDTO
{
    [Required]
    public DateTime? DataInicio { get; set; }
    [Required]
    public DateTime? DataFim { get; set; }
    [Required]
    public string Agrupamento { get; set; } = string.Empty;
}

public class HistoricoRespostaDTO
{
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public int QuantidadeSessoes { get; set; }
    public decimal? MaiorCarga { get; set; }
}
