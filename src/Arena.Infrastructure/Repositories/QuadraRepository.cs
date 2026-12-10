using Arena.Domain.Entities;
using Arena.Domain.Repositories;
using Arena.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Arena.Infrastructure.Repositories;

public class QuadraRepository : IQuadraRepository
{
    private readonly ArenaDbContext _context;

    public QuadraRepository(ArenaDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Quadra>> ListarAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Quadras
            .AsNoTracking()
            .OrderBy(q => q.Nome)
            .ToListAsync(cancellationToken);
    }

    // Retorna a entidade rastreada pelo contexto; alterá-la e chamar AtualizarAsync persiste a mudança.
    public Task<Quadra?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Quadras.FirstOrDefaultAsync(q => q.Id == id, cancellationToken);
    }

    public Task<bool> PossuiReservasAsync(int quadraId, CancellationToken cancellationToken = default)
    {
        return _context.Reservas.AnyAsync(r => r.QuadraId == quadraId, cancellationToken);
    }

    public async Task AdicionarAsync(Quadra quadra, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(quadra);

        _context.Quadras.Add(quadra);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AtualizarAsync(Quadra quadra, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(quadra);

        if (_context.Entry(quadra).State == EntityState.Detached)
        {
            _context.Quadras.Update(quadra);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoverAsync(Quadra quadra, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(quadra);

        _context.Quadras.Remove(quadra);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
