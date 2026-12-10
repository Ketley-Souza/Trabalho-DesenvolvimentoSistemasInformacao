using Arena.Application.Services;
using Arena.Domain.Exceptions;
using Arena.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Arena.Web.Controllers;

public class ReservasController : Controller
{
    private const string FalhaAoSalvar =
        "Não foi possível salvar a reserva. Confira se a quadra ainda existe e tente de novo.";

    private readonly IReservaService _reservas;
    private readonly IQuadraService _quadras;
    private readonly TimeProvider _relogio;

    public ReservasController(IReservaService reservas, IQuadraService quadras, TimeProvider relogio)
    {
        _reservas = reservas;
        _quadras = quadras;
        _relogio = relogio;
    }

    private DateTime Agora => _relogio.GetLocalNow().DateTime;

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        return View(await CarregarAgendaAsync(new ReservaViewModel(), ct));
    }

    public async Task<IActionResult> Criar(int? quadraId, CancellationToken ct)
        => await Formulario(new ReservaViewModel { QuadraId = quadraId }, null, ct);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(ReservaViewModel model, CancellationToken ct)
        => await SalvarReservaAsync(model, false, ct);

    [HttpPost, ActionName(nameof(Index)), ValidateAntiForgeryToken]
    public async Task<IActionResult> CriarNaAgenda(ReservaViewModel model, CancellationToken ct)
        => await SalvarReservaAsync(model, true, ct);

    private async Task<IActionResult> SalvarReservaAsync(ReservaViewModel model, bool voltarParaAgenda, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _reservas.CriarAsync(model.ParaDados(), ct);
                TempData["Sucesso"] = "Reserva cadastrada.";
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, FalhaAoSalvar);
            }
        }

        return voltarParaAgenda
            ? View("Index", await CarregarAgendaAsync(model, ct))
            : await Formulario(model, null, ct);
    }

    public async Task<IActionResult> Editar(int id, CancellationToken ct)
    {
        var reserva = await _reservas.ObterAsync(id, ct);
        if (reserva is null)
        {
            return NotFound();
        }

        // O serviço também bloqueia; aqui só evitamos abrir um formulário que não poderá ser salvo.
        if (reserva.Inicio <= Agora)
        {
            TempData["Erro"] = "Uma reserva que já começou não pode ser editada.";
            return RedirectToAction(nameof(Index));
        }

        return await Formulario(ReservaViewModel.De(reserva), reserva.QuadraId, ct);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, ReservaViewModel model, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            try
            {
                if (await _reservas.AtualizarAsync(id, model.ParaDados(), ct) is null)
                {
                    return NotFound();
                }

                TempData["Sucesso"] = "Alterações salvas.";
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, FalhaAoSalvar);
                return await Formulario(model, model.QuadraId, ct);
            }
        }

        var reserva = await _reservas.ObterAsync(id, ct);
        return reserva is null ? NotFound() : await Formulario(model, reserva.QuadraId, ct);
    }

    public async Task<IActionResult> Excluir(int id, CancellationToken ct)
    {
        var reserva = await _reservas.ObterAsync(id, ct);
        return reserva is null ? NotFound() : View(reserva);
    }

    [HttpPost, ActionName("Excluir"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusao(int id, CancellationToken ct)
    {
        if (!await _reservas.ExcluirAsync(id, ct))
        {
            return NotFound();
        }

        TempData["Sucesso"] = "Reserva excluída.";
        return RedirectToAction(nameof(Index));
    }

    // Lista só quadras ativas, mais a quadra atual da reserva em edição (RN06).
    private async Task<IActionResult> Formulario(ReservaViewModel model, int? quadraAtualId, CancellationToken ct)
    {
        var quadras = await _quadras.ListarAsync(ct);
        var quadrasDisponiveis = quadras
            .Where(q => q.Ativa || q.Id == quadraAtualId)
            .ToArray();

        ViewBag.Quadras = quadrasDisponiveis
            .Select(q => new SelectListItem(
                $"{q.Nome} - {q.Tipo.Nome()} - {q.PrecoHora:C}/h{(q.Ativa ? "" : " (inativa)")}",
                q.Id.ToString()))
            .ToList();
        ViewData["QuadrasParaResumo"] = quadrasDisponiveis;

        return View("Formulario", model);
    }

    private async Task<ReservasIndexViewModel> CarregarAgendaAsync(ReservaViewModel novaReserva, CancellationToken ct)
    {
        var quadras = await _quadras.ListarAsync(ct);
        var reservas = await _reservas.ListarAsync(ct);

        return new ReservasIndexViewModel
        {
            Reservas = reservas,
            Quadras = quadras.Where(quadra => quadra.Ativa).ToArray(),
            NovaReserva = novaReserva,
            Agora = Agora
        };
    }
}
