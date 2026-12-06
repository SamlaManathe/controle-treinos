using System.ComponentModel.DataAnnotations;

namespace api.Dtos;

public class CriarSessaoDTO
{
    [Required]
    public int? TreinoId { get; set; }

    [Required]
    public List<RegistroSerieDTO>? Registros { get; set; }
}

public class RegistroSerieDTO
{
    [Required]
    public int? SerieTreinoId { get; set; }

    public decimal? CargaReal { get; set; }

    public int? RepeticoesReal { get; set; }
}

public class AtualizarRegistroSerieDTO
{
    public decimal? CargaReal { get; set; }

    public int? RepeticoesReal { get; set; }
}

public class SessaoRespostaDTO
{
    public int Id { get; set; }
    public int TreinoId { get; set; }
    public string NomeTreino { get; set; } = string.Empty;
    public DateTime DataRealizacao { get; set; }
    public List<RegistroSerieRespostaDTO> Registros { get; set; } = new();
}

public class RegistroSerieRespostaDTO
{
    public int Id { get; set; }
    public int SerieTreinoId { get; set; }
    public int Ordem { get; set; }
    public string NomeExercicio { get; set; } = string.Empty;
    public decimal? CargaReal { get; set; }
    public int? RepeticoesReal { get; set; }
}