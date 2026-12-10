using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Arena.Application.Services;
using Arena.Domain.Entities;
using Arena.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Arena.Web.ViewModels;

public class QuadraViewModel : IValidatableObject
{
    [Display(Name = "Nome")]
    [Required(ErrorMessage = "Informe o nome da quadra.")]
    [StringLength(80, ErrorMessage = "Use no máximo 80 caracteres.")]
    public string? Nome { get; set; }

    [Display(Name = "Tipo")]
    [Required(ErrorMessage = "Escolha o tipo da quadra.")]
    public TipoQuadra? Tipo { get; set; }

    [Display(Name = "Capacidade (pessoas)")]
    [Required(ErrorMessage = "Informe a capacidade da quadra.")]
    [Range(1, 1000, ErrorMessage = "A capacidade deve estar entre 1 e 1.000 pessoas.")]
    public int? Capacidade { get; set; }

    [Display(Name = "Tipo de piso")]
    [Required(ErrorMessage = "Escolha o tipo de piso.")]
    public TipoPiso? TipoPiso { get; set; }

    [Display(Name = "Abertura")]
    [Required(ErrorMessage = "Informe o horário de abertura.")]
    public TimeOnly? HorarioAbertura { get; set; }

    [Display(Name = "Fechamento")]
    [Required(ErrorMessage = "Informe o horário de fechamento.")]
    public TimeOnly? HorarioFechamento { get; set; }

    // Texto de propósito: em pt-BR o binder de decimal leria "80.50" como 8050.
    [Display(Name = "Preço por hora (R$)")]
    [Required(ErrorMessage = "Informe o preço por hora.")]
    [RegularExpression(@"^\s*(R\$\s*)?([0-9]{1,3}(\.[0-9]{3})+(,[0-9]{1,2})?|[0-9]{1,8}([.,][0-9]{1,2})?)\s*$",
        ErrorMessage = "Use apenas números, como 80 ou 80,50.")]
    public string? PrecoHora { get; set; }

    [Display(Name = "Quadra ativa (aceita novas reservas)")]
    public bool Ativa { get; set; } = true;

    [Display(Name = "Endereço da imagem (opcional)")]
    [StringLength(500, ErrorMessage = "Use no máximo 500 caracteres.")]
    public string? UrlImagem { get; set; }

    [BindNever]
    public string? ImagemUrl { get; set; }

    [Display(Name = "Foto da quadra")]
    public IFormFile? Foto { get; set; }

    public bool RemoverImagem { get; set; }

    // Chamar somente com o ModelState válido.
    public DadosQuadra ParaDados(string? imagemUrl) => new(
        Nome,
        Tipo!.Value,
        LerPreco(PrecoHora!),
        Capacidade!.Value,
        TipoPiso!.Value,
        HorarioAbertura!.Value,
        HorarioFechamento!.Value,
        Ativa,
        imagemUrl);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (HorarioAbertura.HasValue &&
            HorarioFechamento.HasValue &&
            HorarioFechamento.Value <= HorarioAbertura.Value)
        {
            yield return new ValidationResult(
                "O fechamento deve ser depois da abertura. Para fechar à meia-noite, use 23:59.",
                [nameof(HorarioFechamento)]);
        }
    }

    // Aceita "80", "80,50", "80.50", "R$ 80,00" e "1.200,00".
    private static decimal LerPreco(string texto)
    {
        var valor = texto.Replace("R$", string.Empty).Trim();

        if (valor.Contains(',') || System.Text.RegularExpressions.Regex.IsMatch(valor, @"^[0-9]{1,3}(\.[0-9]{3})+$"))
        {
            valor = valor.Replace(".", string.Empty);
        }

        return decimal.Parse(valor.Replace(',', '.'), CultureInfo.InvariantCulture);
    }

    public static QuadraViewModel De(Quadra quadra) => new()
    {
        Nome = quadra.Nome,
        Tipo = quadra.Tipo,
        Capacidade = quadra.Capacidade,
        TipoPiso = quadra.TipoPiso,
        HorarioAbertura = quadra.HorarioAbertura,
        HorarioFechamento = quadra.HorarioFechamento,
        PrecoHora = quadra.PrecoHora.ToString("0.00", CultureInfo.GetCultureInfo("pt-BR")),
        Ativa = quadra.Ativa,
        ImagemUrl = quadra.ImagemUrl
    };
}
