namespace Arena.Application.Services;

/// <summary>
/// Dados informados pelo usuário para criar ou alterar uma reserva.
/// Não há valor total: ele é sempre calculado pelo servidor (RN05).
/// </summary>
/// <param name="Inicio">Data e hora locais da arena, sem fuso horário.</param>
public sealed record DadosReserva(
    int QuadraId,
    string? NomeCliente,
    DateTime Inicio,
    int DuracaoHoras);
