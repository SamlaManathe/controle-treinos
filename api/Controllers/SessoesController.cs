using System.ComponentModel.DataAnnotations;
using api.Dtos;
using api.Services;
using api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Authorize]
[Route("api/sessoes")]
public class SessoesController : ControllerBase
{
    private readonly SessaoService _sessaoService;
    private readonly IUsuariaAutenticadaService _usuariaAutenticadaService;

    public SessoesController(
        SessaoService sessaoService,
        IUsuariaAutenticadaService usuariaAutenticadaService)
    {
        _sessaoService = sessaoService;
        _usuariaAutenticadaService = usuariaAutenticadaService;
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Consultar sessão")]
    [EndpointDescription("Retorna a sessão da conta autenticada, a data em UTC e os registros de execução. O ID de um registro é diferente do ID da série planejada.")]
    [ProducesResponseType(typeof(SessaoRespostaDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SessaoRespostaDTO>> Consultar(
    int id,
    CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();

            var sessao = await _sessaoService.BuscarPorIdAsync(
                id, usuariaId, cancellationToken);

            if (sessao is null)
            {
                return NotFound();
            }

            return Ok(sessao);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpPost]
    [EndpointSummary("Registrar sessão")]
    [EndpointDescription("Abre uma sessão para um treino ativo da própria conta. Envie registros preenchidos ou uma lista vazia para registrar depois. Em cada série, informe carga e repetições juntas ou deixe ambas em branco.")]
    [ProducesResponseType(typeof(SessaoRespostaDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SessaoRespostaDTO>> Criar(
        [FromBody] CriarSessaoDTO dto,
        CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();

            var sessao = await _sessaoService.CriarAsync(
                dto, usuariaId, cancellationToken);

            if (sessao is null)
            {
                return NotFound();
            }

            return StatusCode(StatusCodes.Status201Created, sessao);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (ValidationException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Dados da sessão inválidos",
                detail: exception.Message);
        }
    }

    [HttpPut("{sessaoId:int}/registros/{registroId:int}")]
    [EndpointSummary("Atualizar registro de série")]
    [EndpointDescription("Preenche, corrige ou limpa a execução de uma série. Use o ID da sessão e o ID do registro retornados pela API. Informe carga e repetições juntas ou envie ambos como null.")]
    [ProducesResponseType(typeof(RegistroSerieRespostaDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegistroSerieRespostaDTO>> AtualizarRegistro(
        int sessaoId,
        int registroId,
        [FromBody] AtualizarRegistroSerieDTO dto,
        CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();

            var registro = await _sessaoService.AtualizarRegistroAsync(
            sessaoId, registroId, dto, usuariaId, cancellationToken);

            if (registro is null)
            {
                return NotFound();
            }

            return Ok(registro);

        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (ValidationException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Dados do registro inválidos",
                detail: exception.Message);
        }
    }

    [HttpGet]
    [EndpointSummary("Listar sessões")]
    [EndpointDescription("Retorna as sessões da conta autenticada da mais recente para a mais antiga, incluindo os registros de execução.")]
    [ProducesResponseType(typeof(List<SessaoRespostaDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        try
        {
            int usuariaId = _usuariaAutenticadaService.ObterId();

            var sessoes = await _sessaoService.ListarPorUsuariaAsync(
                usuariaId,
                cancellationToken);

            return Ok(sessoes);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { mensagem = ex.Message });
        }
    }
}
