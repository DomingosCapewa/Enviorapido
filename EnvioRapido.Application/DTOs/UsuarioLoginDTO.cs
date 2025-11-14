using System.ComponentModel.DataAnnotations;

namespace EnvioRapido.Application.DTOs
{
    public class UsuarioLoginDTO
    {
        [Required(ErrorMessage = "O email é obrigatório.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        public string Senha { get; set; } = string.Empty;
    }
}