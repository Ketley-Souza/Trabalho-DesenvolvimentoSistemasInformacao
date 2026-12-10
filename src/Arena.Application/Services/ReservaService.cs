using Arena.Domain.Entities;
using Arena.Domain.Exceptions;
using Arena.Domain.Repositories;

namespace Arena.Application.Services;

public class ReservaService : IReservaService
{
    private const int NomeClienteTamanhoMaximo = 120;
    private const decimal ValorTotalMaximo = QuadraService.PrecoHoraMaximo;

    private readonly IReservaRepository _reservas;
    private readonly IQuadraRepository _quadras;
    private readonly TimeProvider _relogio;

    public ReservaService(IReservaRepository reservas, IQuadraRepository quadras, TimeProvider relogio)
    {
        _reservas = reservas;
        _quadras = quadras;
        _relogio = relogio;
    }

    public Task<IReadOnlyList<Reserva>> ListarAsync(CancellationToken cancellationToken = default)
    {
        return _reservas.ListarAsync(cancellationToken);
    }

    public Task<Reserva?> ObterAsync(int id, CancellationToken cancellationToken = default)
    {
        return _reservas.ObterPorIdAsync(id, cancellationToken);
    }

    public async Task<Reserva> CriarAsync(DadosReserva dados, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dados);

        var (nomeCliente, inicio) = ValidarEntrada(dados);

        var quadra = await ObterQuadraAsync(dados.QuadraId, cancellationToken);

        // RN06: quadra inativa não aceita novas reservas.
        if (!quadra.Ativa)
        {
            throw new RegraNegocioException("A quadra está inativa e não aceita novas reservas.");
        }

        var fim = CalcularFim(inicio, dados.DuracaoHoras);
        ValidarHorarioFuncionamento(quadra, inicio, fim);
        var valorTotal = CalcularValorTotal(quadra.PrecoHora, dados.DuracaoHoras);

        await GarantirSemConflitoAsync(quadra.Id, inicio, fim, null, cancellationToken);

        var reserva = new Reserva
        {
            QuadraId = quadra.Id,
            Quadra = quadra,
            NomeCliente = nomeCliente,
            Inicio = inicio,
            DuracaoHoras = dados.DuracaoHoras,
            ValorTotal = valorTotal
        };

        await _reservas.AdicionarAsync(reserva, cancellationToken);
        return reserva;
    }

    public async Task<Reserva?> AtualizarAsync(int id, DadosReserva dados, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dados);

        var reserva = await _reservas.ObterPorIdAsync(id, cancellationToken);
        if (reserva is null)
        {
            return null;
        }

        // Reserva que já começou não pode ser editada (pode ser excluída).
        if (reserva.Inicio <= Agora())
        {
            throw new RegraNegocioException("Uma reserva que já começou não pode ser editada.");
        }

        var (nomeCliente, inicio) = ValidarEntrada(dados);

        var quadra = await ObterQuadraAsync(dados.QuadraId, cancellationToken);

        // RN06: não se pode mover a reserva para uma quadra inativa.
        // Manter a mesma quadra, mesmo inativa, é permitido.
        if (!quadra.Ativa && quadra.Id != reserva.QuadraId)
        {
            throw new RegraNegocioException("A quadra está inativa e não aceita novas reservas.");
        }

        var fim = CalcularFim(inicio, dados.DuracaoHoras);
        ValidarHorarioFuncionamento(quadra, inicio, fim);

        // RN05: o valor só é recalculado se a base do cálculo mudou (quadra ou duração).
        // Assim, corrigir o nome ou o horário não reprecifica uma reserva por um aumento posterior de preço.
        var recalcular = reserva.QuadraId != quadra.Id || reserva.DuracaoHoras != dados.DuracaoHoras;
        var valorTotal = recalcular
            ? CalcularValorTotal(quadra.PrecoHora, dados.DuracaoHoras)
            : reserva.ValorTotal;

        // RN01: ignora a própria reserva ao procurar conflitos.
        await GarantirSemConflitoAsync(quadra.Id, inicio, fim, reserva.Id, cancellationToken);

        reserva.QuadraId = quadra.Id;
        reserva.Quadra = quadra;
        reserva.NomeCliente = nomeCliente;
        reserva.Inicio = inicio;
        reserva.DuracaoHoras = dados.DuracaoHoras;
        reserva.ValorTotal = valorTotal;

        await _reservas.AtualizarAsync(reserva, cancellationToken);
        return reserva;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken = default)
    {
        var reserva = await _reservas.ObterPorIdAsync(id, cancellationToken);
        if (reserva is null)
        {
            return false;
        }

        await _reservas.RemoverAsync(reserva, cancellationToken);
        return true;
    }

    private DateTime Agora()
    {
        return _relogio.GetLocalNow().DateTime;
    }

    // Valida os campos informados pelo usuário (RN02 e RN04) e devolve os valores já normalizados.
    private (string NomeCliente, DateTime Inicio) ValidarEntrada(DadosReserva dados)
    {
        var nomeCliente = dados.NomeCliente?.Trim();

        if (string.IsNullOrEmpty(nomeCliente))
        {
            throw new RegraNegocioException("O nome do cliente é obrigatório.");
        }

        if (nomeCliente.Length > NomeClienteTamanhoMaximo)
        {
            throw new RegraNegocioException(
                $"O nome do cliente deve ter no máximo {NomeClienteTamanhoMaximo} caracteres.");
        }

        // RN04: a duração mínima é de 1 hora.
        if (dados.DuracaoHoras < 1)
        {
            throw new RegraNegocioException("A duração deve ser de pelo menos 1 hora.");
        }

        // A coluna é "timestamp without time zone": horário com Z (UTC) seria interpretado de forma errada.
        if (dados.Inicio.Kind == DateTimeKind.Utc)
        {
            throw new RegraNegocioException("Informe a data e a hora sem fuso horário (sem o sufixo Z).");
        }

        var inicio = DateTime.SpecifyKind(dados.Inicio, DateTimeKind.Unspecified);

        // RN02: não é possível reservar (nem mover uma reserva) para o passado.
        if (inicio < Agora())
        {
            throw new RegraNegocioException("A reserva não pode começar em uma data ou hora passada.");
        }

        return (nomeCliente, inicio);
    }

    private async Task<Quadra> ObterQuadraAsync(int quadraId, CancellationToken cancellationToken)
    {
        return await _quadras.ObterPorIdAsync(quadraId, cancellationToken)
               ?? throw new RegraNegocioException("A quadra informada não existe.");
    }

    // RN01: não pode haver duas reservas sobrepostas na mesma quadra.
    // Uma reserva pode começar exatamente quando outra termina.
    private async Task GarantirSemConflitoAsync(
        int quadraId,
        DateTime inicio,
        DateTime fim,
        int? ignorarReservaId,
        CancellationToken cancellationToken)
    {
        if (await _reservas.ExisteConflitoAsync(quadraId, inicio, fim, ignorarReservaId, cancellationToken))
        {
            throw new RegraNegocioException("Já existe uma reserva para esta quadra neste horário.");
        }
    }

    private static DateTime CalcularFim(DateTime inicio, int duracaoHoras)
    {
        if ((DateTime.MaxValue - inicio).TotalHours < duracaoHoras)
        {
            throw new RegraNegocioException("A duração informada é longa demais.");
        }

        return inicio.AddHours(duracaoHoras);
    }

    private static void ValidarHorarioFuncionamento(Quadra quadra, DateTime inicio, DateTime fim)
    {
        if (!quadra.HorarioAbertura.HasValue || !quadra.HorarioFechamento.HasValue)
        {
            return;
        }

        var inicioDoDia = TimeOnly.FromDateTime(inicio);
        var fimDoDia = TimeOnly.FromDateTime(fim);
        if (inicio.Date != fim.Date ||
            inicioDoDia < quadra.HorarioAbertura.Value ||
            fimDoDia > quadra.HorarioFechamento.Value)
        {
            throw new RegraNegocioException(
                $"A reserva deve ocorrer entre {quadra.HorarioAbertura.Value:HH\\:mm} e " +
                $"{quadra.HorarioFechamento.Value:HH\\:mm}.");
        }
    }

    // RN05: valor total = preço da hora × duração, sempre calculado no servidor.
    private static decimal CalcularValorTotal(decimal precoHora, int duracaoHoras)
    {
        var valorTotal = decimal.Round(precoHora * duracaoHoras, 2);

        if (valorTotal > ValorTotalMaximo)
        {
            throw new RegraNegocioException("O valor total da reserva excede o limite permitido.");
        }

        return valorTotal;
    }
}
