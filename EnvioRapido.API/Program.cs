using System.Reflection.Metadata;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using EnvioRapido.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using EnvioRapido.Application.Interfaces;
using EnvioRapido.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "EnvioRapido", Version = "v1" });
});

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
        c.BaseAddress = new Uri("https://www.melhorenvio.com.br/api/v2/");
        var apiKey = builder.Configuration["MelhorEnvio:ApiKey"];
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            c.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
        }
    }
);




var app = builder.Build();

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


app.UseAuthorization();



if (app.Environment.IsDevelopment())
{

    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "EnvioRápido API V1");
    });
}

app.UseHttpsRedirection();

app.MapGet("/", () =>
{
   return Results.Ok("Olá! A API EnvioRápido está funcionando corretamente.");
});

app.MapControllers();

app.Run();

