using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EnvioRapido.Application.DTOs
{
    public class UsuarioCreateDTO
    {
         public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
    }
}