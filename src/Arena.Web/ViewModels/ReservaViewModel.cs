using System.ComponentModel.DataAnnotations;
using Arena.Application.Services;
using Arena.Domain.Entities;

namespace Arena.Web.ViewModels;

public class ReservaViewModel
{
    [Display(Name = "Quadra")]
    [Required(ErrorMessage = "Escolha a quadra.")]
    public int? QuadraId { get; set; }

    [Display(Name = "Nome do cliente")]
    [Required(ErrorMessage = "Informe o nome do cliente.")]
    [StringLength(120, ErrorMessage = "Use no máximo 120 caracteres.")]
    public string? NomeCliente { get; set; }

    [Display(Name = "Data")]
    [Required(ErrorMessage = "Informe a data.")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateOnly? Data { get; set; }

    [Display(Name = "Hora de início")]
    [Required(ErrorMessage = "Informe a hora de início.")]
    [DisplayFormat(DataFormatString = "{0:HH:mm}", ApplyFormatInEditMode = true)]
    public TimeOnly? Hora { get; set; }

    [Display(Name = "Duração (horas)")]
    [Required(ErrorMessage = "Informe a duração.")]
    [Range(1, int.MaxValue, ErrorMessage = "A duração deve ser de pelo menos 1 hora.")]
    public int? DuracaoHoras { get; set; } = 1;

    // Chamar somente com o ModelState válido. O valor total não vem do formulário (RN05).
    public DadosReserva ParaDados() => new(
        QuadraId!.Value,
        NomeCliente,
        Data!.Value.ToDateTime(Hora!.Value),
        DuracaoHoras!.Value);

    public static ReservaViewModel De(Reserva reserva) => new()
    {
        QuadraId = reserva.QuadraId,
        NomeCliente = reserva.NomeCliente,
        Data = DateOnly.FromDateTime(reserva.Inicio),
        Hora = TimeOnly.FromDateTime(reserva.Inicio),
        DuracaoHoras = reserva.DuracaoHoras
    };
}
