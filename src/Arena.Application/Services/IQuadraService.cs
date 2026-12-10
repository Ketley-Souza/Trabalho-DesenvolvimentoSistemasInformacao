using Arena.Domain.Entities;

namespace Arena.Application.Services;

/// <summary>
/// Casos de uso de quadras. Violações de regra lançam
/// <see cref="Arena.Domain.Exceptions.RegraNegocioException"/>.
/// </summary>
public interface IQuadraService
{
    Task<IReadOnlyList<Quadra>> ListarAsync(CancellationToken cancellationToken = default);

    /// <summary>A quadra com o id informado, ou null se não existir.</summary>
    Task<Quadra?> ObterAsync(int id, CancellationToken cancellationToken = default);

    Task<Quadra> CriarAsync(DadosQuadra dados, CancellationToken cancellationToken = default);

    /// <summary>A quadra atualizada, ou null se não existir.</summary>
    Task<Quadra?> AtualizarAsync(int id, DadosQuadra dados, CancellationToken cancellationToken = default);

    /// <summary>True se excluiu; false se a quadra não existe. Falha se houver reservas (RN03).</summary>
    Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken = default);
}
