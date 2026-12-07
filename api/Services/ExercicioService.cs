using System.ComponentModel.DataAnnotations;
using api.Dtos;
using api.Models;
using api.Repositories;

namespace api.Services;

public class ExercicioService
{
    private static readonly string[] GruposPermitidos =
    {
        "Peito", "Costas", "Pernas", "Ombros", "Braços", "Abdômen", "Outro"
    };

    private readonly ExercicioRepository _repository;

    public ExercicioService(ExercicioRepository repository)
    {
        _repository = repository;
    }

    public async Task<ExercicioRespostaDTO> CriarAsync(
        CriarExercicioDTO dto,
        int usuariaId,
        CancellationToken cancellationToken)
    {
        var (nome, grupoMuscular) = ValidarDados(dto.Nome, dto.GrupoMuscular);

        var exercicio = new Exercicio
        {
            Nome = nome,
            GrupoMuscular = grupoMuscular,
            UsuariaId = usuariaId
        };

        await _repository.AdicionarAsync(exercicio, cancellationToken);

        return ParaResposta(exercicio);
    }

    private static ExercicioRespostaDTO ParaResposta(Exercicio exercicio)
    {
        return new ExercicioRespostaDTO
    {
        Id = exercicio.Id,
        Nome = exercicio.Nome,
        GrupoMuscular = exercicio.GrupoMuscular
    };
    }

    public async Task<List<ExercicioRespostaDTO>> ListarAsync(
        int usuariaId,
        CancellationToken cancellationToken)
    {
        var exercicios = await _repository.ListarPorUsuariaAsync(
            usuariaId, cancellationToken);

        return exercicios.Select(ParaResposta).ToList();
    }

    public async Task<ExercicioRespostaDTO?> BuscarPorIdAsync(
        int exercicioId,
        int usuariaId,
        CancellationToken cancellationToken)
    {
        var exercicio = await _repository.BuscarPorIdEUsuariaAsync(
            exercicioId, usuariaId, cancellationToken);

        if (exercicio is null)
        {
        return null;
        }

        return ParaResposta(exercicio);
    }

    public async Task<(SituacaoMaiorCarga Situacao, MaiorCargaRespostaDTO? Dados)>
    ConsultarMaiorCargaAsync(
        int exercicioId,
        int usuariaId,
        CancellationToken cancellationToken)
   {
    var exercicio = await _repository.BuscarPorIdEUsuariaAsync(
        exercicioId, usuariaId, cancellationToken);

    if (exercicio is null)
    {
        return (SituacaoMaiorCarga.ExercicioIndisponivel, null);
    }

    var maiorCarga = await _repository.BuscarMaiorCargaAsync(
        exercicioId, usuariaId, cancellationToken);

    if (maiorCarga is null)
    {
        return (SituacaoMaiorCarga.SemRegistros, null);
    }

    var (cargaReal, dataRegistro) = maiorCarga.Value;

    var resposta = new MaiorCargaRespostaDTO
    {
        ExercicioId = exercicio.Id,
        NomeExercicio = exercicio.Nome,
        MaiorCarga = cargaReal,
        DataRegistro = DateTime.SpecifyKind(dataRegistro, DateTimeKind.Utc)
    };

    return (SituacaoMaiorCarga.Encontrada, resposta);
    }

    public async Task<ExercicioRespostaDTO?> EditarAsync(
        int exercicioId,
        int usuariaId,
        AtualizarExercicioDTO dto,
        CancellationToken cancellationToken)
    {
        var (nome, grupoMuscular) = ValidarDados(dto.Nome, dto.GrupoMuscular);

        bool atualizado = await _repository.AtualizarAsync(
            exercicioId, usuariaId, nome, grupoMuscular, cancellationToken);

        if (!atualizado)
        {
           return null;
        }

        return new ExercicioRespostaDTO
    {
        Id = exercicioId,
        Nome = nome,
        GrupoMuscular = grupoMuscular
    };
    }

    public async Task<ResultadoExclusaoExercicio> ExcluirAsync(
        int exercicioId,
        int usuariaId,
        CancellationToken cancellationToken)
    {
        bool excluido = await _repository.ExcluirSeSemTreinoAsync(
            exercicioId, usuariaId, cancellationToken);

        if (excluido)
        {
            return ResultadoExclusaoExercicio.Excluido;
        }

        var exercicio = await _repository.BuscarPorIdEUsuariaAsync(
            exercicioId, usuariaId, cancellationToken);

        return exercicio is null
            ? ResultadoExclusaoExercicio.NaoEncontrado
            : ResultadoExclusaoExercicio.VinculadoATreino;
    }

    private static (string Nome, string GrupoMuscular) ValidarDados(
        string? nome, string? grupoMuscular)
    {
        string nomeNormalizado = (nome ?? string.Empty).Trim();

        if (nomeNormalizado.Length < 2 || nomeNormalizado.Length > 60)
        {
            throw new ValidationException(
                "O nome do exercício deve ter entre 2 e 60 caracteres.");
        }

        string grupoInformado = (grupoMuscular ?? string.Empty).Trim();
        string? grupoPadronizado = Array.Find(
            GruposPermitidos,
            grupo => string.Equals(
                grupo, grupoInformado, StringComparison.OrdinalIgnoreCase));

        if (grupoPadronizado is null)
        {
            throw new ValidationException("O grupo muscular informado é inválido.");
        }

        return (nomeNormalizado, grupoPadronizado);
    }

}

public enum ResultadoExclusaoExercicio
{
    Excluido,
    NaoEncontrado,
    VinculadoATreino
}

public enum SituacaoMaiorCarga
{
    ExercicioIndisponivel,
    SemRegistros,
    Encontrada
}
