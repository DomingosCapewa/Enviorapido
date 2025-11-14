using FluentValidation;
using EnvioRapido.Application.DTOs;

namespace EnvioRapido.Application.Validators
{
    public class UsuarioLoginDTOValidator : AbstractValidator<UsuarioLoginDTO>
    {
        public UsuarioLoginDTOValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("O email é obrigatório.")
                .EmailAddress().WithMessage("E-mail inválido.");

            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage("A senha é obrigatória.");
        }
    }
}
