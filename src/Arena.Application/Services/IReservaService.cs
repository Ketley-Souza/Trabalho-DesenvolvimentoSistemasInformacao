using Arena.Domain.Entities;

namespace Arena.Application.Services;

/// <summary>
/// Casos de uso de reservas. Violações de regra lançam
/// <see cref="Arena.Domain.Exceptions.RegraNegocioException"/>.
/// </summary>
public interface IReservaService
{
    /// <summary>Reservas com a quadra carregada, ordenadas por início.</summary>
    Task<IReadOnlyList<Reserva>> ListarAsync(CancellationToken cancellationToken = default);

    /// <summary>A reserva com o id informado, ou null se não existir.</summary>
    Task<Reserva?> ObterAsync(int id, CancellationToken cancellationToken = default);

    Task<Reserva> CriarAsync(DadosReserva dados, CancellationToken cancellationToken = default);

    /// <summary>A reserva atualizada, ou null se não existir. Reserva já iniciada não pode ser editada.</summary>
    Task<Reserva?> AtualizarAsync(int id, DadosReserva dados, CancellationToken cancellationToken = default);

    /// <summary>True se excluiu; false se a reserva não existe. Reserva já iniciada pode ser excluída.</summary>
    Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken = default);
}
