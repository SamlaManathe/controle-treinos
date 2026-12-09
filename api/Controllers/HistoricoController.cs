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
    [EndpointSummary("Consulta o histórico de sessões por semana ou mês")]
    [EndpointDescription("Informe dataInicio e dataFim (ex.: 2026-12-01 e 2026-12-31) e agrupamento (semana ou mes).")]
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
