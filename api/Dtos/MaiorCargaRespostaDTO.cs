namespace api.Dtos;

public class MaiorCargaRespostaDTO
{
    public int ExercicioId { get; set; }
    public string NomeExercicio { get; set; } = string.Empty;
    public decimal MaiorCarga { get; set; }
    public DateTime DataRegistro { get; set; }
}