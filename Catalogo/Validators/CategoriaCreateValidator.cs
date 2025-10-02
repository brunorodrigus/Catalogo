using Catalogo.Domain.DTOs;
using FluentValidation;

namespace Catalogo.Validators
{
    public class CategoriaCreateValidator : AbstractValidator<CategoriaCreateDto>
    {
        public CategoriaCreateValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("Nome é obrigatório.")
                .MinimumLength(3).WithMessage("Nome deve ter ao menos 3 caracteres.");
        }
    }
}
