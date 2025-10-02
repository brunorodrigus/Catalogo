using Bogus;
using Catalogo.Domain.DTOs;
using Catalogo.Domain.Entities;
using Catalogo.Repositories;
using Catalogo.Services;
using Moq;

namespace Catalogo.Tests;

public class CategoriaServiceTests
{
    [Fact]
    public async Task RetornaErroQuandoNomeCategoriaExistente()
    {
        // Gera categoria fake com Bogus
        var categoriaFake = new Faker<Categoria>()
            .RuleFor(c => c.CategoriaId, f => Guid.NewGuid())
            .RuleFor(c => c.Nome, f => f.Commerce.Categories(1)[0])
            .Generate();

        // Gera CategoriaCreateDto fake com mesmo nome
        var categoriaDtoFake = new Faker<CategoriaCreateDto>()
            .RuleFor(c => c.Nome, f => categoriaFake.Nome)
            .Generate();

        var mockCategoriaRepo = new Mock<ICategoriaRepository>();
        var mockProdutoRepo = new Mock<IProdutoRepository>();

        // Simula que já existe uma categoria com o mesmo nome
        mockCategoriaRepo.Setup(r => r.GetByNameAsync(categoriaFake.Nome))
            .ReturnsAsync(categoriaFake);

        var service = new CategoriaService(mockCategoriaRepo.Object, mockProdutoRepo.Object);

        var ex = await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
            service.CreateAsync(categoriaDtoFake));

        Assert.Contains("categoria", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task RetornaErroQuandoCategoriaNulaOuVazia()
    {
        var mockCategoriaRepo = new Mock<ICategoriaRepository>();
        var mockProdutoRepo = new Mock<IProdutoRepository>();
        var service = new CategoriaService(mockCategoriaRepo.Object, mockProdutoRepo.Object);

        // Nome nulo
        var ex1 = await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
            service.CreateAsync(new CategoriaCreateDto { Nome = null! }));

        Assert.Contains("Nome é obrigatório", ex1.Message);

        // Nome vazio
        var ex2 = await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
            service.CreateAsync(new CategoriaCreateDto { Nome = "" }));

        Assert.Contains("Nome é obrigatório", ex2.Message);
    }

    [Fact]
    public async Task RetornaErroAoCriarCategoriaComMenosDeTresCaracteres()
    {
        var mockCategoriaRepo = new Mock<ICategoriaRepository>();
        var mockProdutoRepo = new Mock<IProdutoRepository>();
        var service = new CategoriaService(mockCategoriaRepo.Object, mockProdutoRepo.Object);

        var ex = await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
            service.CreateAsync(new CategoriaCreateDto { Nome = "ca" }));

        Assert.Contains("Nome deve ter ao menos 3 caracteres", ex.Message);
    }
}
