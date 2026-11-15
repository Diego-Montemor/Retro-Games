using RetroGames.WebApi.Configuration;

var construtor = WebApplication.CreateBuilder(args);

var stringConexao = construtor.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(stringConexao))
{
    throw new InvalidOperationException(
        "Configure ConnectionStrings:Default antes de iniciar a API.");
}

construtor.Services.AddRepositorios(stringConexao);
construtor.Services.AddServicosDeNegocio();
construtor.Services.AddControllers();
construtor.Services.AddOpenApi();

var aplicacao = construtor.Build();

if (aplicacao.Environment.IsDevelopment())
{
    aplicacao.MapOpenApi();
    aplicacao.UseSwaggerUI(opcoes =>
    {
        opcoes.SwaggerEndpoint("/openapi/v1.json", "RetroGames v1");
        opcoes.RoutePrefix = "swagger";
    });
}

aplicacao.UseAuthorization();
aplicacao.MapControllers();
aplicacao.Run();
