using Microsoft.Extensions.DependencyInjection;
using RetroGames.Repository;
using RetroGames.Services;
using RetroGames.WebApi.Configuration;

namespace RetroGames.WebApi.UnitTests;

public class InjecaoDependenciaConfigTests
{
    [Fact]
    public void Registros_ResolvemInterfacesComOsTemposDeVidaEsperados()
    {
        var servicos = new ServiceCollection();
        servicos.AddRepositorios(string.Empty).AddServicosDeNegocio();
        using var provedor = servicos.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });
        using var primeiro = provedor.CreateScope();
        using var segundo = provedor.CreateScope();
        var tiposEscopados = new[]
        {
            typeof(IPlataformaRepository), typeof(IJogoRepository), typeof(IJogoGeneroRepository),
            typeof(IGeneroRepository), typeof(ICondicaoJogoRepository), typeof(IRepositorySet),
            typeof(IPlataformaService), typeof(IJogoService),
            typeof(IGeneroService), typeof(ICondicaoJogoService),
        };

        foreach (var tipo in tiposEscopados)
        {
            var instancia = primeiro.ServiceProvider.GetRequiredService(tipo);
            Assert.Same(instancia, primeiro.ServiceProvider.GetRequiredService(tipo));
            Assert.NotSame(instancia, segundo.ServiceProvider.GetRequiredService(tipo));
        }
        Assert.Same(primeiro.ServiceProvider.GetRequiredService<RepositoryConfig>(),
            segundo.ServiceProvider.GetRequiredService<RepositoryConfig>());
        var conjunto = primeiro.ServiceProvider.GetRequiredService<IRepositorySet>();
        Assert.Same(primeiro.ServiceProvider.GetRequiredService<IPlataformaRepository>(), conjunto.Plataforma);
    }
}
