namespace Arena.Domain.Exceptions;

/// <summary>
/// Violação de uma regra de negócio. A mensagem é escrita em português
/// e pode ser exibida ao usuário (tela) ou devolvida em ProblemDetails (API).
/// </summary>
public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem)
        : base(mensagem)
    {
    }

    public RegraNegocioException(string mensagem, Exception innerException)
        : base(mensagem, innerException)
    {
    }
}
