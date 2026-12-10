using Arena.Domain.Entities;

namespace Arena.Domain.Repositories;

/// <summary>
/// Acesso a dados de reservas. Cada operação de escrita persiste imediatamente.
/// </summary>
public interface IReservaRepository
{
    /// <summary>Todas as reservas, com a quadra carregada, ordenadas por início.</summary>
    Task<IReadOnlyList<Reserva>> ListarAsync(CancellationToken cancellationToken = default);

    /// <summary>A reserva com o id informado (com a quadra carregada), ou null se não existir.</summary>
    Task<Reserva?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Indica se há outra reserva da mesma quadra que se sobreponha ao período [inicio, fim).
    /// Há conflito quando inicioExistente &lt; fim e fimExistente &gt; inicio, de modo que uma reserva
    /// pode começar exatamente quando outra termina (RN01).
    /// </summary>
    /// <param name="ignorarReservaId">Id da própria reserva, ignorado na edição.</param>
    Task<bool> ExisteConflitoAsync(
        int quadraId,
        DateTime inicio,
        DateTime fim,
        int? ignorarReservaId = null,
        CancellationToken cancellationToken = default);

    Task AdicionarAsync(Reserva reserva, CancellationToken cancellationToken = default);

    Task AtualizarAsync(Reserva reserva, CancellationToken cancellationToken = default);

    Task RemoverAsync(Reserva reserva, CancellationToken cancellationToken = default);
}
