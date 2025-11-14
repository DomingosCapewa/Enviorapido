using FluentValidation;
using EnvioRapido.Application.DTOs;

namespace EnvioRapido.Application.Validators
{
    public class EnviosDTOValidator : AbstractValidator<EnviosDTO>
    {
        public EnviosDTOValidator()
        {
            RuleFor(x => x.NomeRemetente)
                .NotEmpty().WithMessage("O nome do remetente é obrigatório.")
                .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");

            RuleFor(x => x.CepOrigem)
                .NotEmpty().WithMessage("O CEP de origem é obrigatório.")
                .MaximumLength(9).WithMessage("O CEP de origem deve ter no máximo 9 caracteres.");

            RuleFor(x => x.CepDestino)
                .NotEmpty().WithMessage("O CEP de destino é obrigatório.")
                .MaximumLength(9).WithMessage("O CEP de destino deve ter no máximo 9 caracteres.");

            RuleFor(x => x.LarguraCaixa)
                .GreaterThan(0).WithMessage("A largura da caixa deve ser maior que zero.");

            RuleFor(x => x.AlturaCaixa)
                .GreaterThan(0).WithMessage("A altura da caixa deve ser maior que zero.");

            RuleFor(x => x.ComprimentoCaixa)
                .GreaterThan(0).WithMessage("O comprimento da caixa deve ser maior que zero.");

            RuleFor(x => x.Peso)
                .GreaterThan(0).WithMessage("O peso deve ser maior que zero.");
        }
    }
}
