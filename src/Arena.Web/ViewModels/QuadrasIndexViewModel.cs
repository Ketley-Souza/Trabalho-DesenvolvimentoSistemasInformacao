using Arena.Domain.Entities;

namespace Arena.Web.ViewModels;

public sealed record QuadrasIndexViewModel(
    IReadOnlyList<Quadra> Quadras,
    QuadraViewModel Formulario);
