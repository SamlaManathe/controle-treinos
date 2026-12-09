using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ControleTreinos.Tests;

public sealed class ApiTests : IDisposable
{
    private readonly string banco = Path.Combine(Path.GetTempPath(), $"treinos-{Guid.NewGuid():N}.db");
    private readonly WebApplicationFactory<Program> factory;
    private readonly HttpClient client;
    private readonly string senha = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
    private readonly Dictionary<string, string?> anteriores = new();

    public ApiTests()
    {
        // Cada teste usa arquivo SQLite próprio e chave JWT aleatória, sem banco remoto.
        Definir("ConnectionStrings__DefaultConnection", $"Data Source={banco}");
        Definir("Jwt__Key", Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
        Definir("Jwt__Issuer", "Testes");
        Definir("Jwt__Audience", "Testes");
        Definir("Swagger__Enabled", "true");
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseEnvironment("Testing"));
        client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        using var scope = factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
    }

    private void Definir(string nome, string valor)
    {
        anteriores[nome] = Environment.GetEnvironmentVariable(nome);
        Environment.SetEnvironmentVariable(nome, valor);
    }

    public void Dispose()
    {
        client.Dispose(); factory.Dispose();
        foreach (var item in anteriores) Environment.SetEnvironmentVariable(item.Key, item.Value);
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        foreach (var sufixo in new[] { "", "-wal", "-shm" }) File.Delete(banco + sufixo);
    }

    private static async Task<JsonElement> Ler(HttpResponseMessage resposta, HttpStatusCode esperado)
    {
        var corpo = await resposta.Content.ReadAsStringAsync();
        Assert.True(resposta.StatusCode == esperado, $"Esperado {esperado}, recebido {resposta.StatusCode}: {corpo}");
        return JsonDocument.Parse(corpo).RootElement.Clone();
    }
    private static int Id(JsonElement item) => item.GetProperty("id").GetInt32();
    private async Task<string> Entrar(string email)
    {
        var cadastro = await Ler(await client.PostAsJsonAsync("/api/usuaria/cadastro", new { nome = "Teste", email, senha }), HttpStatusCode.Created);
        Assert.False(cadastro.TryGetProperty("senhaHash", out _));
        var login = await Ler(await client.PostAsJsonAsync("/api/usuaria/login", new { email, senha }), HttpStatusCode.OK);
        var token = login.GetProperty("token").GetString()!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return token;
    }
    private async Task<int> Exercicio() => Id(await Ler(await client.PostAsJsonAsync("/api/exercicios", new { nome = "Supino", grupoMuscular = "Peito" }), HttpStatusCode.Created));
    private static object Plano(int id, decimal carga = 60, int repeticoes = 10) => new { nome = "Treino A", series = new[] { new { exercicioId = id, ordem = 1, repeticoesAlvo = repeticoes, cargaSugerida = carga }, new { exercicioId = id, ordem = 2, repeticoesAlvo = 10, cargaSugerida = carga } } };
    private async Task<JsonElement> Treino(int id) => await Ler(await client.PostAsJsonAsync("/api/treinos", Plano(id)), HttpStatusCode.Created);
    private static int Serie(JsonElement treino) => Id(treino.GetProperty("series")[0]);
    private async Task<JsonElement> Sessao(int treinoId, object[] registros) => await Ler(await client.PostAsJsonAsync("/api/sessoes", new { treinoId, registros }), HttpStatusCode.Created);

    [Fact]
    public async Task SwaggerDocumentaOperacoesEExemplos()
    {
        var swagger = await Ler(await client.GetAsync("/swagger/v1/swagger.json"), HttpStatusCode.OK);
        var rotas = swagger.GetProperty("paths");
        var operacoes = rotas.EnumerateObject().SelectMany(rota => rota.Value.EnumerateObject());
        Assert.NotEmpty(operacoes);
        Assert.All(operacoes, operacao =>
        {
            var definicao = operacao.Value;
            Assert.False(string.IsNullOrWhiteSpace(definicao.GetProperty("summary").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(definicao.GetProperty("description").GetString()));

            if (operacao.Name is "post" or "put")
            {
                var corpo = definicao.GetProperty("requestBody").GetProperty("content").GetProperty("application/json");
                Assert.True(corpo.TryGetProperty("example", out _) || corpo.TryGetProperty("examples", out _));
            }

            var respostas = definicao.GetProperty("responses");
            if (respostas.TryGetProperty("200", out var sucesso) || respostas.TryGetProperty("201", out sucesso))
            {
                Assert.True(sucesso.GetProperty("content").GetProperty("application/json")
                    .TryGetProperty("example", out _));
            }
        });

        var cadastro = rotas.GetProperty("/api/Usuaria/cadastro").GetProperty("post");
        var login = rotas.GetProperty("/api/Usuaria/login").GetProperty("post");
        Assert.Empty(cadastro.GetProperty("security").EnumerateArray());
        Assert.Empty(login.GetProperty("security").EnumerateArray());
        Assert.True(swagger.GetProperty("security")[0].TryGetProperty("Bearer", out _));

        var sessao = rotas.GetProperty("/api/sessoes").GetProperty("post");
        var exemplosSessao = sessao.GetProperty("requestBody").GetProperty("content")
            .GetProperty("application/json").GetProperty("examples");
        Assert.Empty(exemplosSessao.GetProperty("paraPreencherDepois")
            .GetProperty("value").GetProperty("registros").EnumerateArray());
        Assert.NotEmpty(exemplosSessao.GetProperty("comExecucao")
            .GetProperty("value").GetProperty("registros").EnumerateArray());

        var historico = rotas.GetProperty("/api/historico").GetProperty("get");
        var agrupamento = Assert.Single(historico.GetProperty("parameters").EnumerateArray(),
            parametro => string.Equals(parametro.GetProperty("name").GetString(), "agrupamento", StringComparison.OrdinalIgnoreCase));
        Assert.Equal("mes", agrupamento.GetProperty("example").GetString());
    }


    [Fact]
    public async Task CadastroLoginEProtecao()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/exercicios")).StatusCode);
        var email = "a@example.test";
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/usuaria/cadastro", new { nome = "Teste", email, senha = "curta" })).StatusCode);
        await Entrar(email);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("/api/usuaria/cadastro", new { nome = "Teste", email, senha })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/usuaria/login", new { email, senha = "incorreta" })).StatusCode);
    }

    [Fact]
    public async Task ExerciciosETreinosValidacoes()
    {
        await Entrar("a@example.test");
        var id = await Exercicio();
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync($"/api/exercicios/{id}", new { nome = "Supino reto", grupoMuscular = "Peito" })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/exercicios", new { nome = "X", grupoMuscular = "Invalido" })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/treinos", Plano(id, -1))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/treinos", Plano(id, 10, 101))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/treinos", new { nome = "Vazio", series = Array.Empty<object>() })).StatusCode);
        var treino = await Treino(id);
        Assert.Equal(HttpStatusCode.Conflict, (await client.DeleteAsync($"/api/exercicios/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/api/treinos/{Id(treino)}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/treinos/{Id(treino)}")).StatusCode);
    }

    [Fact]
    public async Task SessaoGradualMaiorCargaEPreservacao()
    {
        await Entrar("a@example.test");
        var id = await Exercicio(); var treino = await Treino(id); var tid = Id(treino);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/exercicios/{id}/maior-carga")).StatusCode);
        var outro = await Treino(id);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/sessoes", new { treinoId = tid, registros = new[] { new { serieTreinoId = Serie(outro), cargaReal = 40, repeticoesReal = 10 } } })).StatusCode);
        var sessao = await Sessao(tid, []); var sid = Id(sessao);
        var registros = sessao.GetProperty("registros");
        Assert.Equal(2, registros.GetArrayLength());
        Assert.Equal(JsonValueKind.Null, registros[0].GetProperty("cargaReal").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/exercicios/{id}/maior-carga")).StatusCode);
        var rota = $"/api/sessoes/{sid}/registros/{Id(registros[0])}";
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync(rota, new { cargaReal = 40, repeticoesReal = 0 })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync(rota, new { cargaReal = 40, repeticoesReal = 10 })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync($"/api/treinos/{tid}", Plano(id, 80))).StatusCode);
        var antigo = await Ler(await client.GetAsync($"/api/sessoes/{sid}"), HttpStatusCode.OK);
        Assert.Equal(40m, antigo.GetProperty("registros")[0].GetProperty("cargaReal").GetDecimal());
        var maior = await Ler(await client.GetAsync($"/api/exercicios/{id}/maior-carga"), HttpStatusCode.OK);
        Assert.Equal(40m, maior.GetProperty("maiorCarga").GetDecimal());
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/treinos/{tid}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/api/sessoes/{sid}")).StatusCode);
    }

    [Fact]
    public async Task HistoricoEIsolamento()
    {
        await Entrar("a@example.test");
        var id = await Exercicio(); var treino = await Treino(id);
        var sessao = await Sessao(Id(treino), [new { serieTreinoId = Serie(treino), cargaReal = 0, repeticoesReal = 10 }]);
        // Datas determinísticas para verificar domingo, segunda e mudança de mês.
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var entidade = await db.Sessoes.FindAsync(Id(sessao));
            entidade!.DataRealizacao = new DateTime(2026, 11, 30, 23, 59, 0); await db.SaveChangesAsync();
        }
        var rota = "/api/historico?dataInicio=2026-11-30&dataFim=2026-11-30&agrupamento=";
        var semana = await Ler(await client.GetAsync(rota + "semana"), HttpStatusCode.OK);
        Assert.Equal(1, semana.GetArrayLength());
        Assert.Equal(1, semana[0].GetProperty("quantidadeSessoes").GetInt32());
        Assert.Equal(0m, semana[0].GetProperty("maiorCarga").GetDecimal());
        Assert.Equal(new DateTime(2026, 11, 30), semana[0].GetProperty("dataInicio").GetDateTime());
        Assert.Equal(new DateTime(2026, 12, 6), semana[0].GetProperty("dataFim").GetDateTime());
        var mes = await Ler(await client.GetAsync(rota + "mes"), HttpStatusCode.OK);
        Assert.Equal(new DateTime(2026, 11, 1), mes[0].GetProperty("dataInicio").GetDateTime());
        Assert.Equal(new DateTime(2026, 11, 30), mes[0].GetProperty("dataFim").GetDateTime());
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(rota + "dia")).StatusCode);
        await Entrar("b@example.test");
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/exercicios/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/treinos/{Id(treino)}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/sessoes/{Id(sessao)}")).StatusCode);
        Assert.Equal(0, (await Ler(await client.GetAsync(rota + "mes"), HttpStatusCode.OK)).GetArrayLength());
    }
}
