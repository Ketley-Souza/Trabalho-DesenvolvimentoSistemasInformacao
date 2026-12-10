using System.ComponentModel.DataAnnotations;
using Arena.Domain.Entities;

namespace Arena.Web.Dtos;

// Entrada do POST e do PUT. Não há valor total: o servidor calcula (RN05).
// Nome vazio e duração menor que 1 são validados pelo serviço.
public class ReservaRequest
{
    [Required(ErrorMessage = "Informe o quadraId.")]
    public int? QuadraId { get; set; }

    public string? NomeCliente { get; set; }

    [Required(ErrorMessage = "Informe o inicio.")]
    public DateTime? Inicio { get; set; }

    [Required(ErrorMessage = "Informe a duracaoHoras.")]
    public int? DuracaoHoras { get; set; }
}

public record ReservaResponse(
    int Id,
    int QuadraId,
    string? QuadraNome,
    string NomeCliente,
    DateTime Inicio,
    int DuracaoHoras,
    decimal ValorTotal)
{
    public static ReservaResponse De(Reserva r) => new(
        r.Id, r.QuadraId, r.Quadra?.Nome, r.NomeCliente, r.Inicio, r.DuracaoHoras, r.ValorTotal);
}
