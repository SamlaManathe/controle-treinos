using api.Dtos.Requisicoes;
using api.Dtos.Respostas;
using api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuariaController : ControllerBase
{
    private readonly IUsuariaService _usuariaService;

    public UsuariaController(IUsuariaService usuariaService)
    {
        _usuariaService = usuariaService;
    }
    [AllowAnonymous]
    [HttpPost("cadastro")]
    public async Task<ActionResult<UsuariaRespostaDto>> Cadastrar(CadastrarUsuariaDto dados)
    {
        try
        {
            var usuaria = await _usuariaService.CadastrarAsync(dados);

            return StatusCode(201, usuaria); 
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { mensagem = exception.Message });
        }
    }
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginRespostaDto>> Login(LoginDto dados)
    {
        try
        {
            var resposta = await _usuariaService.LoginAsync(dados);

            return Ok(resposta);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos."});
        }
    }
}