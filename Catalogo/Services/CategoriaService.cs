using Catalogo.Domain.DTOs;
using Catalogo.Domain.Entities;
using Catalogo.Repositories;
using Catalogo.Validators; 

namespace Catalogo.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IProdutoRepository _produtoRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository, IProdutoRepository produtoRepository)
        {
            _categoriaRepository = categoriaRepository;
            _produtoRepository = produtoRepository;
        }

        public async Task<CategoriaReadDto> CreateAsync(CategoriaCreateDto categoriaDto)
        {
            var validator = new CategoriaCreateValidator();
            var validationResult = validator.Validate(categoriaDto);

            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new FluentValidation.ValidationException($"Erro de validação: {errors}");
            }

            var categoriaExistente = await _categoriaRepository.GetByNameAsync(categoriaDto.Nome);
            if (categoriaExistente != null)
                throw new FluentValidation.ValidationException("Já existe uma categoria com esse nome.");

            var categoria = new Categoria
            {
                CategoriaId = Guid.NewGuid(),
                Nome = categoriaDto.Nome
            };

            await _categoriaRepository.AddAsync(categoria);
            await _categoriaRepository.SaveChangesAsync();

            return ToReadDto(categoria);
        }

        public async Task<IEnumerable<CategoriaReadDto>> GetAllAsync()
        {
            var categorias = await _categoriaRepository.GetAllAsync();
            return categorias.Select(ToReadDto);
        }

        public async Task<CategoriaReadDto?> GetByIdAsync(Guid id)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(id);
            return categoria == null ? null : ToReadDto(categoria);
        }

        public async Task<IEnumerable<ProdutoReadDto>> GetProdutosAsync(Guid categoriaId)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(categoriaId);
            if (categoria == null)
                throw new FluentValidation.ValidationException("Categoria não encontrada.");

            var produtos = categoria.ProdutoCategorias
                .Select(pc => pc.Produto)
                .Distinct()
                .ToList();

            return produtos.Select(p => new ProdutoReadDto
            {
                ProdutoId = p.ProdutoId,
                Nome = p.Nome,
                Descricao = p.Descricao,
                Preco = p.Preco,
                Estoque = p.Estoque,
                Categorias = p.ProdutoCategorias
                    .Select(pc => new CategoriaReadDto
                    {
                        Id = pc.Categoria.CategoriaId,
                        Nome = pc.Categoria.Nome
                    })
                    .ToList()
            });
        }

        public async Task DeleteAsync(Guid id)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(id);
            if (categoria == null)
                throw new FluentValidation.ValidationException("Categoria não encontrada.");

            var defaultCat = await _categoriaRepository.GetByNameAsync("Sem Categoria");
            if (defaultCat == null)
                throw new FluentValidation.ValidationException("Categoria padrão 'Sem Categoria' não encontrada.");

            var produtosRelacionados = categoria.ProdutoCategorias
                .Select(pc => pc.Produto)
                .Distinct()
                .ToList();

            await _categoriaRepository.RemoveAsync(categoria);
            await _categoriaRepository.SaveChangesAsync();

            foreach (var produto in produtosRelacionados)
            {
                var produtoCompleto = await _produtoRepository.GetByIdAsync(produto.ProdutoId);
                if (produtoCompleto != null && !produtoCompleto.ProdutoCategorias.Any())
                {
                    produtoCompleto.ProdutoCategorias.Add(new ProdutoCategoria
                    {
                        ProdutoId = produtoCompleto.ProdutoId,
                        CategoriaId = defaultCat.CategoriaId
                    });
                    await _produtoRepository.UpdateAsync(produtoCompleto);
                }
            }

            await _produtoRepository.SaveChangesAsync();
        }

        public async Task<CategoriaReadDto> UpdateAsync(Guid id, CategoriaCreateDto categoriaDto)
        {
            var validator = new CategoriaCreateValidator();
            var validationResult = validator.Validate(categoriaDto);

            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new FluentValidation.ValidationException($"Erro de validação: {errors}");
            }

            var categoria = await _categoriaRepository.GetByIdAsync(id);
            if (categoria == null)
                throw new FluentValidation.ValidationException("Categoria não encontrada.");

            var categoriaExistente = await _categoriaRepository.GetByNameAsync(categoriaDto.Nome);
            if (categoriaExistente != null && categoriaExistente.CategoriaId != id)
                throw new FluentValidation.ValidationException("Já existe uma categoria com esse nome.");

            categoria.Nome = categoriaDto.Nome;

            await _categoriaRepository.UpdateAsync(categoria);
            await _categoriaRepository.SaveChangesAsync();

            return ToReadDto(categoria);
        }

        private CategoriaReadDto ToReadDto(Categoria categoria)
        {
            return new CategoriaReadDto
            {
                Id = categoria.CategoriaId,
                Nome = categoria.Nome
            };
        }
    }
}
