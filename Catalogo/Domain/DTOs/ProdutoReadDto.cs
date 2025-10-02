namespace Catalogo.Domain.DTOs
{
    public class ProdutoReadDto
    {
        public Guid ProdutoId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public decimal Preco { get; set; }
        public List<CategoriaReadDto> Categorias { get; set; } = new();
        public int Estoque { get; set; }    
    }
}
