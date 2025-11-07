using System.ComponentModel.DataAnnotations;

namespace EnvioRapido.Application.DTOs
{
    public class UsuarioLoginDTO
    {
        [Required(ErrorMessage = "O email é obrigatório.")]
        public string Email { get; set; }

          [Required(ErrorMessage = "A senha é obrigatória.")]
        public string Senha { get; set; }
    }
}