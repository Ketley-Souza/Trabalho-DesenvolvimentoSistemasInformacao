using Arena.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Arena.Web.Controllers;

public class HomeController : Controller
{
    private readonly IQuadraService _quadras;

    public HomeController(IQuadraService quadras) => _quadras = quadras;

    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _quadras.ListarAsync(ct));

    public IActionResult Erro() => View();
}
