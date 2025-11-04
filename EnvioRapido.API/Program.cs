using System.Reflection.Metadata;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using EnvioRapido.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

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

var app = builder.Build();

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

