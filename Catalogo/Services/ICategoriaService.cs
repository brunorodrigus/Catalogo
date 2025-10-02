using Catalogo.Domain.DTOs;

namespace Catalogo.Services
{
    public interface ICategoriaService
    {
        Task<CategoriaReadDto> CreateAsync(CategoriaCreateDto categoriaDto);
        Task<IEnumerable<CategoriaReadDto>> GetAllAsync();
        Task<CategoriaReadDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<ProdutoReadDto>> GetProdutosAsync(Guid categoriaId);
        Task DeleteAsync(Guid id);
    }

}
