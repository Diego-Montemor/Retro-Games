using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RetroGames.Model.Model;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Controllers;

namespace RetroGames.WebApi.UnitTests;

public class PlataformaControllerTests
{
    private readonly Mock<IPlataformaService> servico = new();

    [Fact]
    public async Task Listar_DevolveApiModelsDentroDoEnvelopeDeSucesso()
    {
        servico.Setup(s => s.ListarAsync()).ReturnsAsync(new List<Plataforma>
        {
            new() { Id = 7, Nome = "Super Nintendo", Fabricante = "Nintendo", AnoLancamento = 1990 },
        });
        var controller = new PlataformaController(servico.Object);

        var resposta = await controller.Listar();

        var ok = Assert.IsType<OkObjectResult>(resposta.Result);
        var envelope = Assert.IsType<RetroGamesResponseApiModel<List<ListarPlataformaResponseApiModel>>>(ok.Value);
        Assert.Equal(ResponseCodes.SUCESSO, envelope.ResponseCode);
        Assert.Null(envelope.ErrorMessage);
        var plataforma = Assert.Single(envelope.Data!);
        Assert.Equal(7, plataforma.Id);
        Assert.Equal("Super Nintendo", plataforma.Nome);
        Assert.Equal("Nintendo", plataforma.Fabricante);
        Assert.Equal(1990, plataforma.AnoLancamento);
    }

    [Fact]
    public async Task ListarPorId_DevolvePlataformaMapeadaEJsonCamelCase()
    {
        servico.Setup(s => s.BuscarPorIdAsync(7)).ReturnsAsync(new Plataforma
        {
            Id = 7, Nome = "Super Nintendo", Fabricante = "Nintendo", AnoLancamento = 1990,
        });
        var controller = new PlataformaController(servico.Object);

        var resposta = await controller.ListarPorId(7);

        var ok = Assert.IsType<OkObjectResult>(resposta.Result);
        var envelope = Assert.IsType<RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>>(ok.Value);
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(envelope, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        Assert.Equal(0, json.RootElement.GetProperty("responseCode").GetInt32());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("errorMessage").ValueKind);
        var dados = json.RootElement.GetProperty("data");
        Assert.Equal(7, dados.GetProperty("id").GetInt32());
        Assert.Equal("Super Nintendo", dados.GetProperty("nome").GetString());
        Assert.Equal("Nintendo", dados.GetProperty("fabricante").GetString());
        Assert.Equal(1990, dados.GetProperty("anoLancamento").GetInt32());
    }

    [Fact]
    public async Task ListarPorId_ErroDeNegocioPropagaParaOPipeline()
    {
        var erro = new BusinessRuleException(BusinessErrors.PlataformaNaoEncontrada);
        servico.Setup(s => s.BuscarPorIdAsync(99)).ThrowsAsync(erro);
        var controller = new PlataformaController(servico.Object);

        var recebido = await Assert.ThrowsAsync<BusinessRuleException>(() => controller.ListarPorId(99));

        Assert.Same(erro, recebido);
    }

    [Fact]
    public void EnvelopeSemData_ContemSomenteCodigoEMensagem()
    {
        var envelope = new RetroGamesResponseApiModel { ResponseCode = ResponseCodes.ERRO, ErrorMessage = "Falha." };

        using var json = JsonDocument.Parse(JsonSerializer.Serialize(envelope, new JsonSerializerOptions(JsonSerializerDefaults.Web)));

        Assert.Equal(1, json.RootElement.GetProperty("responseCode").GetInt32());
        Assert.Equal("Falha.", json.RootElement.GetProperty("errorMessage").GetString());
        Assert.False(json.RootElement.TryGetProperty("data", out _));
    }
}
