using Catalogo.Data;
using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalogo.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;
        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Produto produto) =>
            await _context.Produtos.AddAsync(produto);

        public async Task<IEnumerable<Produto>> GetAllAsync() => 
            await _context.Produtos
             .Include(p => p.ProdutoCategorias)
                .ThenInclude(pc => pc.Categoria)
             .ToListAsync();

        public async Task<Produto?> GetByIdAsync(Guid id) => await _context.Produtos
             .Include(p => p.ProdutoCategorias)
                .ThenInclude(pc => pc.Categoria)
             .FirstOrDefaultAsync(p => p.ProdutoId == id);

        public async Task UpdateAsync(Produto produto)
        {
            _context.Produtos.Update(produto);
            await Task.CompletedTask;
        }

        public async Task RemoveAsync(Produto produto)
        {
            _context.Produtos.Remove(produto);
            await Task.CompletedTask;
        }

        public async Task<Produto?> GetByNameAsync(string nome) =>
           await _context.Produtos.FirstOrDefaultAsync(x => x.Nome == nome);

        public Task SaveChangesAsync() =>
           _context.SaveChangesAsync();
    }
}
