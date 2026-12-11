using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using api.Dtos;
using api.Dtos.Requisicoes;
using api.Dtos.Respostas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace api.OpenApi;

public sealed class ExemplosSwaggerFilter : IOperationFilter
{
    private const string EmailExemplo = "atleta@example.test";
    private const string SenhaExemplo = "SenhaDeExemplo123!";
    private static readonly JsonSerializerOptions JsonWeb = new(JsonSerializerDefaults.Web);

    private static readonly DateTime DataSessao = new(2026, 12, 7, 20, 30, 0, DateTimeKind.Utc);
    private static readonly SerieTreinoDTO SeriePlanejada = new()
    {
        ExercicioId = 2, Ordem = 1, RepeticoesAlvo = 10, CargaSugerida = 15
    };
    private static readonly UsuariaRespostaDto Usuaria = new()
    {
        Id = 1, Nome = "Atleta de Exemplo", Email = EmailExemplo
    };
    private static readonly ExercicioRespostaDTO Exercicio = new()
    {
        Id = 2, Nome = "Remada", GrupoMuscular = "Costas"
    };
    private static readonly TreinoRespostaDTO Treino = new()
    {
        Id = 1, Nome = "Treino de costas", Observacoes = "Ficha de exemplo",
        Series =
        [
            new()
            {
                Id = 6, ExercicioId = 2, NomeExercicio = "Remada",
                Ordem = 1, RepeticoesAlvo = 10, CargaSugerida = 15
            }
        ]
    };
    private static readonly RegistroSerieRespostaDTO Registro = new()
    {
        Id = 7, SerieTreinoId = 6, Ordem = 1, NomeExercicio = "Remada",
        CargaReal = 12.5m, RepeticoesReal = 10
    };
    private static readonly SessaoRespostaDTO Sessao = new()
    {
        Id = 3, TreinoId = 1, NomeTreino = "Treino de costas",
        DataRealizacao = DataSessao, Registros = [Registro]
    };

    private static readonly Dictionary<Type, object> Requisicoes = new()
    {
        [typeof(CadastrarUsuariaDto)] = new CadastrarUsuariaDto
        {
            Nome = Usuaria.Nome, Email = EmailExemplo, Senha = SenhaExemplo
        },
        [typeof(LoginDto)] = new LoginDto { Email = EmailExemplo, Senha = SenhaExemplo },
        [typeof(CriarExercicioDTO)] = new CriarExercicioDTO { Nome = "Remada", GrupoMuscular = "Costas" },
        [typeof(AtualizarExercicioDTO)] = new AtualizarExercicioDTO { Nome = "Remada baixa", GrupoMuscular = "Costas" },
        [typeof(CriarTreinoDTO)] = new CriarTreinoDTO
        {
            Nome = Treino.Nome, Observacoes = Treino.Observacoes, Series = [SeriePlanejada]
        },
        [typeof(AtualizarTreinoDTO)] = new AtualizarTreinoDTO
        {
            Nome = "Treino de costas atualizado", Observacoes = Treino.Observacoes,
            Series = [SeriePlanejada]
        },
        [typeof(CriarSessaoDTO)] = new CriarSessaoDTO
        {
            TreinoId = 1,
            Registros = [new() { SerieTreinoId = 6, CargaReal = 12.5m, RepeticoesReal = 10 }]
        },
        [typeof(AtualizarRegistroSerieDTO)] = new AtualizarRegistroSerieDTO
        {
            CargaReal = Registro.CargaReal, RepeticoesReal = Registro.RepeticoesReal
        }
    };

    private static readonly Dictionary<Type, object> Respostas = new()
    {
        [typeof(UsuariaRespostaDto)] = Usuaria,
        [typeof(LoginRespostaDto)] = new LoginRespostaDto { Token = "<token retornado pelo login>", Usuaria = Usuaria },
        [typeof(ExercicioRespostaDTO)] = Exercicio,
        [typeof(List<ExercicioRespostaDTO>)] = new List<ExercicioRespostaDTO> { Exercicio },
        [typeof(TreinoRespostaDTO)] = Treino,
        [typeof(List<TreinoRespostaDTO>)] = new List<TreinoRespostaDTO> { Treino },
        [typeof(SessaoRespostaDTO)] = Sessao,
        [typeof(List<SessaoRespostaDTO>)] = new List<SessaoRespostaDTO> { Sessao },
        [typeof(RegistroSerieRespostaDTO)] = Registro,
        [typeof(MaiorCargaRespostaDTO)] = new MaiorCargaRespostaDTO
        {
            ExercicioId = 2, NomeExercicio = "Remada", MaiorCarga = 12.5m, DataRegistro = DataSessao
        },
        [typeof(List<HistoricoRespostaDTO>)] = new List<HistoricoRespostaDTO>
        {
            new()
            {
                DataInicio = new(2026, 12, 1), DataFim = new(2026, 12, 31),
                QuantidadeSessoes = 1, MaiorCarga = 12.5m
            }
        }
    };


    private static readonly Dictionary<string, (string Descricao, object Exemplo)> Parametros =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["id"] = ("ID do recurso. Use um valor retornado pela API na sua conta.", 2),
            ["sessaoId"] = ("ID da sessão retornado pela API.", 3),
            ["registroId"] = ("ID do registro de execução da sessão.", 7),
            ["dataInicio"] = ("Primeiro dia do intervalo, inclusive. Aceita datas AAAA-MM-DD ou ISO 8601.", "2026-12-01T00:00:00Z"),
            ["dataFim"] = ("Último dia do intervalo, inclusive. Aceita datas AAAA-MM-DD ou ISO 8601.", "2026-12-31T00:00:00Z"),
            ["agrupamento"] = ("Use semana para agrupar por semana ou mes para agrupar por mês.", "mes")
        };

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (context.ApiDescription.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
        {
            operation.Security = [];
        }

        var corpo = context.ApiDescription.ParameterDescriptions
            .FirstOrDefault(parametro => parametro.Source == BindingSource.Body);
        if (corpo?.Type is { } tipo && Requisicoes.TryGetValue(tipo, out var exemplo) &&
            operation.RequestBody?.Content is { } formatosDeEntrada)
        {
            foreach (var formato in formatosDeEntrada.Values)
            {
                if (tipo == typeof(CriarSessaoDTO))
                {
                    formato.Examples = new Dictionary<string, IOpenApiExample>
                    {
                        ["comExecucao"] = new OpenApiExample
                        {
                            Summary = "Sessão com série preenchida", Value = ParaJson(exemplo)
                        },
                        ["paraPreencherDepois"] = new OpenApiExample
                        {
                            Summary = "Sessão para preencher depois",
                            Value = ParaJson(new CriarSessaoDTO { TreinoId = 1, Registros = [] })
                        }
                    };
                }
                else
                {
                    formato.Example = ParaJson(exemplo);
                }
            }
        }

        foreach (var resposta in context.ApiDescription.SupportedResponseTypes)
        {
            var status = resposta.StatusCode.ToString(CultureInfo.InvariantCulture);
            if (resposta.Type is { } tipoResposta && Respostas.TryGetValue(tipoResposta, out var exemploResposta) &&
                operation.Responses?.TryGetValue(status, out var documentacao) == true &&
                documentacao.Content is { } formatosDeSaida)
            {
                foreach (var formato in formatosDeSaida.Values)
                {
                    formato.Example = ParaJson(exemploResposta);
                }
            }
        }

        context.ApiDescription.ActionDescriptor.RouteValues.TryGetValue("controller", out var controlador);
        foreach (var parametro in (operation.Parameters ?? []).OfType<OpenApiParameter>())
        {
            if (parametro.Name is { } nome && Parametros.TryGetValue(nome, out var info))
            {
                parametro.Description = info.Descricao;
                var valor = (nome, controlador) switch
                {
                    ("id", "Treinos") => Treino.Id,
                    ("id", "Sessoes") => Sessao.Id,
                    _ => info.Exemplo
                };
                parametro.Example = ParaJson(valor);
            }
        }
    }

    private static JsonNode? ParaJson(object exemplo) => JsonSerializer.SerializeToNode(exemplo, JsonWeb);
}
