using Catalogo.Domain.Entities;

namespace Catalogo.Repositories
{
    public interface ICategoriaRepository
    {
        Task AddAsync(Categoria categoria);
        Task<IEnumerable<Categoria>> GetAllAsync();
        Task<Categoria?> GetByIdAsync(Guid id);
        Task<Categoria?> GetByNameAsync(string nome);
        Task UpdateAsync(Categoria categoria);
        Task RemoveAsync(Categoria categoria);
        Task SaveChangesAsync();
    }
}
