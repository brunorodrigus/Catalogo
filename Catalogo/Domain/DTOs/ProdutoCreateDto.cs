namespace Catalogo.Domain.DTOs
{
    public class ProdutoCreateDto
    {
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
        public List<Guid> CategoriaIds { get; set; } = new();
    }
}
