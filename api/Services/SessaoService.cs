using System.ComponentModel.DataAnnotations;
using api.Dtos;
using api.Models;
using api.Repositories;

namespace api.Services;

public class SessaoService
{
    private readonly SessaoRepository _sessaoRepository;
    private readonly TreinoRepository _treinoRepository;

    public SessaoService(
        SessaoRepository sessaoRepository,
        TreinoRepository treinoRepository)
    {
        _sessaoRepository = sessaoRepository;
        _treinoRepository = treinoRepository;
    }

    public async Task<SessaoRespostaDTO?> CriarAsync(
        CriarSessaoDTO dto,
        int usuariaId,
        CancellationToken cancellationToken)
    {
        if (dto.TreinoId is not int treinoId || treinoId <= 0)
        {
            throw new ValidationException("Informe um ID de treino válido.");
        }

        if (dto.Registros is null)
        {
            throw new ValidationException("Informe a lista de registros.");
        }

        var treino = await _treinoRepository.BuscarPorIdEUsuariaAsync(
            treinoId, usuariaId, cancellationToken);

        if (treino is null)
        {
            return null;
        }

        var seriesPorId = treino.Series.ToDictionary(serie => serie.Id);
        var registrosInformados = new Dictionary<int, RegistroSerieDTO>();

        foreach (var registro in dto.Registros)
        {
            if (registro?.SerieTreinoId is not int serieId
                || !seriesPorId.ContainsKey(serieId))
            {
                throw new ValidationException(
                    "Cada registro deve indicar uma série ativa do treino selecionado.");
            }

            if (!registrosInformados.TryAdd(serieId, registro))
            {
                throw new ValidationException(
                    "Cada série pode ser informada apenas uma vez.");
            }

            ValidarValoresRealizados(registro.CargaReal, registro.RepeticoesReal);
        }

        var sessao = new Sessao
        {
            TreinoId = treino.Id,
            DataRealizacao = DateTime.UtcNow
        };

        foreach (var serie in treino.Series.OrderBy(serie => serie.Ordem))
        {
            registrosInformados.TryGetValue(serie.Id, out var registroInformado);

            sessao.Registros.Add(new RegistroSerie
            {
                SerieTreinoId = serie.Id,
                CargaReal = registroInformado?.CargaReal,
                RepeticoesReal = registroInformado?.RepeticoesReal
            });
        }

        await _sessaoRepository.AdicionarAsync(sessao, cancellationToken);

        return ParaResposta(
            sessao, treino.Nome, registro => seriesPorId[registro.SerieTreinoId]);
    }

    public async Task<SessaoRespostaDTO?> BuscarPorIdAsync(
        int sessaoId,
        int usuariaId,
        CancellationToken cancellationToken)
    {
        var sessao = await _sessaoRepository.BuscarPorIdEUsuariaAsync(
            sessaoId, usuariaId, cancellationToken);

        if (sessao is null)
        {
            return null;
        }

        return ParaResposta(
            sessao, sessao.Treino.Nome, registro => registro.SerieTreino);
    }

    private static SessaoRespostaDTO ParaResposta(
        Sessao sessao,
        string nomeTreino,
        Func<RegistroSerie, SerieTreino> obterSerie)
    {
        return new SessaoRespostaDTO
        {
            Id = sessao.Id,
            TreinoId = sessao.TreinoId,
            NomeTreino = nomeTreino,
            DataRealizacao = DateTime.SpecifyKind(
                sessao.DataRealizacao, DateTimeKind.Utc),
            Registros = sessao.Registros
                .Select(registro => ParaResposta(registro, obterSerie(registro)))
                .OrderBy(registro => registro.Ordem)
                .ThenBy(registro => registro.Id)
                .ToList()
        };
    }

    public async Task<RegistroSerieRespostaDTO?> AtualizarRegistroAsync(
    int sessaoId,
    int registroId,
    AtualizarRegistroSerieDTO dto,
    int usuariaId,
    CancellationToken cancellationToken)
    {

        ValidarValoresRealizados(dto.CargaReal, dto.RepeticoesReal);

        var registro = await _sessaoRepository.AtualizarRegistroAsync(
            sessaoId,
            registroId,
            usuariaId,
            dto.CargaReal,
            dto.RepeticoesReal,
            cancellationToken);

        if (registro is null)
        {
            return null;
        }

        return ParaResposta(registro, registro.SerieTreino);
    }

    private static void ValidarValoresRealizados(
        decimal? cargaReal,
        int? repeticoesReal)
    {
        if (cargaReal.HasValue != repeticoesReal.HasValue)
        {
            throw new ValidationException(
                "Preencha a carga e as repetições juntas ou deixe ambas em branco.");
        }

        if (cargaReal < 0)
        {
            throw new ValidationException(
                "A carga real deve ser maior ou igual a zero.");
        }

        if (repeticoesReal is < 1 or > 100)
        {
            throw new ValidationException(
                "As repetições realizadas devem estar entre 1 e 100.");
        }
    }

    private static RegistroSerieRespostaDTO ParaResposta(
        RegistroSerie registro,
        SerieTreino serie)
    {
        return new RegistroSerieRespostaDTO
        {
            Id = registro.Id,
            SerieTreinoId = registro.SerieTreinoId,
            Ordem = serie.Ordem,
            NomeExercicio = serie.Exercicio.Nome,
            CargaReal = registro.CargaReal,
            RepeticoesReal = registro.RepeticoesReal
        };
    }
}