using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EnvioRapido.Domain.Models;

namespace EnvioRapido.Application.Interfaces
{
    public interface ICotacaoApiService
    {
        Task<CotacaoResponse> GetCotacaoAsync(string moeda);
    }
}