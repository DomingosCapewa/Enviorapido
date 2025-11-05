// using Microsoft.AspNetCore.Http.HttpResults;
// using Microsoft.AspNetCore.Mvc;
// using EnvioRapido.Infrastructure.Persistence;
// using EnvioRapido.Domain.Models;
// using System.Data.Common;
// using Microsoft.EntityFrameworkCore;

// namespace EnvioRapido.API.Controllers
// {
//     [ApiController]
//     [Route("api/[controller]")]
//     public class EnvioController : ControllerBase
//     {
//         private readonly EnvioRapidoDbContext _db;

//         public EnvioController(EnvioRapidoDbContext db)
//         {
//             _db = db;
//         }


//         [HttpPost("{id:guid}/cotacao")]
//         public async Task<IActionResult> CotarFrete(Guid id, [FromBody] FreteQuoteRequest req, CancellationToken ct = default)
//         {
//             if (!ModelState.IsValid) return BadRequest(ModelState);

//             // se o id representar um envio existente, garantir que exista
//             if (id != Guid.Empty)
//             {
//                 var existing = await _db.Envios.FirstOrDefaultAsync(e => e.Id == id, ct);
//                 if (existing == null) return NotFound(new { mensagem = "Envio não encontrado para cotação." });
//             }

//             // cálculo simples de exemplo (stub): base por peso + volume
//             var volume = Math.Max(1, (double)(req.Largura * req.Altura * req.Comprimento));
//             var basePorPeso = (double)req.Peso * 2.0;
//             var valorPac = Math.Round((decimal)(basePorPeso + volume * 0.01m), 2);
//             var valorSedex = Math.Round(valorPac * 1.6m, 2);

//             var options = new[]
//             {
//                 new FreteOptionDto { Servico = "PAC", Valor = valorPac, Prazo = 5 },
//                 new FreteOptionDto { Servico = "SEDEX", Valor = valorSedex, Prazo = 2 }
//             };

//             return Ok(new { Id = id, Options = options });
//         }


//         [HttpPost("enviar")]
//         public async Task<IActionResult> EnviarPacote([FromBody] EnvioCreateDto dto, CancellationToken ct = default)
//         {
//             if (!ModelState.IsValid) return BadRequest(ModelState);

//             try
//             {
//                 var envio = new Envio
//                 {
//                     Id = Guid.NewGuid(),
//                     UsuarioId = dto.UsuarioId,
//                     NomeRemetente = dto.NomeRemetente,
//                     Endereco = dto.Endereco,
//                     CepOrigem = dto.CepOrigem,
//                     CepDestino = dto.CepDestino,
//                     Peso = dto.Peso,
//                     LarguraCaixa = (int)Math.Max(0, Math.Ceiling(dto.Largura)),
//                     AlturaCaixa = (int)Math.Max(0, Math.Ceiling(dto.Altura)),
//                     ComprimentoCaixa = (int)Math.Max(0, Math.Ceiling(dto.Comprimento)),
//                     FreteId = dto.FreteId,
//                     CreatedAt = DateTime.UtcNow
//                 };

//                 await _db.Envios.AddAsync(envio, ct);
//                 await _db.SaveChangesAsync(ct);

//                 return CreatedAtAction(nameof(GetById), new { id = envio.Id }, new { envio.Id });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { mensagem = "Erro ao enviar pacote", Details = ex.Message });
//             }
//         }

//         [HttpGet("{id:guid}")]
//         public async Task<IActionResult> GetById(Guid id, CancellationToken ct = default)
//         {
//             try
//             {
//                 var envio = await _db.Envios.FirstOrDefaultAsync(e => e.Id == id, ct);
//                 if (envio == null) return NotFound();

//                 // retornar dados reais do envio; mapear conforme necessário
//                 return Ok(new
//                 {
//                     envio.Id,
//                     envio.UsuarioId,
//                     envio.NomeRemetente,
//                     envio.Endereco,
//                     envio.CepOrigem,
//                     envio.CepDestino,
//                     envio.Peso,
//                     envio.LarguraCaixa,
//                     envio.AlturaCaixa,
//                     envio.ComprimentoCaixa,
//                     envio.FreteId,
//                     envio.CreatedAt
//                 });
//             }
//             catch
//             {
//                 return BadRequest(new { mensagem = "Erro ao obter detalhes do envio." });
//             }
//         }

//         [HttpGet]
//         public async Task<IActionResult> List([FromQuery] EnvioQueryParams qp, CancellationToken ct = default)
//         {
//             var query = _db.Envios.AsQueryable();

//             if (qp.UsuarioId.HasValue) query = query.Where(e => e.UsuarioId == qp.UsuarioId.Value);
//             if (!string.IsNullOrWhiteSpace(qp.CepDestino)) query = query.Where(e => e.CepDestino == qp.CepDestino);
//             if (!string.IsNullOrWhiteSpace(qp.Status)) query = query.Where(e => e.Status == qp.Status);

//             var total = await query.CountAsync(ct);
//             var items = await query
//                 .OrderByDescending(e => e.CreatedAt)
//                 .Skip((qp.Page - 1) * Math.Max(1, qp.PageSize))
//                 .Take(Math.Max(1, qp.PageSize))
//                 .Select(e => new {
//                     e.Id, e.NomeRemetente, e.CepOrigem, e.CepDestino, e.Status, e.CreatedAt
//                 })
//                 .ToListAsync(ct);

//             return Ok(new { Query = qp, Total = total, Items = items });
//         }

//         [HttpPatch("{id:guid}")]
//         public async Task<IActionResult> Patch(Guid id, [FromBody] EnvioUpdateDto dto, CancellationToken ct = default)
//         {
//             if (!ModelState.IsValid) return BadRequest(ModelState);

//             var envio = await _db.Envios.FirstOrDefaultAsync(e => e.Id == id, ct);
//             if (envio == null) return NotFound();

//             // aplicar patch simples a campos permitidos
//             if (!string.IsNullOrWhiteSpace(dto.Endereco)) envio.Endereco = dto.Endereco;
//             if (!string.IsNullOrWhiteSpace(dto.CepDestino)) envio.CepDestino = dto.CepDestino;

//             try
//             {
//                 await _db.SaveChangesAsync(ct);
//                 return NoContent();
//             }
//             catch
//             {
//                 return BadRequest(new { mensagem = "Erro ao aplicar atualização." });
//             }
//         }

//         [HttpDelete("{id:guid}")]
//         public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
//         {
//             try
//             {
//                 var envio = await _db.Envios.FirstOrDefaultAsync(e => e.Id == id, ct);
//                 if (envio == null) return NotFound();

//                 _db.Envios.Remove(envio);
//                 await _db.SaveChangesAsync(ct);
//                 return NoContent();
//             }
//             catch
//             {
//                 return BadRequest(new { mensagem = "Erro ao deletar o envio." });
//             }
//         }

//         [HttpGet("{id:guid}/status")]
//         public async Task<IActionResult> Status(Guid id, CancellationToken ct = default)
//         {
//             var envio = await _db.Envios.FirstOrDefaultAsync(e => e.Id == id, ct);
//             if (envio == null) return NotFound();

//             // retornar status real se existir; caso contrário, stub
//             return Ok(new
//             {
//                 Id = envio.Id,
//                 Status = string.IsNullOrWhiteSpace(envio.Status) ? "Em processamento" : envio.Status,
//                 Events = Array.Empty<object>()
//             });
//         }

//         // DTOs e helpers mínimos para compilar; mova para arquivos próprios conforme necessário
//         public record EnvioCreateDto(Guid UsuarioId, string NomeRemetente, string Endereco, string CepOrigem, string CepDestino, decimal Peso, decimal Largura, decimal Altura, decimal Comprimento, Guid? FreteId = null);
//         public record EnvioUpdateDto(string? Endereco, string? CepDestino);
//         public record EnvioQueryParams(Guid? UsuarioId, string? CepDestino, string? Status, int Page = 1, int PageSize = 20);
//         public record FreteQuoteRequest(string CepOrigem, string CepDestino, decimal Peso, decimal Largura, decimal Altura, decimal Comprimento);
//         public record FreteOptionDto { public string Servico { get; init; } = ""; public decimal Valor { get; init; } public int Prazo { get; init; } }
//     }
// }