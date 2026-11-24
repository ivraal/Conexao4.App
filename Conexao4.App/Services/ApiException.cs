using System.Net;

namespace Conexao4.App.Services;

// Erro vindo da API, já com uma mensagem pronta pra mostrar ao usuário
public class ApiException : Exception
{
    public HttpStatusCode? Status { get; }

    public ApiException(string mensagem, HttpStatusCode? status = null, Exception? inner = null)
        : base(mensagem, inner)
    {
        Status = status;
    }
}
