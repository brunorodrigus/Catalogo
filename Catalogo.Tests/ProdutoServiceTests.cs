using Bogus;
using Catalogo.Domain.DTOs;
using Catalogo.Domain.Entities;
using Catalogo.Repositories;
using Catalogo.Services;
using Moq;

namespace Catalogo.Tests;

public class ProdutoServiceTests
{
    [Fact]
    public async Task RetornaErroQuandoNomeDeProdutoExistente()
    {
        // Gera categoria fake com Bogus
        var categoriaFake = new Faker<Categoria>()
            .RuleFor(c => c.CategoriaId, f => Guid.NewGuid())
            .RuleFor(c => c.Nome, f => f.Commerce.Categories(1)[0])
            .Generate();

        // Gera produto existente fake com Bogus
        var produtoExistente = new Faker<Produto>()
            .RuleFor(p => p.ProdutoId, f => Guid.NewGuid())
            .RuleFor(p => p.Nome, f => "produto 1")
            .Generate();

        // Gera ProdutoCreateDto fake com Bogus
        var produtoDtoFake = new Faker<ProdutoCreateDto>()
            .RuleFor(p => p.Nome, f => "produto 1")
            .RuleFor(p => p.Descricao, f => f.Commerce.ProductDescription())
            .RuleFor(p => p.Preco, f => f.Random.Decimal(10, 1000))
            .RuleFor(p => p.Estoque, f => f.Random.Int(1, 100))
            .RuleFor(p => p.CategoriaIds, f => new List<Guid> { categoriaFake.CategoriaId })
            .Generate();

        var mockProdutoRepo = new Mock<IProdutoRepository>();
        var mockCategoriaRepo = new Mock<ICategoriaRepository>();

        // Simula que já existe um produto com o mesmo nome
        mockProdutoRepo.Setup(r => r.GetByNameAsync("produto 1"))
            .ReturnsAsync(produtoExistente);

        // Simula que a categoria existe
        mockCategoriaRepo.Setup(r => r.GetByIdAsync(categoriaFake.CategoriaId))
            .ReturnsAsync(categoriaFake);

        var service = new ProdutoService(mockProdutoRepo.Object, mockCategoriaRepo.Object);

        var ex = await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => service.CreateAsync(produtoDtoFake));
        Assert.Contains("Já existe produto", ex.Message);
    }

    [Fact]
    public async Task RetornaErroQuandoCategoriaNaoForEncontrada()
    {
        // Gera categoria fake com Bogus
        var categoriaFake = new Faker<Categoria>()
            .RuleFor(c => c.CategoriaId, f => Guid.NewGuid())
            .RuleFor(c => c.Nome, f => f.Commerce.Categories(1)[0])
            .Generate();

        // Gera ProdutoCreateDto fake com Bogus
        var produtoFake = new Faker<ProdutoCreateDto>()
            .RuleFor(p => p.Nome, f => "produto 1")
            .RuleFor(p => p.Descricao, f => f.Commerce.ProductDescription())
            .RuleFor(p => p.Preco, f => f.Random.Decimal(10, 1000))
            .RuleFor(p => p.Estoque, f => f.Random.Int(1, 100))
            .RuleFor(p => p.CategoriaIds, f => new List<Guid> { categoriaFake.CategoriaId })
            .Generate();

        var mockProdutoRepo = new Mock<IProdutoRepository>();
        var mockCategoriaRepo = new Mock<ICategoriaRepository>();

        // Simula que a categoria não existe (retorna null)
        mockCategoriaRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Categoria?)null);

        var service = new ProdutoService(mockProdutoRepo.Object, mockCategoriaRepo.Object);

        var ex = await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => service.CreateAsync(produtoFake));
        Assert.Contains("Categoria", ex.Message);
    }

    [Fact]
    public async Task RetornaErroQuandoEstoqueMenorQueCinco()
    {
        // Gera categoria fake com Bogus
        var categoriaFake = new Faker<Categoria>()
            .RuleFor(c => c.CategoriaId, f => Guid.NewGuid())
            .RuleFor(c => c.Nome, f => f.Commerce.Categories(1)[0])
            .Generate();

        // Gera produto fake com Bogus
        var produtoFake = new Faker<Produto>()
            .RuleFor(p => p.ProdutoId, f => Guid.NewGuid())
            .RuleFor(p => p.Nome, f => f.Commerce.ProductName())
            .Generate();

        // Gera ProdutoUpdateDto com estoque menor que 5
        var produtoDto = new Faker<ProdutoUpdateDto>()
            .RuleFor(p => p.Nome, f => produtoFake.Nome)
            .RuleFor(p => p.Descricao, f => f.Commerce.ProductDescription())
            .RuleFor(p => p.Preco, f => f.Random.Decimal(10, 1000))
            .RuleFor(p => p.Estoque, f => 3)
            .RuleFor(p => p.PermiteAlterarSemValidarQuantidade, f => false)
            .RuleFor(p => p.CategoriaIds, f => new List<Guid> { categoriaFake.CategoriaId })
            .Generate();

        var mockProdutoRepo = new Mock<IProdutoRepository>();
        var mockCategoriaRepo = new Mock<ICategoriaRepository>();

        // Simula que o produto existe
        mockProdutoRepo.Setup(r => r.GetByIdAsync(produtoFake.ProdutoId))
            .ReturnsAsync(produtoFake);

        // Simula que a categoria existe
        mockCategoriaRepo.Setup(r => r.GetByIdAsync(categoriaFake.CategoriaId))
            .ReturnsAsync(categoriaFake);

        var service = new ProdutoService(mockProdutoRepo.Object, mockCategoriaRepo.Object);

        var ex = await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => service.UpdateAsync(produtoFake.ProdutoId, produtoDto));
        Assert.Contains("Estoque", ex.Message);
    }

    [Fact]
    public async Task RetornaErroAoDeletarProdutoComEstoqueMaiorQueZero()
    {
        // Gera categoria fake com Bogus
        var categoriaFake = new Faker<Categoria>()
            .RuleFor(c => c.CategoriaId, f => Guid.NewGuid())
            .RuleFor(c => c.Nome, f => f.Commerce.Categories(1)[0])
            .Generate();

        // Gera produto fake com estoque maior que zero
        var produtoFake = new Faker<Produto>()
            .RuleFor(p => p.ProdutoId, f => Guid.NewGuid())
            .RuleFor(p => p.Nome, f => f.Commerce.ProductName())
            .RuleFor(p => p.Estoque, f => 5)
            .RuleFor(p => p.ProdutoCategorias, f => new List<ProdutoCategoria>
            {
            new ProdutoCategoria { ProdutoId = Guid.NewGuid(), CategoriaId = categoriaFake.CategoriaId, Categoria = categoriaFake }
            })
            .Generate();

        var mockProdutoRepo = new Mock<IProdutoRepository>();
        var mockCategoriaRepo = new Mock<ICategoriaRepository>();

        // Simula que o produto existe
        mockProdutoRepo.Setup(r => r.GetByIdAsync(produtoFake.ProdutoId))
            .ReturnsAsync(produtoFake);

        var service = new ProdutoService(mockProdutoRepo.Object, mockCategoriaRepo.Object);

        var ex = await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => service.DeleteAsync(produtoFake.ProdutoId));
        Assert.Contains("estoque", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

}
