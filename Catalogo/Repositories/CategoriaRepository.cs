using Catalogo.Data;
using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalogo.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AppDbContext _context;
        public CategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Categoria categoria) =>
            await _context.Categorias.AddAsync(categoria);

        public async Task<IEnumerable<Categoria>> GetAllAsync() =>
            await _context.Categorias.ToListAsync();

        public async Task<Categoria?> GetByIdAsync(Guid id) => 
            await _context.Categorias.Include(c => c.ProdutoCategorias)
                 .ThenInclude(pc => pc.Produto)
              .FirstOrDefaultAsync(c => c.CategoriaId == id);


        public async Task<Categoria?> GetByNameAsync(string nome) =>
            await _context.Categorias.FirstOrDefaultAsync(c => c.Nome == nome);

        public async Task UpdateAsync(Categoria categoria)
        {
            _context.Categorias.Update(categoria);
            await Task.CompletedTask;
        }

        public async Task RemoveAsync(Categoria categoria)
        {
            _context.Categorias.Remove(categoria);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync() =>
            await _context.SaveChangesAsync();
    }
}
