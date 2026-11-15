using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Mappers;

public static class JogoMapper
{
    public static (int Pagina, int TamanhoPagina, string? Busca, int? IdPlataforma, int? IdGenero)
        ParaFiltro(this ListarJogoRequestApiModel requisicao)
    {
        return (requisicao.Pagina, requisicao.TamanhoPagina, requisicao.Busca, requisicao.IdPlataforma, requisicao.IdGenero);
    }

    public static ListarJogoResponseApiModel ParaResponse(this JogoDetalheServiceModel detalhe)
    {
        return new ListarJogoResponseApiModel
        {
            Id = detalhe.Jogo.Id,
            Nome = detalhe.Jogo.Nome,
            AnoLancamento = detalhe.Jogo.AnoLancamento,
            Preco = detalhe.Jogo.Preco,
            Estoque = detalhe.Jogo.Estoque,
            Ativo = detalhe.Jogo.Ativo,
            NomePlataforma = detalhe.NomePlataforma,
            DescricaoCondicao = detalhe.DescricaoCondicao,
            Generos = detalhe.Generos.Select(genero => genero.Nome).ToList(),
        };
    }

    public static ListarPorIdJogoResponseApiModel ParaDetalheResponse(this JogoDetalheServiceModel detalhe)
    {
        return new ListarPorIdJogoResponseApiModel
        {
            Id = detalhe.Jogo.Id,
            Nome = detalhe.Jogo.Nome,
            AnoLancamento = detalhe.Jogo.AnoLancamento,
            Preco = detalhe.Jogo.Preco,
            Estoque = detalhe.Jogo.Estoque,
            Ativo = detalhe.Jogo.Ativo,
            NomePlataforma = detalhe.NomePlataforma,
            DescricaoCondicao = detalhe.DescricaoCondicao,
            Descricao = detalhe.Jogo.Descricao,
            IdPlataforma = detalhe.Jogo.IdPlataforma,
            IdCondicaoJogo = detalhe.Jogo.IdCondicaoJogo,
            Generos = detalhe.Generos.Select(genero => genero.ParaResponse()).ToList(),
        };
    }
}
