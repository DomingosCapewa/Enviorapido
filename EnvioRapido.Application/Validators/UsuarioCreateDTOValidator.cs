using FluentValidation;
using EnvioRapido.Application.DTOs;

namespace EnvioRapido.Application.Validators
{
    public class UsuarioCreateDTOValidator : AbstractValidator<UsuarioCreateDTO>
    {
        public UsuarioCreateDTOValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O nome é obrigatório.")
                .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("O e-mail é obrigatório.")
                .EmailAddress().WithMessage("E-mail inválido.")
                .MaximumLength(255).WithMessage("O e-mail deve ter no máximo 255 caracteres.");

            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage("A senha é obrigatória.")
                .Length(6, 100).WithMessage("A senha deve ter entre 6 e 100 caracteres.");
        }
    }
}
