using Microsoft.AspNetCore.Mvc;
using Moq;
using RetroGames.Model.Model;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Controllers;

namespace RetroGames.WebApi.UnitTests;

public class JogoControllerTests
{
    private readonly Mock<IJogoService> servico = new();

    private static JogoDetalheServiceModel CriarDetalhe() => new()
    {
        Jogo = new Jogo
        {
            Id = 7, Nome = "Zelda", AnoLancamento = 1991, Preco = 150.25m,
            Estoque = 2, Ativo = true, Descricao = "Jogo de aventura.",
            IdPlataforma = 2, IdCondicaoJogo = 1,
        },
        NomePlataforma = "Super Nintendo", DescricaoCondicao = "Bom",
        Generos = new List<Genero> { new() { Id = 3, Nome = "Aventura" } },
    };

    [Fact]
    public async Task Listar_SemFiltrosUsaPaginaUmETamanhoDoze()
    {
        servico.Setup(s => s.ListarAsync(1, 12, null, null, null))
            .ReturnsAsync((new List<JogoDetalheServiceModel> { CriarDetalhe() }, 20));
        var controller = new JogoController(servico.Object);

        var resultado = await controller.Listar(new ListarJogoRequestApiModel());

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        var envelope = Assert.IsType<RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>>(ok.Value);
        Assert.Equal(0, envelope.ResponseCode);
        Assert.Null(envelope.ErrorMessage);
        Assert.NotNull(envelope.Data);
        Assert.Equal(1, envelope.Data.Pagina);
        Assert.Equal(12, envelope.Data.TamanhoPagina);
        Assert.Equal(20, envelope.Data.TotalItens);
        Assert.Equal(2, envelope.Data.TotalPaginas);
        var jogo = Assert.Single(envelope.Data.Itens);
        Assert.Equal("Zelda", jogo.Nome);
        Assert.Equal(150.25m, jogo.Preco);
        Assert.Equal("Super Nintendo", jogo.NomePlataforma);
        Assert.Equal("Bom", jogo.DescricaoCondicao);
        Assert.Equal("Aventura", Assert.Single(jogo.Generos));
        servico.Verify(s => s.ListarAsync(1, 12, null, null, null), Times.Once);
    }

    [Fact]
    public async Task Listar_EncaminhaFiltrosCombinadosEPaginaAoService()
    {
        servico.Setup(s => s.ListarAsync(2, 5, "zelda", 2, 3))
            .ReturnsAsync((new List<JogoDetalheServiceModel>(), 6));
        var controller = new JogoController(servico.Object);
        var requisicao = new ListarJogoRequestApiModel
        {
            Busca = "zelda", IdPlataforma = 2, IdGenero = 3, Pagina = 2, TamanhoPagina = 5,
        };

        var resultado = await controller.Listar(requisicao);

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        var envelope = Assert.IsType<RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>>(ok.Value);
        Assert.Equal(2, envelope.Data!.Pagina);
        Assert.Equal(5, envelope.Data.TamanhoPagina);
        Assert.Equal(6, envelope.Data.TotalItens);
        Assert.Equal(2, envelope.Data.TotalPaginas);
        servico.Verify(s => s.ListarAsync(2, 5, "zelda", 2, 3), Times.Once);
    }

    [Fact]
    public async Task ListarPorId_IncluiDescricaoReferenciasEGenerosComIdENome()
    {
        servico.Setup(s => s.BuscarPorIdAsync(7)).ReturnsAsync(CriarDetalhe());
        var controller = new JogoController(servico.Object);

        var resultado = await controller.ListarPorId(7);

        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        var envelope = Assert.IsType<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>(ok.Value);
        Assert.Equal(0, envelope.ResponseCode);
        var jogo = envelope.Data!;
        Assert.Equal(7, jogo.Id);
        Assert.Equal("Jogo de aventura.", jogo.Descricao);
        Assert.Equal(2, jogo.IdPlataforma);
        Assert.Equal(1, jogo.IdCondicaoJogo);
        var genero = Assert.Single(jogo.Generos);
        Assert.Equal(3, genero.Id);
        Assert.Equal("Aventura", genero.Nome);
    }

    [Fact]
    public async Task ListarPorId_PropagaErroDeJogoAusenteParaOHandler()
    {
        var erro = new BusinessRuleException(BusinessErrors.JogoNaoEncontrado);
        servico.Setup(s => s.BuscarPorIdAsync(9999)).ThrowsAsync(erro);
        var controller = new JogoController(servico.Object);

        var recebido = await Assert.ThrowsAsync<BusinessRuleException>(() => controller.ListarPorId(9999));

        Assert.Same(erro, recebido);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(5, 1)]
    [InlineData(6, 2)]
    public void Pagina_TotalArredondaParaCimaInclusiveComListaVazia(int total, int esperado)
    {
        var pagina = new PaginaResponseApiModel<ListarJogoResponseApiModel> { TamanhoPagina = 5, TotalItens = total };

        Assert.Equal(esperado, pagina.TotalPaginas);
    }
}
