using Arena.Domain.Entities;

namespace Arena.Domain.Repositories;

/// <summary>
/// Acesso a dados de quadras. Cada operação de escrita persiste imediatamente.
/// </summary>
public interface IQuadraRepository
{
    /// <summary>Todas as quadras, ordenadas por nome.</summary>
    Task<IReadOnlyList<Quadra>> ListarAsync(CancellationToken cancellationToken = default);

    /// <summary>A quadra com o id informado, ou null se não existir.</summary>
    Task<Quadra?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Indica se existe alguma reserva da quadra (base da RN03).</summary>
    Task<bool> PossuiReservasAsync(int quadraId, CancellationToken cancellationToken = default);

    Task AdicionarAsync(Quadra quadra, CancellationToken cancellationToken = default);

    Task AtualizarAsync(Quadra quadra, CancellationToken cancellationToken = default);

    Task RemoverAsync(Quadra quadra, CancellationToken cancellationToken = default);
}
