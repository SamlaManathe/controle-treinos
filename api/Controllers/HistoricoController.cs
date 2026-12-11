using System.ComponentModel.DataAnnotations;
using api.Dtos;
using api.Services;
using api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Authorize]
[Route("api/historico")]
public class HistoricoController(HistoricoService service, IUsuariaAutenticadaService autenticada) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Consultar histórico por semana ou mês")]
    [EndpointDescription("Informe o intervalo de datas e o agrupamento. A resposta inclui os períodos com sessões, a contagem de sessões e a maior carga de séries completas em cada período. A semana começa na segunda-feira.")]
    [ProducesResponseType(typeof(List<HistoricoRespostaDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<HistoricoRespostaDTO>>> Consultar(
        [FromQuery] ConsultarHistoricoDTO dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await service.ConsultarAsync(dto, autenticada.ObterId(), cancellationToken));
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }
}
