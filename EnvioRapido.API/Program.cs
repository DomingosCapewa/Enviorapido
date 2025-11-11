using System.Net.Http.Headers;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Security.Cryptography;

using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

using EnvioRapido.Application.Interfaces;
using EnvioRapido.Application.Services;

using EnvioRapido.Infrastructure.Persistence;
using Polly;
using Polly.Extensions.Http;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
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
                // Gera uma chave temporária em desenvolvimento para evitar falhas de inicialização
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

builder.Services.AddScoped<EnvioRapido.Application.Interfaces.IEnviarEmailService, EnvioRapido.API.Services.EnviarEmailService>();
builder.Services.AddScoped<EnvioRapido.API.Services.EnviarEmailService>();

var configuredConnection = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<EnvioRapidoDbContext>(options =>
     options.UseMySql(
        configuredConnection,
        ServerVersion.AutoDetect(configuredConnection)
    ));

builder.Services.AddHttpClient<IcepApiService, CepApiService>(c =>
c.BaseAddress = new Uri("https://viacep.com.br/")
);

// Melhor Envio shipment calculator HttpClient registration
var melhorEnvioBase = builder.Configuration["MelhorEnvio:BaseUrl"] ?? "https://sandbox.melhorenvio.com.br";
var melhorEnvioToken = builder.Configuration["MelhorEnvio:Token"] ?? string.Empty;
var melhorEnvioUserAgent = builder.Configuration["MelhorEnvio:UserAgent"] ?? "EnvioRapidoAPI";
builder.Services.AddHttpClient<IShipmentCalculatorService, MelhorEnvioShipmentService>(c =>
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
// Retry: 3 tentativas com backoff exponencial para 5xx e 429
.AddPolicyHandler(HttpPolicyExtensions
    .HandleTransientHttpError()
    .OrResult(r => (int)r.StatusCode == 429)
    .WaitAndRetryAsync(3, tentativa => TimeSpan.FromSeconds(Math.Pow(2, tentativa)),
        (resultado, tempo, tentativa, contexto) =>
        {
            Console.WriteLine($"[Retry MelhorEnvio] Tentativa {tentativa} após {tempo.TotalSeconds}s. Status: {(resultado.Result?.StatusCode)} Erro: {resultado.Exception?.Message}");
        }))
// Circuit breaker: abre após 5 falhas consecutivas por 30s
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



try
{
    using var scope = app.Services.CreateScope();
    var cepService = scope.ServiceProvider.GetRequiredService<IcepApiService>();
    string cepInformado = "01001000"; 
    var cepResult = await cepService.GetAddressByCepAsync(cepInformado);
    if (cepResult != null)
    {
        Console.WriteLine($"CEP: {cepResult.Cep} - {cepResult.Logradouro}, {cepResult.Bairro} - {cepResult.Localidade}/{cepResult.Uf}");
    }
}
catch (Exception e)
{
    Console.WriteLine("Erro na consulta do cep: " + e.Message);
}


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "EnvioRápido API V1");
    });
}


app.MapGet("/", () =>
{
   return Results.Ok("Olá! A API EnvioRápido está funcionando corretamente, Acesse o Swagger em /swagger para mais informações.");
});


app.Run();

