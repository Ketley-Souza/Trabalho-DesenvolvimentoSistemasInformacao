using System.ComponentModel.DataAnnotations;

namespace Arena.Domain.Enums;

public enum TipoPiso
{
    [Display(Name = "Grama sintética")]
    GramaSintetica = 1,

    [Display(Name = "Areia")]
    Areia = 2,

    [Display(Name = "Madeira")]
    Madeira = 3,

    [Display(Name = "Concreto")]
    Concreto = 4,

    [Display(Name = "Emborrachado")]
    Emborrachado = 5
}
