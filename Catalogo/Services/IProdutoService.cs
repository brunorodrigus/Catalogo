using Catalogo.Domain.DTOs;

namespace Catalogo.Services
{
    public interface IProdutoService
    {
        Task<IEnumerable<ProdutoReadDto>> GetAllAsync();
        Task<ProdutoReadDto?> GetByIdAsync(Guid id);
        Task<ProdutoReadDto> UpdateAsync(Guid id, ProdutoUpdateDto dto);
        Task<ProdutoReadDto> CreateAsync(ProdutoCreateDto produtoDto);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<CategoriaReadDto>> GetCategoriasAsync(Guid produtoId);
    }
}
