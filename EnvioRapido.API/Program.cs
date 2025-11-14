using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;

using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using System.Net.Http.Headers;
using System.Text;
using System.Security.Cryptography;
using System.Text.Json.Serialization;

using Polly.Extensions.Http;
using Polly;

using EnvioRapido.Application.Interfaces;
using EnvioRapido.Application.Services;
using AutoMapper;
using EnvioRapido.Application.Profiles;
using FluentValidation.AspNetCore;
using FluentValidation;

using EnvioRapido.Infrastructure.Persistence;
using EnvioRapido.Infrastructure.Repositories;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<EnvioRapido.Application.Validators.EnviosDTOValidator>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "EnvioRapido", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = @"JWT Authorization header usando Bearer.
                                Entre com 'Bearer ' [espaço] então coloque seu token.
                                Exemplo: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtKey = builder.Configuration["Jwt:Key"] ?? string.Empty;
        var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "EnvioRapido";
        var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "EnvioRapido";

        if (string.IsNullOrWhiteSpace(jwtKey))
        {
            if (builder.Environment.IsDevelopment())
            {
                jwtKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
                Console.WriteLine("[JWT][Aviso] Jwt:Key não configurada. Usando chave temporária (Development). Configure 'Jwt:Key' para ambientes reais.");
            }
            else
            {
                throw new InvalidOperationException("JWT signing key is missing. Configure 'Jwt:Key' via appsettings, environment variables, or User Secrets.");
            }
        }

        options.RequireHttpsMetadata = false; 
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();


builder.Services.AddScoped<IPasswordHasher<EnvioRapido.Domain.Models.Usuario>, PasswordHasher<EnvioRapido.Domain.Models.Usuario>>();

builder.Services.AddSingleton<ITokenService, TokenService>();

builder.Services.AddScoped<IEnviarEmailService, EnviarEmailService>();
builder.Services.AddScoped<EnviarEmailService>();

var configuredConnection = builder.Configuration.GetConnectionString("DefaultConnection");


builder.Services.AddDbContext<EnvioRapidoDbContext>(options =>
    options.UseMySql(
        configuredConnection,
        ServerVersion.AutoDetect(configuredConnection)
    ));

builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IEnvioRepository, EnvioRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

builder.Services.AddHttpClient<IcepApiService, CepApiService>(c =>
c.BaseAddress = new Uri("https://viacep.com.br/")
);

var melhorEnvioBase = builder.Configuration["MelhorEnvio:BaseUrl"] ?? "https://sandbox.melhorenvio.com.br";
var melhorEnvioToken = builder.Configuration["MelhorEnvio:Token"] ?? string.Empty;
var melhorEnvioUserAgent = builder.Configuration["MelhorEnvio:UserAgent"] ?? "EnvioRapidoAPI";
builder.Services.AddHttpClient<ICalculoEnvioService, CalculoEnvioService>(c =>
{
    c.BaseAddress = new Uri(melhorEnvioBase);
    c.DefaultRequestHeaders.Accept.Clear();
    c.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    if (!string.IsNullOrWhiteSpace(melhorEnvioToken))
    {
        c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", melhorEnvioToken);
    }
    c.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", melhorEnvioUserAgent);
})
.AddPolicyHandler(HttpPolicyExtensions
    .HandleTransientHttpError()
    .OrResult(r => (int)r.StatusCode == 429)
    .WaitAndRetryAsync(3, tentativa => TimeSpan.FromSeconds(Math.Pow(2, tentativa)),
        (resultado, tempo, tentativa, contexto) =>
        {
            Console.WriteLine($"[Retry MelhorEnvio] Tentativa {tentativa} após {tempo.TotalSeconds}s. Status: {(resultado.Result?.StatusCode)} Erro: {resultado.Exception?.Message}");
        }))

.AddPolicyHandler(HttpPolicyExtensions
    .HandleTransientHttpError()
    .OrResult(r => (int)r.StatusCode == 429)
    .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30),
        onBreak: (resultado, duracao) => Console.WriteLine($"[CircuitBreaker MelhorEnvio] ABERTO por {duracao.TotalSeconds}s. Status: {(resultado.Result?.StatusCode)}"),
        onReset: () => Console.WriteLine("[CircuitBreaker MelhorEnvio] RESETADO"),
        onHalfOpen: () => Console.WriteLine("[CircuitBreaker MelhorEnvio] HALF-OPEN: próxima tentativa.")));
        

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy
            .AllowAnyOrigin()       
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


var app = builder.Build();

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("CorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "EnvioRápido API V1");
    });
    app.MapGet("/", () => Results.Redirect("/swagger"));
}
else
{
    app.MapGet("/", () =>
    {
       return Results.Ok("Olá! A API EnvioRápido está funcionando corretamente, acesse a documentação quando disponível.");
    });
}

app.Run();

