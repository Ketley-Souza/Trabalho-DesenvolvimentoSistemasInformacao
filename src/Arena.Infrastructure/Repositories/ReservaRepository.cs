using Arena.Domain.Entities;
using Arena.Domain.Repositories;
using Arena.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Arena.Infrastructure.Repositories;

public class ReservaRepository : IReservaRepository
{
    private readonly ArenaDbContext _context;

    public ReservaRepository(ArenaDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Reserva>> ListarAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Reservas
            .AsNoTracking()
            .Include(r => r.Quadra)
            .OrderBy(r => r.Inicio)
            .ThenBy(r => r.Id)
            .ToListAsync(cancellationToken);
    }

    // Retorna a entidade rastreada pelo contexto; alterá-la e chamar AtualizarAsync persiste a mudança.
    public Task<Reserva?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Reservas
            .Include(r => r.Quadra)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public Task<bool> ExisteConflitoAsync(
        int quadraId,
        DateTime inicio,
        DateTime fim,
        int? ignorarReservaId = null,
        CancellationToken cancellationToken = default)
    {
        if (fim <= inicio)
        {
            throw new ArgumentException("O fim deve ser posterior ao início.", nameof(fim));
        }

        // Conflito: inicioExistente < fim && fimExistente > inicio (RN01).
        var consulta = _context.Reservas
            .Where(r => r.QuadraId == quadraId
                        && r.Inicio < fim
                        && r.Inicio.AddHours(r.DuracaoHoras) > inicio);

        if (ignorarReservaId.HasValue)
        {
            var idIgnorado = ignorarReservaId.Value;
            consulta = consulta.Where(r => r.Id != idIgnorado);
        }

        return consulta.AnyAsync(cancellationToken);
    }

    public async Task AdicionarAsync(Reserva reserva, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reserva);

        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AtualizarAsync(Reserva reserva, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reserva);

        if (_context.Entry(reserva).State == EntityState.Detached)
        {
            _context.Entry(reserva).State = EntityState.Modified;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoverAsync(Reserva reserva, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reserva);

        _context.Reservas.Remove(reserva);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
