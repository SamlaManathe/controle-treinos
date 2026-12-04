using System.ComponentModel.DataAnnotations;

namespace api.Dtos;

public class CriarExercicioDTO
{
    [Required]
    public string Nome { get; set; } = string.Empty;

    [Required]
    public string GrupoMuscular { get; set; } = string.Empty;
}

public class AtualizarExercicioDTO
{
    [Required]
    public string Nome { get; set; } = string.Empty;

    [Required]
    public string GrupoMuscular { get; set; } = string.Empty;
}

public class ExercicioRespostaDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string GrupoMuscular { get; set; } = string.Empty;
}