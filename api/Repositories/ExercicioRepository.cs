using api.Data;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories;

public class ExercicioRepository
{
    private readonly AppDbContext _context;

    public ExercicioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(
        Exercicio exercicio,
        CancellationToken cancellationToken)
    {
        _context.Exercicios.Add(exercicio);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<List<Exercicio>> ListarPorUsuariaAsync(
        int usuariaId,
        CancellationToken cancellationToken)
    {
        return _context.Exercicios
            .AsNoTracking()
            .Where(exercicio => exercicio.UsuariaId == usuariaId)
            .OrderBy(exercicio => exercicio.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Exercicio?> BuscarPorIdEUsuariaAsync(
        int exercicioId,
        int usuariaId,
        CancellationToken cancellationToken)
    {
        return _context.Exercicios
            .AsNoTracking()
            .FirstOrDefaultAsync(
            exercicio => exercicio.Id == exercicioId
                && exercicio.UsuariaId == usuariaId,
                cancellationToken);
    }

    public async Task<bool> AtualizarAsync(
        int exercicioId,
        int usuariaId,
        string nome,
        string grupoMuscular,
        CancellationToken cancellationToken)
    {
        int linhasAfetadas = await _context.Exercicios
            .Where(exercicio => exercicio.Id == exercicioId
                && exercicio.UsuariaId == usuariaId)
            .ExecuteUpdateAsync(
                alteracoes => alteracoes
                    .SetProperty(exercicio => exercicio.Nome, nome)
                    .SetProperty(exercicio => exercicio.GrupoMuscular, grupoMuscular),
                cancellationToken);

        return linhasAfetadas > 0;
    }

    public async Task<bool> ExcluirSeSemTreinoAsync(
        int exercicioId,
        int usuariaId,
        CancellationToken cancellationToken)
    {
        int linhasAfetadas = await _context.Exercicios
            .Where(exercicio => exercicio.Id == exercicioId
                && exercicio.UsuariaId == usuariaId
                && !exercicio.Series.Any())
            .ExecuteDeleteAsync(cancellationToken);

        return linhasAfetadas > 0;
    }
}