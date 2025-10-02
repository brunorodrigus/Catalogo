namespace Catalogo.Domain.Entities
{
    public class Categoria
    {
        public Guid CategoriaId { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty; 
        public ICollection<ProdutoCategoria> ProdutoCategorias { get; set; } = new List<ProdutoCategoria>();

    }
}
