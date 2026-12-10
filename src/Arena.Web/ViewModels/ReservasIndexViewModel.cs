using Arena.Domain.Entities;

namespace Arena.Web.ViewModels;

public sealed class ReservasIndexViewModel
{
    public IReadOnlyList<Reserva> Reservas { get; init; } = [];

    public IReadOnlyList<Quadra> Quadras { get; init; } = [];

    public ReservaViewModel NovaReserva { get; init; } = new();

    public DateTime Agora { get; init; }
}
