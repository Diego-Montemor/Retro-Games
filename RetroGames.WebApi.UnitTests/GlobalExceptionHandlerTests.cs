using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using RetroGames.Services;
using RetroGames.WebApi.Middlewares;

namespace RetroGames.WebApi.UnitTests;

public class GlobalExceptionHandlerTests
{
    [Theory]
    [InlineData(0, 404, 7, "Plataforma não encontrada.")]
    [InlineData(1, 409, 8, "Já existe uma plataforma com este nome.")]
    [InlineData(2, 400, 11, "A plataforma informada não existe.")]
    public async Task ErroDeNegocio_DevolveStatusCodigoEMensagemDoCatalogo(
        int indice, int status, int codigo, string mensagem)
    {
        var erros = new[] { BusinessErrors.PlataformaNaoEncontrada,
            BusinessErrors.PlataformaNomeDuplicado, BusinessErrors.PlataformaInexistente };
        var registrador = new Mock<ILogger<GlobalExceptionHandler>>();
        var handler = new GlobalExceptionHandler(registrador.Object);
        using var servicos = new ServiceCollection().AddOptions().BuildServiceProvider();
        var contexto = new DefaultHttpContext { RequestServices = servicos };
        await using var corpo = new MemoryStream();
        contexto.Response.Body = corpo;

        var tratado = await handler.TryHandleAsync(contexto,
            new BusinessRuleException(erros[indice]), TestContext.Current.CancellationToken);

        Assert.True(tratado);
        Assert.Equal(status, contexto.Response.StatusCode);
        Assert.StartsWith("application/json", contexto.Response.ContentType);
        corpo.Position = 0;
        using var json = await JsonDocument.ParseAsync(corpo, cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(codigo, json.RootElement.GetProperty("responseCode").GetInt32());
        Assert.Equal(mensagem, json.RootElement.GetProperty("errorMessage").GetString());
        Assert.False(json.RootElement.TryGetProperty("data", out _));
        Assert.Empty(registrador.Invocations);
    }

    [Fact]
    public async Task ErroInesperado_RegistraExcecaoCompletaSemExporDetalhesNoJson()
    {
        var excecao = new InvalidOperationException("SELECT * FROM tb_plataforma em /caminho/interno.cs",
            new Exception("Detalhe interno simulado."));
        var registrador = new Mock<ILogger<GlobalExceptionHandler>>();
        var handler = new GlobalExceptionHandler(registrador.Object);
        using var servicos = new ServiceCollection().AddOptions().BuildServiceProvider();
        var contexto = new DefaultHttpContext { RequestServices = servicos };
        await using var corpo = new MemoryStream();
        contexto.Response.Body = corpo;

        var tratado = await handler.TryHandleAsync(contexto, excecao, TestContext.Current.CancellationToken);

        Assert.True(tratado);
        Assert.Equal(500, contexto.Response.StatusCode);
        corpo.Position = 0;
        using var json = await JsonDocument.ParseAsync(corpo, cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(1, json.RootElement.GetProperty("responseCode").GetInt32());
        Assert.Equal("Ocorreu um erro inesperado. Tente novamente mais tarde.",
            json.RootElement.GetProperty("errorMessage").GetString());
        Assert.Equal(2, json.RootElement.EnumerateObject().Count());
        var registro = Assert.Single(registrador.Invocations);
        Assert.Equal(LogLevel.Error, registro.Arguments[0]);
        Assert.Same(excecao, registro.Arguments[3]);
    }
}
