using System.ComponentModel.DataAnnotations;
using api.Dtos;
using api.Services;
using api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Authorize]
[Route("api/treinos")]
public class TreinosController : ControllerBase
{
    private readonly TreinoService _treinoService;
    private readonly IUsuariaAutenticadaService _usuariaAutenticadaService;

    public TreinosController(
        TreinoService treinoService,
        IUsuariaAutenticadaService usuariaAutenticadaService)
    {
        _treinoService = treinoService;
        _usuariaAutenticadaService = usuariaAutenticadaService;
    }

    [HttpGet]
    [EndpointSummary("Listar treinos ativos")]
    [EndpointDescription("Lista os treinos ativos e suas séries atuais da conta autenticada.")]
    [ProducesResponseType(typeof(List<TreinoRespostaDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<TreinoRespostaDTO>>> Listar(
        CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();
            var treinos = await _treinoService.ListarAsync(
                usuariaId, cancellationToken);

            return Ok(treinos);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Consultar treino")]
    [EndpointDescription("Retorna o treino ativo e as séries atuais. Os IDs das séries desta resposta são usados ao registrar uma sessão.")]
    [ProducesResponseType(typeof(TreinoRespostaDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TreinoRespostaDTO>> BuscarPorId(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();
            var treino = await _treinoService.BuscarPorIdAsync(
                id, usuariaId, cancellationToken);

            if (treino is null)
            {
                return NotFound();
            }

            return Ok(treino);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Editar treino")]
    [EndpointDescription("Envia a ficha completa com o nome e as séries desejadas. Séries substituídas ficam inativas e os registros das sessões anteriores são preservados.")]
    [ProducesResponseType(typeof(TreinoRespostaDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]

    public async Task<ActionResult<TreinoRespostaDTO>> Atualizar(
        int id,
        [FromBody] AtualizarTreinoDTO dto,
        CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();
            var treino = await _treinoService.AtualizarAsync(
                id, dto, usuariaId, cancellationToken);

            if (treino is null)
            {
                return NotFound();
            }

            return Ok(treino);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (ValidationException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Dados do treino inválidos",
                detail: exception.Message);
        }
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Desativar treino")]
    [EndpointDescription("Desativa o treino para novos registros e preserva as sessões já realizadas. O sucesso retorna 204 sem corpo.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desativar(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();
            bool desativado = await _treinoService.DesativarAsync(
                id, usuariaId, cancellationToken);

            if (!desativado)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpPost]
    [EndpointSummary("Cadastrar treino")]
    [EndpointDescription("Cria a ficha com pelo menos uma série e exercícios da própria conta. Use ordens únicas, de 1 a 100 repetições alvo e carga sugerida maior ou igual a zero.")]
    [ProducesResponseType(typeof(TreinoRespostaDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TreinoRespostaDTO>> Criar(
        [FromBody] CriarTreinoDTO dto,
        CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();
            var treino = await _treinoService.CriarAsync(
                dto, usuariaId, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, treino);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (ValidationException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Dados do treino inválidos",
                detail: exception.Message);
        }
    }
}
