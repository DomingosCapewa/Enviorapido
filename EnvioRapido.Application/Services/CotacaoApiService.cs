using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EnvioRapido.Application.Interfaces;
using EnvioRapido.Domain.Models;

namespace EnvioRapido.Application.Services
{
    public class CotacaoApiService : ICotacaoApiService
    {
        private readonly HttpClient _httpClient;
        public CotacaoApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public Task<CotacaoResponse> GetCotacaoAsync(string moeda)
        {
            throw new NotImplementedException();
        }
    }
}