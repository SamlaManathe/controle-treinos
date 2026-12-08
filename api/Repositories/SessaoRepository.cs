using api.Data;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories;

public class SessaoRepository
{
    private readonly AppDbContext _context;

    public SessaoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(
        Sessao sessao,
        CancellationToken cancellationToken)
    {
        _context.Sessoes.Add(sessao);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<Sessao?> BuscarPorIdEUsuariaAsync(
    int sessaoId,
    int usuariaId,
    CancellationToken cancellationToken)
    {

        return _context.Sessoes
            .AsNoTracking()
            .Include(sessao => sessao.Treino)
            .Include(sessao => sessao.Registros)
                .ThenInclude(registro => registro.SerieTreino)
                .ThenInclude(serie => serie.Exercicio)
            .FirstOrDefaultAsync(
                sessao => sessao.Id == sessaoId
                    && sessao.Treino.UsuariaId == usuariaId,
                cancellationToken);
    }

    public async Task<RegistroSerie?> AtualizarRegistroAsync(
    int sessaoId,
    int registroId,
    int usuariaId,
    decimal? cargaReal,
    int? repeticoesReal,
    CancellationToken cancellationToken)
    {

        var registro = await _context.RegistrosSerie
            .Include(registro => registro.SerieTreino)
                .ThenInclude(serie => serie.Exercicio)
            .FirstOrDefaultAsync(
                registro => registro.Id == registroId
                    && registro.SessaoId == sessaoId
                    && registro.Sessao.Treino.UsuariaId == usuariaId,
                cancellationToken);

        if (registro is null)
        {
            return null;
        }

        registro.CargaReal = cargaReal;
        registro.RepeticoesReal = repeticoesReal;

        var entrada = _context.Entry(registro);
        entrada.Property(item => item.CargaReal).IsModified = true;
        entrada.Property(item => item.RepeticoesReal).IsModified = true;

        await _context.SaveChangesAsync(cancellationToken);
        return registro;
    }


    public Task<List<Sessao>> ListarPorUsuariaAsync(
        int usuariaId,
        CancellationToken cancellationToken)
    {
        return _context.Sessoes
            .AsNoTracking()
            .Include(sessao => sessao.Treino)
            .Include(sessao => sessao.Registros)
                .ThenInclude(registro => registro.SerieTreino)
                .ThenInclude(serie => serie.Exercicio)
            .Where(sessao => sessao.Treino.UsuariaId == usuariaId)
            .OrderByDescending(sessao => sessao.DataRealizacao)
            .ToListAsync(cancellationToken);
    }
    public Task<List<Sessao>> ListarPorPeriodoAsync(
        int usuariaId, DateTime inicio, DateTime fimExclusivo,
        CancellationToken cancellationToken)
    {
        return _context.Sessoes.AsNoTracking()
            .Where(s => s.Treino.UsuariaId == usuariaId
                && s.DataRealizacao >= inicio && s.DataRealizacao < fimExclusivo)
            .Include(s => s.Registros)
            .ToListAsync(cancellationToken);
    }
}