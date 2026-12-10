using Arena.Domain.Entities;
using Arena.Domain.Enums;
using Arena.Domain.Exceptions;
using Arena.Domain.Repositories;

namespace Arena.Application.Services;

public class QuadraService : IQuadraService
{
    /// <summary>Maior valor monetário que cabe na coluna numeric(10,2).</summary>
    public const decimal PrecoHoraMaximo = 99_999_999.99m;

    private const int NomeTamanhoMaximo = 80;
    private const int ImagemUrlTamanhoMaximo = 500;
    private const int CapacidadeMaxima = 1000;

    private readonly IQuadraRepository _quadras;

    public QuadraService(IQuadraRepository quadras)
    {
        _quadras = quadras;
    }

    public Task<IReadOnlyList<Quadra>> ListarAsync(CancellationToken cancellationToken = default)
    {
        return _quadras.ListarAsync(cancellationToken);
    }

    public Task<Quadra?> ObterAsync(int id, CancellationToken cancellationToken = default)
    {
        return _quadras.ObterPorIdAsync(id, cancellationToken);
    }

    public async Task<Quadra> CriarAsync(DadosQuadra dados, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dados);

        var quadra = new Quadra();
        Aplicar(quadra, dados);

        await _quadras.AdicionarAsync(quadra, cancellationToken);
        return quadra;
    }

    public async Task<Quadra?> AtualizarAsync(int id, DadosQuadra dados, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dados);

        var quadra = await _quadras.ObterPorIdAsync(id, cancellationToken);
        if (quadra is null)
        {
            return null;
        }

        Aplicar(quadra, dados);

        await _quadras.AtualizarAsync(quadra, cancellationToken);
        return quadra;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken = default)
    {
        var quadra = await _quadras.ObterPorIdAsync(id, cancellationToken);
        if (quadra is null)
        {
            return false;
        }

        // RN03: quadra com reservas não pode ser excluída.
        if (await _quadras.PossuiReservasAsync(id, cancellationToken))
        {
            throw new RegraNegocioException("Não é possível excluir uma quadra que possui reservas.");
        }

        await _quadras.RemoverAsync(quadra, cancellationToken);
        return true;
    }

    // Valida tudo antes de atribuir qualquer campo, para nunca deixar a entidade pela metade.
    private static void Aplicar(Quadra quadra, DadosQuadra dados)
    {
        var nome = ValidarNome(dados.Nome);
        ValidarTipo(dados.Tipo);
        ValidarPrecoHora(dados.PrecoHora);
        var capacidade = ValidarCapacidade(dados.Capacidade);
        var tipoPiso = ValidarTipoPiso(dados.TipoPiso);
        var (horarioAbertura, horarioFechamento) = ValidarHorarios(
            dados.HorarioAbertura,
            dados.HorarioFechamento);
        var imagemUrl = ValidarImagemUrl(dados.ImagemUrl);

        quadra.Nome = nome;
        quadra.Tipo = dados.Tipo;
        quadra.Capacidade = capacidade;
        quadra.TipoPiso = tipoPiso;
        quadra.HorarioAbertura = horarioAbertura;
        quadra.HorarioFechamento = horarioFechamento;
        quadra.PrecoHora = dados.PrecoHora;
        quadra.Ativa = dados.Ativa;
        quadra.ImagemUrl = imagemUrl;
    }

    private static string ValidarNome(string? nome)
    {
        var valor = nome?.Trim();

        if (string.IsNullOrEmpty(valor))
        {
            throw new RegraNegocioException("O nome da quadra é obrigatório.");
        }

        if (valor.Length > NomeTamanhoMaximo)
        {
            throw new RegraNegocioException($"O nome da quadra deve ter no máximo {NomeTamanhoMaximo} caracteres.");
        }

        return valor;
    }

    private static void ValidarTipo(TipoQuadra tipo)
    {
        if (!Enum.IsDefined(tipo))
        {
            throw new RegraNegocioException("O tipo de quadra informado é inválido.");
        }
    }

    private static int ValidarCapacidade(int? capacidade)
    {
        if (!capacidade.HasValue || capacidade.Value is < 1 or > CapacidadeMaxima)
        {
            throw new RegraNegocioException($"A capacidade deve estar entre 1 e {CapacidadeMaxima} pessoas.");
        }

        return capacidade.Value;
    }

    private static TipoPiso ValidarTipoPiso(TipoPiso? tipoPiso)
    {
        if (tipoPiso is null || !Enum.IsDefined(tipoPiso.Value))
        {
            throw new RegraNegocioException("O tipo de piso informado é inválido.");
        }

        return tipoPiso.Value;
    }

    private static (TimeOnly HorarioAbertura, TimeOnly HorarioFechamento) ValidarHorarios(
        TimeOnly? horarioAbertura,
        TimeOnly? horarioFechamento)
    {
        if (!horarioAbertura.HasValue || !horarioFechamento.HasValue)
        {
            throw new RegraNegocioException("Informe os horários de abertura e fechamento.");
        }

        if (horarioFechamento.Value <= horarioAbertura.Value)
        {
            throw new RegraNegocioException("O horário de fechamento deve ser posterior ao de abertura.");
        }

        return (horarioAbertura.Value, horarioFechamento.Value);
    }

    // RN04: o preço por hora deve ser maior que zero.
    private static void ValidarPrecoHora(decimal precoHora)
    {
        if (precoHora <= 0)
        {
            throw new RegraNegocioException("O preço por hora deve ser maior que zero.");
        }

        if (decimal.Round(precoHora, 2) != precoHora)
        {
            throw new RegraNegocioException("O preço por hora deve ter no máximo duas casas decimais.");
        }

        if (precoHora > PrecoHoraMaximo)
        {
            throw new RegraNegocioException("O preço por hora não pode ser maior que 99.999.999,99.");
        }
    }

    // Aceita URLs http/https e caminhos locais gerados para uploads da própria aplicação.
    private static string? ValidarImagemUrl(string? imagemUrl)
    {
        var valor = imagemUrl?.Trim();

        if (string.IsNullOrEmpty(valor))
        {
            return null;
        }

        if (valor.Length > ImagemUrlTamanhoMaximo)
        {
            throw new RegraNegocioException(
                $"O endereço da imagem deve ter no máximo {ImagemUrlTamanhoMaximo} caracteres.");
        }

        var valida = EhImagemLocalGerenciada(valor)
                     || (Uri.TryCreate(valor, UriKind.Absolute, out var uri)
                         && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps));

        if (!valida)
        {
            throw new RegraNegocioException("O endereço da imagem deve ser uma URL http ou https válida.");
        }

        return valor;
    }

    private static bool EhImagemLocalGerenciada(string valor)
    {
        const string prefixo = "/uploads/quadras/";

        if (!valor.StartsWith(prefixo, StringComparison.Ordinal))
        {
            return false;
        }

        var nomeArquivo = valor[prefixo.Length..];
        var extensao = Path.GetExtension(nomeArquivo);

        return !nomeArquivo.Contains('/') &&
               !nomeArquivo.Contains('\\') &&
               (extensao is ".jpg" or ".png") &&
               Guid.TryParseExact(nomeArquivo[..^extensao.Length], "N", out _);
    }
}
