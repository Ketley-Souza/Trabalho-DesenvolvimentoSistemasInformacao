using Arena.Domain.Enums;

namespace Arena.Web.ViewModels;

public static class TipoPisoTexto
{
    public static string Nome(this TipoPiso tipoPiso) => tipoPiso switch
    {
        TipoPiso.GramaSintetica => "Grama sintética",
        TipoPiso.Areia => "Areia",
        TipoPiso.Madeira => "Madeira",
        TipoPiso.Concreto => "Concreto",
        TipoPiso.Emborrachado => "Emborrachado",
        _ => tipoPiso.ToString()
    };
}
