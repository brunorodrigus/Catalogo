namespace Catalogo.Domain.Entities
{
    public class ProdutoCategoria
    {
        public Guid ProdutoId { get; set; }
        public Produto Produto { get; set; } = null!;
        public Guid CategoriaId { get; set; }
        public Categoria Categoria { get; set; } = null!;
    }
}
