using System.ComponentModel.DataAnnotations;
using api.Dtos;
using api.Services;
using api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Authorize]
[Route("api/exercicios")]
public class ExerciciosController : ControllerBase
{
    private readonly ExercicioService _exercicioService;
    private readonly IUsuariaAutenticadaService _usuariaAutenticadaService;

    public ExerciciosController(
        ExercicioService exercicioService,
        IUsuariaAutenticadaService usuariaAutenticadaService)
    {
        _exercicioService = exercicioService;
        _usuariaAutenticadaService = usuariaAutenticadaService;
    }

    [HttpPost]
    [EndpointSummary("Cadastrar exercício")]
    [EndpointDescription("Adiciona um exercício ao catálogo da conta autenticada. O nome deve ter de 2 a 60 caracteres. Grupos aceitos: Peito, Costas, Pernas, Ombros, Braços, Abdômen e Outro.")]
    [ProducesResponseType(typeof(ExercicioRespostaDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ExercicioRespostaDTO>> Criar(
        [FromBody] CriarExercicioDTO dto,
        CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();
            var exercicio = await _exercicioService.CriarAsync(
                dto, usuariaId, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, exercicio);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (ValidationException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Dados do exercício inválidos",
                detail: exception.Message);
        }
    }

        [HttpGet]
        [EndpointSummary("Listar exercícios")]
        [EndpointDescription("Retorna os exercícios da conta autenticada, incluindo os quatro exercícios iniciais quando criados no cadastro.")]
    [ProducesResponseType(typeof(List<ExercicioRespostaDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<ExercicioRespostaDTO>>> Listar(
        CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();
            var exercicios = await _exercicioService.ListarAsync(
                usuariaId, cancellationToken);

            return Ok(exercicios);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

        [HttpGet("{id:int}")]
        [EndpointSummary("Consultar exercício")]
        [EndpointDescription("Retorna um exercício da conta autenticada pelo ID. Use um ID obtido na listagem de exercícios.")]
    [ProducesResponseType(typeof(ExercicioRespostaDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExercicioRespostaDTO>> BuscarPorId(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();
            var exercicio = await _exercicioService.BuscarPorIdAsync(
                id, usuariaId, cancellationToken);

            if (exercicio is null)
            {
                return NotFound();
            }

            return Ok(exercicio);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpGet("{id:int}/maior-carga")]
    [EndpointSummary("Consultar maior carga do exercício")]
    [EndpointDescription("Retorna a maior carga real de séries completas e a data da sessão. Em caso de empate, usa a sessão mais recente. Uma carga de 0 kg é válida. Retorna 404 quando o exercício está indisponível ou ainda não tem cargas registradas.")]
    [ProducesResponseType(typeof(MaiorCargaRespostaDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MaiorCargaRespostaDTO>> ConsultarMaiorCarga(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();

            var (situacao, dados) = await _exercicioService.ConsultarMaiorCargaAsync(
                id, usuariaId, cancellationToken);

            return situacao switch
            {
                SituacaoMaiorCarga.Encontrada when dados is not null => Ok(dados),
                SituacaoMaiorCarga.SemRegistros => Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Ainda não há cargas registradas para este exercício."),
                SituacaoMaiorCarga.ExercicioIndisponivel => NotFound(),
                _ => throw new InvalidOperationException(
                    "Resultado inesperado na consulta da maior carga.")
            };
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Editar exercício")]
    [EndpointDescription("Atualiza o nome e o grupo muscular de um exercício da conta autenticada. Aplica as mesmas regras do cadastro.")]
    [ProducesResponseType(typeof(ExercicioRespostaDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExercicioRespostaDTO>> Editar(
        [FromRoute] int id,
        [FromBody] AtualizarExercicioDTO dto,
        CancellationToken cancellationToken)
    {

        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();
            var exercicio = await _exercicioService.EditarAsync(
                id, usuariaId, dto, cancellationToken);

            if (exercicio is null)
            {
                return NotFound();
            }

            return Ok(exercicio);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (ValidationException exception)
        {
            return Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Dados do exercício inválidos",
            detail: exception.Message);
        }
    }

        [HttpDelete("{id:int}")]
        [EndpointSummary("Excluir exercício")]
        [EndpointDescription("Exclui um exercício da conta autenticada sem séries vinculadas. Retorna 409 quando o exercício está em uso. O sucesso retorna 204 sem corpo.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();
            var resultado = await _exercicioService.ExcluirAsync(
                id, usuariaId, cancellationToken);

            return resultado switch
            {
                ResultadoExclusaoExercicio.Excluido => NoContent(),
                ResultadoExclusaoExercicio.NaoEncontrado => NotFound(),
                ResultadoExclusaoExercicio.VinculadoATreino => Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Exercício em uso",
                    detail: "Este exercício está vinculado a um treino."),
                _ => throw new InvalidOperationException(
                    "Resultado de exclusão desconhecido.")
            };
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }
}
