using api.Dtos.Requisicoes;
using api.Dtos.Respostas;
using api.Models;
using api.Repositories.Interfaces;
using api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace api.Services;

public class UsuariaService : IUsuariaService
{
    private readonly IUsuariaRepository _usuariaRepository;
    private readonly IPasswordHasher<Usuaria> _passwordHasher;
    private readonly IConfiguration _configuration;

    public UsuariaService(
        IUsuariaRepository usuariaRepository,
        IPasswordHasher<Usuaria> passwordHasher,
        IConfiguration configuration)
    {
        _usuariaRepository = usuariaRepository;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task<UsuariaRespostaDto> CadastrarAsync(CadastrarUsuariaDto dados)
    {
        string email = dados.Email.Trim().ToLowerInvariant();

        bool emailExiste = await _usuariaRepository.EmailExisteAsync(email);

        if (emailExiste) throw new InvalidOperationException("Este e-mail já está cadastrado.");

        var usuaria = new Usuaria
        {
            Nome = dados.Nome.Trim(),
            Email = email
        };

        usuaria.Exercicios.AddRange(new List<Exercicio>
        {
            new Exercicio
            {
                Nome = "Supino",
                GrupoMuscular = "Peito"
            },
            new Exercicio
            {
                Nome = "Remada",
                GrupoMuscular = "Costas"
            },
            new Exercicio
            {
                Nome = "Agachamento",
                GrupoMuscular = "Pernas"
            },
            new Exercicio
            {
                Nome = "Prancha",
                GrupoMuscular = "Abdômen"
            }
        });

        usuaria.SenhaHash = _passwordHasher.HashPassword(usuaria, dados.Senha);
        await _usuariaRepository.AdicionarAsync(usuaria);

        return new UsuariaRespostaDto
        {
            Id = usuaria.Id,
            Nome = usuaria.Nome,
            Email = usuaria.Email
        };
    }

    public async Task<LoginRespostaDto> LoginAsync(LoginDto dados)
    {
        string email = dados.Email.Trim().ToLowerInvariant();

        var usuaria = await _usuariaRepository.BuscarPorEmailAsync(email);

        if (usuaria == null) throw new UnauthorizedAccessException("E-mail ou senha inválidos.");

        var resultado = _passwordHasher.VerifyHashedPassword(
            usuaria,
            usuaria.SenhaHash,
            dados.Senha
        );

        if (resultado == PasswordVerificationResult.Failed) throw new UnauthorizedAccessException("E-mail ou senha inválidos.");

        return new LoginRespostaDto
        {
            Token = GerarToken(usuaria),
            Usuaria = new UsuariaRespostaDto
            {
                Id = usuaria.Id,
                Nome = usuaria.Nome,
                Email = usuaria.Email
            }
        };
    }

    private string GerarToken(Usuaria usuaria)
    {
        var chave = Convert.FromBase64String(
            _configuration["Jwt:Key"]!
        );

        var chaveSeguranca = new SymmetricSecurityKey(chave);

        var credenciais = new SigningCredentials(
            chaveSeguranca,
            SecurityAlgorithms.HmacSha256
        );

        var claims = new[]
        {
          new Claim(ClaimTypes.NameIdentifier, usuaria.Id.ToString()),
          new Claim(ClaimTypes.Name, usuaria.Nome),
          new Claim(ClaimTypes.Email, usuaria.Email)  
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credenciais
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}