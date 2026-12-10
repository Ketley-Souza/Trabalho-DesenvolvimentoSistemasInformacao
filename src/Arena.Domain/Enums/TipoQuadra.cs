using System.ComponentModel.DataAnnotations;

namespace Arena.Domain.Enums;

/// <summary>
/// Modalidades de quadra oferecidas pela arena.
/// No banco o valor é gravado pelo nome (Futsal, Volei, BeachTennis).
/// </summary>
public enum TipoQuadra
{
    [Display(Name = "Futsal")]
    Futsal = 1,

    [Display(Name = "Vôlei")]
    Volei = 2,

    [Display(Name = "Beach tennis")]
    BeachTennis = 3
}
