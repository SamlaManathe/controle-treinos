using System.ComponentModel.DataAnnotations;
using api.Dtos;
using api.Repositories;

namespace api.Services;

public class HistoricoService(SessaoRepository repository)
{
    public async Task<List<HistoricoRespostaDTO>> ConsultarAsync(
        ConsultarHistoricoDTO dto, int usuariaId, CancellationToken cancellationToken)
    {
        if (dto.DataInicio is null || dto.DataFim is null || dto.DataInicio.Value.Date > dto.DataFim.Value.Date)
            throw new ValidationException("dataInicio deve ser anterior ou igual a dataFim.");

        var agrupamento = dto.Agrupamento.Trim().ToLowerInvariant();
        if (agrupamento is not ("semana" or "mes" or "mês"))
            throw new ValidationException("agrupamento deve ser semana ou mes.");
        bool semanal = agrupamento == "semana";
        var inicio = dto.DataInicio.Value.Date;
        var fim = dto.DataFim.Value.Date;
        // Evita overflow ao calcular o limite exclusivo e o fim dos grupos.
        if (fim.Year == 9999)
            throw new ValidationException("dataFim deve ser anterior ao ano 9999.");

        var sessoes = await repository.ListarPorPeriodoAsync(
            usuariaId, inicio, fim.AddDays(1), cancellationToken);

        DateTime InicioGrupo(DateTime data) => semanal
            ? data.Date.AddDays(-((int)data.DayOfWeek + 6) % 7)
            : new DateTime(data.Year, data.Month, 1);

        return sessoes.GroupBy(s => InicioGrupo(s.DataRealizacao))
            .OrderBy(g => g.Key)
            .Select(g => new HistoricoRespostaDTO
            {
                DataInicio = g.Key,
                DataFim = semanal ? g.Key.AddDays(6) : g.Key.AddMonths(1).AddDays(-1),
                QuantidadeSessoes = g.Count(),
                MaiorCarga = g.SelectMany(s => s.Registros)
                    .Where(r => r.CargaReal.HasValue && r.RepeticoesReal.HasValue)
                    .Select(r => r.CargaReal).Max()
            }).ToList();
    }
}
