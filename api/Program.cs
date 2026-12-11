using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

using api.Data;
using api.Models;
using api.OpenApi;
using api.Repositories;
using api.Repositories.Interfaces;
using api.Services;
using api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Carrega as configurações do arquivo e permite acessar a chave JWT
builder.Configuration.AddJsonFile("appsettings.Secrets.json", optional: true, reloadOnChange: false);
builder.Configuration.AddEnvironmentVariables();

// Configuração do banco de dados
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configuração do OpenAPI e Swagger
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(options =>
{
    options.OperationFilter<ExemplosSwaggerFilter>();

    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "Controle de Treinos de Academia",
        Version = "v1",
        Description = "API REST para gerenciamento de treinos de academia, permitindo o cadastro e a autenticação de usuárias, o gerenciamento de exercícios, a criação e organização de treinos, o registro de sessões realizadas e o acompanhamento do histórico e das cargas utilizadas."
    });

    // Configuração da autenticação JWT no Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Autenticação utilizando token JWT."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

// Configuração do PasswordHasher
builder.Services.AddScoped<IPasswordHasher<Usuaria>, PasswordHasher<Usuaria>>();

builder.Services.AddScoped<IUsuariaRepository, UsuariaRepository>();
builder.Services.AddScoped<IUsuariaService, UsuariaService>();
builder.Services.AddScoped<ExercicioRepository>();
builder.Services.AddScoped<ExercicioService>();
builder.Services.AddScoped<TreinoRepository>();
builder.Services.AddScoped<TreinoService>();
builder.Services.AddScoped<SessaoRepository>();
builder.Services.AddScoped<SessaoService>();
builder.Services.AddScoped<HistoricoService>();
builder.Services.AddControllers();

// Configuração da autenticação e validação dos tokens JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(builder.Configuration["Jwt:Key"]!)
            )
        };
    });

builder.Services.AddAuthorization();

// Configuração do acesso ao contexto HTTP e identificação da usuária autenticada
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuariaAutenticadaService, UsuariaAutenticadaService>();

var app = builder.Build();

// Configuração do pipeline HTTP
if (app.Environment.IsProduction())
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Controle de Treinos de Academia v1");
    });
}

// Render termina TLS no proxy; evita redirecionamento em loop no container.
if (!app.Configuration.GetValue<bool>("Hosting:BehindTlsProxy"))
    app.UseHttpsRedirection();

// Ativa a autenticação e a autorização das requisições
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
