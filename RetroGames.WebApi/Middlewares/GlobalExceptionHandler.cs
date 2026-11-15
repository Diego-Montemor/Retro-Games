using Microsoft.AspNetCore.Diagnostics;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Middlewares;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> registrador;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> registrador)
    {
        this.registrador = registrador;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext contexto, Exception excecao, CancellationToken cancelamento)
    {
        RetroGamesResponseApiModel resposta;
        if (excecao is BusinessRuleException erroNegocio)
        {
            contexto.Response.StatusCode = (int)erroNegocio.Erro.StatusHttp;
            resposta = new RetroGamesResponseApiModel
            {
                ResponseCode = erroNegocio.Erro.Codigo,
                ErrorMessage = erroNegocio.Message,
            };
        }
        else
        {
            registrador.LogError(excecao, "Erro inesperado ao processar a requisição.");
            contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
            resposta = new RetroGamesResponseApiModel
            {
                ResponseCode = ResponseCodes.ERRO,
                ErrorMessage = "Ocorreu um erro inesperado. Tente novamente mais tarde.",
            };
        }

        await contexto.Response.WriteAsJsonAsync(resposta, cancelamento);
        return true;
    }
}
