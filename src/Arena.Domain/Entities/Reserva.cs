namespace Arena.Domain.Entities;

/// <summary>
/// Reserva de uma quadra por um cliente. O fim da reserva não é gravado:
/// corresponde a <see cref="Inicio"/> mais <see cref="DuracaoHoras"/> horas.
/// </summary>
public class Reserva
{
    public int Id { get; set; }

    public int QuadraId { get; set; }

    /// <summary>Quadra reservada. Carregada pelo repositório para exibir o nome (RF03).</summary>
    public Quadra? Quadra { get; set; }

    public string NomeCliente { get; set; } = string.Empty;

    /// <summary>Início em hora local da arena, sem fuso horário.</summary>
    public DateTime Inicio { get; set; }

    /// <summary>Duração em horas inteiras, no mínimo 1 (RN04).</summary>
    public int DuracaoHoras { get; set; }

    /// <summary>Preço da hora × duração, calculado no servidor e nunca informado pelo usuário (RN05).</summary>
    public decimal ValorTotal { get; set; }
}
