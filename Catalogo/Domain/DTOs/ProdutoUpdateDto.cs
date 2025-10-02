namespace Catalogo.Domain.DTOs
{
    public class ProdutoUpdateDto
    {
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
        public bool PermiteAlterarSemValidarQuantidade { get; set; } = false;
        public List<Guid> CategoriaIds { get; set; } = new();

    }
}
