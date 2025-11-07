using System.Net.Http.Headers;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi.Models;
using System.Text;

using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

using EnvioRapido.Application.Interfaces;
using EnvioRapido.Application.Services;

using EnvioRapido.Infrastructure.Persistence;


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


builder.Services.AddHttpClient<ICotacaoApiService, CotacaoApiService>(c =>
    {
        var baseUrl = builder.Configuration["MelhorEnvio:BaseUrl"] ?? "https://sandbox.melhorenvio.com.br/api/v2/";
        c.BaseAddress = new Uri(baseUrl);

        c.DefaultRequestHeaders.Accept.Clear();
        c.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

      
        var userAgent = builder.Configuration["MelhorEnvio:UserAgent"] ?? "EnvioRapido (contato@exemplo.com)";
        if (!c.DefaultRequestHeaders.UserAgent.TryParseAdd(userAgent))
        {
      
            c.DefaultRequestHeaders.Add("User-Agent", userAgent);
        }

        var apiKey = builder.Configuration["MelhorEnvio:ApiKey"];
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        }
    }
);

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

