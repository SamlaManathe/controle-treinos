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
    [EndpointSummary("Cadastrar conta")]
    [EndpointDescription("Cria uma conta com quatro exercícios iniciais. Use um e-mail de teste único e uma senha de pelo menos oito caracteres.")]
    [ProducesResponseType(typeof(UsuariaRespostaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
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
    [EndpointSummary("Entrar e obter o token")]
    [EndpointDescription("Use o e-mail e a senha da conta cadastrada. Copie o token retornado e informe-o em Authorize no Swagger para testar as rotas protegidas.")]
    [ProducesResponseType(typeof(LoginRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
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
