using Catalogo.Domain.DTOs;
using FluentValidation;

namespace Catalogo.Validators;

public class ProdutoCreateValidator : AbstractValidator<ProdutoCreateDto>
{
    public ProdutoCreateValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MinimumLength(3).WithMessage("Nome deve ter ao menos 3 caracteres");
        RuleFor(x => x.Preco)
            .GreaterThan(0).WithMessage("Preço deve ser maior que zero");
        RuleFor(x => x.Estoque)
            .GreaterThanOrEqualTo(0).WithMessage("Estoque deve ser um número inteiro não negativo.");
        RuleFor(x => x.CategoriaIds)
            .NotNull().WithMessage("CategoriaId é obrigatório");
    }
}
