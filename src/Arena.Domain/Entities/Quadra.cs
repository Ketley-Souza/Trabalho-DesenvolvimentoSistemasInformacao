using Arena.Domain.Enums;

namespace Arena.Domain.Entities;

/// <summary>
/// Quadra que pode ser reservada. As regras de validação ficam na camada de serviço.
/// </summary>
public class Quadra
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public TipoQuadra Tipo { get; set; }

    // These details stay nullable for existing rows; new and edited records are validated by the service.
    public int? Capacidade { get; set; }

    public TipoPiso? TipoPiso { get; set; }

    public TimeOnly? HorarioAbertura { get; set; }

    public TimeOnly? HorarioFechamento { get; set; }

    /// <summary>Preço de uma hora de uso. Deve ser maior que zero (RN04).</summary>
    public decimal PrecoHora { get; set; }

    /// <summary>Quadra inativa não aceita novas reservas (RN06).</summary>
    public bool Ativa { get; set; } = true;

    /// <summary>URL http/https ou caminho local de uma imagem da quadra.</summary>
    public string? ImagemUrl { get; set; }
}
