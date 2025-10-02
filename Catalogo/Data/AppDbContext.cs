using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalogo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Produto> Produtos { get; set; }   

        public DbSet<ProdutoCategoria> ProdutoCategorias { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>().HasIndex(x => x.Nome).IsUnique();
            modelBuilder.Entity<Produto>().HasIndex(x => x.Nome).IsUnique();

            modelBuilder.Entity<ProdutoCategoria>()
           .HasKey(pc => new { pc.ProdutoId, pc.CategoriaId });

            modelBuilder.Entity<ProdutoCategoria>()
                .HasOne(pc => pc.Produto)
                .WithMany(p => p.ProdutoCategorias)
                .HasForeignKey(pc => pc.ProdutoId);

            modelBuilder.Entity<ProdutoCategoria>()
                .HasOne(pc => pc.Categoria)
                .WithMany(c => c.ProdutoCategorias)
                .HasForeignKey(pc => pc.CategoriaId);


            base.OnModelCreating(modelBuilder);
        }
    }
}
