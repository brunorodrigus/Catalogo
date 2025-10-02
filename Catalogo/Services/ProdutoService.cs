using Catalogo.Domain.DTOs;
using Catalogo.Domain.Entities;
using Catalogo.Repositories;
using Catalogo.Validators;

namespace Catalogo.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly ICategoriaRepository _categoriaRepository;

        public ProdutoService(IProdutoRepository produtoRepository, ICategoriaRepository categoriaRepository)
        {
            _produtoRepository = produtoRepository;
            _categoriaRepository = categoriaRepository;
        }

        public async Task<IEnumerable<ProdutoReadDto>> GetAllAsync()
        {
            var produtos = await _produtoRepository.GetAllAsync();
            return produtos.Select(ToReadDto);
        }

        public async Task<ProdutoReadDto?> GetByIdAsync(Guid id)
        {
            var produto = await _produtoRepository.GetByIdAsync(id);
            return produto == null ? null : ToReadDto(produto);

        }

        public async Task<ProdutoReadDto> CreateAsync(ProdutoCreateDto produtoDto)
        {
            var validator = new ProdutoCreateValidator();
            var validationResult = validator.Validate(produtoDto);

            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new FluentValidation.ValidationException(errors);
            }

            var produtoExistente = await _produtoRepository.GetByNameAsync(produtoDto.Nome);
            if (produtoExistente != null) throw new FluentValidation.ValidationException("Já existe produto com esse nome.");

            var categorias = new List<Categoria>();
            if (produtoDto.CategoriaIds.Any())
            {
                foreach (var catId in produtoDto.CategoriaIds.Distinct())
                {
                    var c = await _categoriaRepository.GetByIdAsync(catId);
                    if (c == null) throw new FluentValidation.ValidationException($"Categoria {catId} não encontrada.");
                    categorias.Add(c);
                }
            }
            else
            {
                var defaultCat = await _categoriaRepository.GetByNameAsync("Sem Categoria");
                if (defaultCat == null) throw new FluentValidation.ValidationException("Categoria padrão 'Sem Categoria' não encontrada.");
                else categorias.Add(defaultCat);
            }
            var produto = new Produto
            {
                Nome = produtoDto.Nome,
                Descricao = produtoDto.Descricao ?? string.Empty,
                Preco = produtoDto.Preco,
                Estoque = produtoDto.Estoque,
            };

            foreach (var c in categorias)
            {
                produto.ProdutoCategorias.Add(new ProdutoCategoria { Produto = produto, Categoria = c, CategoriaId = c.CategoriaId });
            }
            await _produtoRepository.AddAsync(produto);
            await _produtoRepository.SaveChangesAsync();

            return ToReadDto(produto);
        }

        public async Task<ProdutoReadDto> UpdateAsync(Guid id, ProdutoUpdateDto dto)
        {
            var validator = new ProdutoUpdateValidator();
            var validationResult = validator.Validate(dto);

            if (!validationResult.IsValid)
            {
                var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new FluentValidation.ValidationException(errors);
            }

            var produto = await _produtoRepository.GetByIdAsync(id);
            if (produto == null) throw new ApplicationException("Produto não encontrado.");

            if (!string.Equals(produto.Nome, dto.Nome, StringComparison.OrdinalIgnoreCase))
            {
                var produtoExistente = await _produtoRepository.GetByNameAsync(dto.Nome);
                if (produtoExistente != null && produtoExistente.ProdutoId != id) throw new FluentValidation.ValidationException("Já existe produto com esse nome.");
            }

            var categorias = new List<Categoria>();
            if (dto.CategoriaIds.Any())
            {
                foreach (var catId in dto.CategoriaIds.Distinct())
                {
                    var c = await _categoriaRepository.GetByIdAsync(catId);
                    if (c == null) throw new FluentValidation.ValidationException($"Categoria {catId} não encontrada.");
                    categorias.Add(c);
                }
            }
            else
            {
                var defaultCat = await _categoriaRepository.GetByNameAsync("Sem Categoria");
                if (defaultCat == null) throw new FluentValidation.ValidationException("Categoria padrão 'Sem Categoria' não encontrada.");
                else categorias.Add(defaultCat);
            }

            if (dto.Estoque < 5 && !dto.PermiteAlterarSemValidarQuantidade)
                throw new FluentValidation.ValidationException("Estoque não pode ser menor que 5 sem parâmetro especial.");

            produto.Nome = dto.Nome;
            produto.Descricao = dto.Descricao ?? string.Empty;
            produto.Preco = dto.Preco;
            produto.Estoque = dto.Estoque;

            produto.ProdutoCategorias.Clear();
            foreach (var c in categorias)
            {
                produto.ProdutoCategorias.Add(new ProdutoCategoria { ProdutoId = produto.ProdutoId, CategoriaId = c.CategoriaId });
            }

            await _produtoRepository.UpdateAsync(produto);
            await _produtoRepository.SaveChangesAsync();

            var updated = await _produtoRepository.GetByIdAsync(produto.ProdutoId);

            return ToReadDto(produto);
        }

        public async Task DeleteAsync(Guid id)
        {
            var produto = await _produtoRepository.GetByIdAsync(id);
            if (produto == null) throw new KeyNotFoundException("Produto não encontrado.");


            if (produto.Estoque > 0)
                throw new FluentValidation.ValidationException("Produto com estoque maior que zero não pode ser removido.");

            if (produto.ProdutoCategorias.Any())
            {
                produto.ProdutoCategorias.Clear();
                await _produtoRepository.UpdateAsync(produto);
                await _produtoRepository.SaveChangesAsync();
            }

            await _produtoRepository.RemoveAsync(produto);
            await _produtoRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<CategoriaReadDto>> GetCategoriasAsync(Guid produtoId)
        {
            var produto = await _produtoRepository.GetByIdAsync(produtoId);
            if (produto == null)
                throw new FluentValidation.ValidationException("Produto não encontrado.");

            var categorias = produto.ProdutoCategorias
                .Select(pc => pc.Categoria)
                .Distinct()
                .ToList();

            return categorias.Select(c => new CategoriaReadDto
            {
                Id = c.CategoriaId,
                Nome = c.Nome               
            }).ToList();
        }


        private ProdutoReadDto ToReadDto(Produto produto)
        {
            return new ProdutoReadDto
            {
                ProdutoId = produto.ProdutoId,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                Preco = produto.Preco,
                Estoque = produto.Estoque,
                Categorias = produto.ProdutoCategorias.Select(pc => new CategoriaReadDto { Id = pc.Categoria.CategoriaId, Nome = pc.Categoria.Nome }).ToList()
            };
        }
    }
}
