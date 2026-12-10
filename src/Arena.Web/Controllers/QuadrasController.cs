using Arena.Application.Services;
using Arena.Domain.Exceptions;
using Arena.Web.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Arena.Web.Controllers;

public class QuadrasController : Controller
{
    private const long TamanhoMaximoImagem = 5 * 1024 * 1024;
    private const long TamanhoMaximoRequisicao = 30 * 1024 * 1024;
    private const string CaminhoImagemQuadra = "/uploads/quadras/";
    private static readonly byte[] AssinaturaPng = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private readonly IQuadraService _quadras;
    private readonly IWebHostEnvironment _ambiente;

    public QuadrasController(IQuadraService quadras, IWebHostEnvironment ambiente)
    {
        _quadras = quadras;
        _ambiente = ambiente;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await CriarIndexViewModelAsync(new QuadraViewModel(), ct));

    public IActionResult Criar() => RedirectToAction(nameof(Index));

    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(TamanhoMaximoRequisicao)]
    [RequestFormLimits(MultipartBodyLengthLimit = TamanhoMaximoRequisicao)]
    public async Task<IActionResult> Criar(QuadraViewModel model, CancellationToken ct)
    {
        if (ValidarEscolhaDeImagem(model, edicao: false) && ModelState.IsValid)
        {
            var imagemEnviada = await SalvarImagemAsync(model.Foto, ct);
            if (TemArquivo(model.Foto) && imagemEnviada is null)
            {
                return View("Index", await CriarIndexViewModelAsync(model, ct));
            }

            try
            {
                var imagemUrl = imagemEnviada ?? model.UrlImagem;
                await _quadras.CriarAsync(model.ParaDados(imagemUrl), ct);
                TempData["Sucesso"] = "Quadra cadastrada.";
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ExcluirImagemGerenciada(imagemEnviada);
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        return View("Index", await CriarIndexViewModelAsync(model, ct));
    }

    public async Task<IActionResult> Editar(int id, CancellationToken ct)
    {
        var quadra = await _quadras.ObterAsync(id, ct);
        return quadra is null ? NotFound() : View("Formulario", QuadraViewModel.De(quadra));
    }

    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(TamanhoMaximoRequisicao)]
    [RequestFormLimits(MultipartBodyLengthLimit = TamanhoMaximoRequisicao)]
    public async Task<IActionResult> Editar(int id, QuadraViewModel model, CancellationToken ct)
    {
        var quadraAtual = await _quadras.ObterAsync(id, ct);
        if (quadraAtual is null)
        {
            return NotFound();
        }

        model.ImagemUrl = quadraAtual.ImagemUrl;
        var imagemAnterior = quadraAtual.ImagemUrl;

        if (ValidarEscolhaDeImagem(model, edicao: true) && ModelState.IsValid)
        {
            var imagemEnviada = await SalvarImagemAsync(model.Foto, ct);
            if (TemArquivo(model.Foto) && imagemEnviada is null)
            {
                return View("Formulario", model);
            }

            var novaImagemUrl = imagemEnviada
                                ?? (model.RemoverImagem
                                    ? null
                                    : string.IsNullOrWhiteSpace(model.UrlImagem)
                                        ? quadraAtual.ImagemUrl
                                        : model.UrlImagem);

            try
            {
                if (await _quadras.AtualizarAsync(id, model.ParaDados(novaImagemUrl), ct) is null)
                {
                    ExcluirImagemGerenciada(imagemEnviada);
                    return NotFound();
                }

                if (!string.Equals(imagemAnterior, novaImagemUrl, StringComparison.Ordinal))
                {
                    ExcluirImagemGerenciada(imagemAnterior);
                }

                TempData["Sucesso"] = "Alterações salvas.";
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ExcluirImagemGerenciada(imagemEnviada);
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        return View("Formulario", model);
    }

    public async Task<IActionResult> Excluir(int id, CancellationToken ct)
    {
        var quadra = await _quadras.ObterAsync(id, ct);
        return quadra is null ? NotFound() : View(quadra);
    }

    [HttpPost, ActionName("Excluir"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusao(int id, CancellationToken ct)
    {
        var quadra = await _quadras.ObterAsync(id, ct);

        try
        {
            if (!await _quadras.ExcluirAsync(id, ct))
            {
                return NotFound();
            }

            ExcluirImagemGerenciada(quadra?.ImagemUrl);
            TempData["Sucesso"] = "Quadra excluída.";
        }
        catch (RegraNegocioException ex)
        {
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<QuadrasIndexViewModel> CriarIndexViewModelAsync(
        QuadraViewModel formulario,
        CancellationToken ct)
    {
        return new QuadrasIndexViewModel(await _quadras.ListarAsync(ct), formulario);
    }

    private bool ValidarEscolhaDeImagem(QuadraViewModel model, bool edicao)
    {
        var temArquivo = TemArquivo(model.Foto);
        var temUrl = !string.IsNullOrWhiteSpace(model.UrlImagem);

        if (temArquivo && temUrl)
        {
            ModelState.AddModelError(nameof(model.UrlImagem), "Envie uma foto ou informe um endereço, não os dois.");
        }

        if (temUrl &&
            (!Uri.TryCreate(model.UrlImagem?.Trim(), UriKind.Absolute, out var url) ||
             (url.Scheme != Uri.UriSchemeHttp && url.Scheme != Uri.UriSchemeHttps)))
        {
            ModelState.AddModelError(nameof(model.UrlImagem), "Informe um endereço de imagem http ou https válido.");
        }

        if (temArquivo && model.RemoverImagem)
        {
            ModelState.AddModelError(nameof(model.RemoverImagem), "Não é possível enviar e remover uma foto ao mesmo tempo.");
        }

        if (model.RemoverImagem && temUrl)
        {
            ModelState.AddModelError(nameof(model.UrlImagem), "Remova a foto atual ou informe um novo endereço.");
        }

        if (!edicao && model.RemoverImagem)
        {
            ModelState.AddModelError(nameof(model.RemoverImagem), "Não há foto atual para remover.");
        }

        return ModelState.IsValid;
    }

    private async Task<string?> SalvarImagemAsync(IFormFile? imagem, CancellationToken ct)
    {
        if (!TemArquivo(imagem))
        {
            return null;
        }

        if (imagem!.Length > TamanhoMaximoImagem)
        {
            ModelState.AddModelError(nameof(QuadraViewModel.Foto), "A imagem deve ter no máximo 5 MB.");
            return null;
        }

        var extensao = await IdentificarExtensaoImagemAsync(imagem, ct);
        if (extensao is null)
        {
            ModelState.AddModelError(nameof(QuadraViewModel.Foto), "Envie uma imagem JPG ou PNG válida.");
            return null;
        }

        var nomeArquivo = $"{Guid.NewGuid():N}.{extensao}";
        var diretorio = Path.Combine(ObterDiretorioWeb(), "uploads", "quadras");
        Directory.CreateDirectory(diretorio);
        var caminhoArquivo = Path.Combine(diretorio, nomeArquivo);
        var salvo = false;

        try
        {
            await using (var origem = imagem.OpenReadStream())
            await using (var destino = new FileStream(
                             caminhoArquivo,
                             FileMode.CreateNew,
                             FileAccess.Write,
                             FileShare.None,
                             bufferSize: 81920,
                             useAsync: true))
            {
                await origem.CopyToAsync(destino, ct);
            }

            salvo = true;
        }
        finally
        {
            if (!salvo && System.IO.File.Exists(caminhoArquivo))
            {
                System.IO.File.Delete(caminhoArquivo);
            }
        }

        return CaminhoImagemQuadra + nomeArquivo;
    }

    private static async Task<string?> IdentificarExtensaoImagemAsync(IFormFile imagem, CancellationToken ct)
    {
        var cabecalho = new byte[8];
        var totalLido = 0;

        await using var stream = imagem.OpenReadStream();
        while (totalLido < cabecalho.Length)
        {
            var lido = await stream.ReadAsync(cabecalho.AsMemory(totalLido), ct);
            if (lido == 0)
            {
                break;
            }

            totalLido += lido;
        }

        if (totalLido >= 3 && cabecalho[0] == 0xFF && cabecalho[1] == 0xD8 && cabecalho[2] == 0xFF)
        {
            return "jpg";
        }

        return totalLido == AssinaturaPng.Length && cabecalho.SequenceEqual(AssinaturaPng)
            ? "png"
            : null;
    }

    private void ExcluirImagemGerenciada(string? imagemUrl)
    {
        if (!TentarObterNomeImagemGerenciada(imagemUrl, out var nomeArquivo))
        {
            return;
        }

        var caminhoArquivo = Path.Combine(ObterDiretorioWeb(), "uploads", "quadras", nomeArquivo);
        if (System.IO.File.Exists(caminhoArquivo))
        {
            System.IO.File.Delete(caminhoArquivo);
        }
    }

    private string ObterDiretorioWeb()
    {
        return string.IsNullOrWhiteSpace(_ambiente.WebRootPath)
            ? Path.Combine(_ambiente.ContentRootPath, "wwwroot")
            : _ambiente.WebRootPath;
    }

    private static bool TentarObterNomeImagemGerenciada(string? imagemUrl, out string nomeArquivo)
    {
        nomeArquivo = string.Empty;
        if (imagemUrl is null || !imagemUrl.StartsWith(CaminhoImagemQuadra, StringComparison.Ordinal))
        {
            return false;
        }

        var nome = imagemUrl[CaminhoImagemQuadra.Length..];
        var extensao = Path.GetExtension(nome);
        if (nome.Contains('/') ||
            nome.Contains('\\') ||
            (extensao is not ".jpg" and not ".png") ||
            !Guid.TryParseExact(nome[..^extensao.Length], "N", out _))
        {
            return false;
        }

        nomeArquivo = nome;
        return true;
    }

    private static bool TemArquivo(IFormFile? imagem) => imagem is { Length: > 0 };
}
