using Arena.Application.Services;
using Arena.Domain.Exceptions;
using Arena.Web.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Arena.Web.Controllers.Api;

[ApiController]
[Route("api/reservas")]
[Produces("application/json")]
public class ReservasApiController : ControllerBase
{
    private readonly IReservaService _reservas;

    public ReservasApiController(IReservaService reservas) => _reservas = reservas;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservaResponse>>> Listar(CancellationToken ct)
        => Ok((await _reservas.ListarAsync(ct)).Select(ReservaResponse.De));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReservaResponse>> Obter(int id, CancellationToken ct)
    {
        var reserva = await _reservas.ObterAsync(id, ct);
        return reserva is null ? NaoEncontrada() : Ok(ReservaResponse.De(reserva));
    }

    [HttpPost]
    public async Task<ActionResult<ReservaResponse>> Criar(ReservaRequest request, CancellationToken ct)
    {
        try
        {
            var reserva = await _reservas.CriarAsync(ParaDados(request), ct);
            return CreatedAtAction(nameof(Obter), new { id = reserva.Id }, ReservaResponse.De(reserva));
        }
        catch (RegraNegocioException ex)
        {
            return RegraViolada(ex.Message);
        }
        catch (DbUpdateException)
        {
            return RegraViolada("Não foi possível salvar a reserva. Confira se a quadra ainda existe.");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ReservaResponse>> Atualizar(int id, ReservaRequest request, CancellationToken ct)
    {
        try
        {
            var reserva = await _reservas.AtualizarAsync(id, ParaDados(request), ct);
            return reserva is null ? NaoEncontrada() : Ok(ReservaResponse.De(reserva));
        }
        catch (RegraNegocioException ex)
        {
            return RegraViolada(ex.Message);
        }
        catch (DbUpdateException)
        {
            return RegraViolada("Não foi possível salvar a reserva. Confira se a quadra ainda existe.");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id, CancellationToken ct)
        => await _reservas.ExcluirAsync(id, ct) ? Ok() : NaoEncontrada();

    // Chamado só depois da validação automática do [ApiController].
    private static DadosReserva ParaDados(ReservaRequest r)
        => new(r.QuadraId!.Value, r.NomeCliente, r.Inicio!.Value, r.DuracaoHoras!.Value);

    private ObjectResult RegraViolada(string mensagem)
        => Problem(detail: mensagem, statusCode: StatusCodes.Status400BadRequest);

    private ObjectResult NaoEncontrada()
        => Problem(detail: "Reserva não encontrada.", statusCode: StatusCodes.Status404NotFound);
}
