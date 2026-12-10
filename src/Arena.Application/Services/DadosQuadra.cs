using Arena.Domain.Enums;

namespace Arena.Application.Services;

/// <summary>
/// Dados informados pelo usuário para criar ou alterar uma quadra.
/// A validação acontece no <see cref="IQuadraService"/>.
/// </summary>
public sealed record DadosQuadra(
    string? Nome,
    TipoQuadra Tipo,
    decimal PrecoHora,
    int? Capacidade,
    TipoPiso? TipoPiso,
    TimeOnly? HorarioAbertura,
    TimeOnly? HorarioFechamento,
    bool Ativa,
    string? ImagemUrl);
