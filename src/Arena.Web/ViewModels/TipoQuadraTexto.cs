using Arena.Domain.Enums;

namespace Arena.Web.ViewModels;

public static class TipoQuadraTexto
{
    public static string Nome(this TipoQuadra tipo) => tipo switch
    {
        TipoQuadra.Futsal => "Futsal",
        TipoQuadra.Volei => "Vôlei",
        TipoQuadra.BeachTennis => "Beach tennis",
        _ => tipo.ToString()
    };

    // Cor do piso usada no card quando não há imagem.
    public static string Cor(this TipoQuadra tipo) => tipo switch
    {
        TipoQuadra.Futsal => "bg-sky-700",
        TipoQuadra.Volei => "bg-orange-600",
        _ => "bg-amber-500"
    };
}
