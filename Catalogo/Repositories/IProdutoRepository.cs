using Catalogo.Domain.Entities;

namespace Catalogo.Repositories
{
    public interface IProdutoRepository
    {
        Task AddAsync(Produto produto);
        Task<IEnumerable<Produto>> GetAllAsync();
        Task<Produto?> GetByIdAsync(Guid id);
        Task<Produto?> GetByNameAsync(string nome);

        Task UpdateAsync(Produto produto);
        Task RemoveAsync(Produto produto);
        Task SaveChangesAsync();
    }
}
