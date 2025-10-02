using Catalogo.Domain.DTOs;
using Catalogo.Services;
using Microsoft.AspNetCore.Mvc;

namespace Catalogo.Controllers
{
    [ApiController]
    [Route("api/produtos")]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoService _service;
        public ProdutoController(IProdutoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var produtos = await _service.GetAllAsync();
            return Ok(produtos);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var produto = await _service.GetByIdAsync(id);
            if (produto == null)
                return NotFound();
            return Ok(produto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProdutoCreateDto produtoDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var createdProduto = await _service.CreateAsync(produtoDto);
            return CreatedAtAction(nameof(GetById), new { id = createdProduto.ProdutoId }, createdProduto);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var produto = await _service.GetByIdAsync(id);
            if (produto == null)
                return NotFound();
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ProdutoUpdateDto produtoDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingProduto = await _service.GetByIdAsync(id);
            if (existingProduto == null)
                return NotFound();

            var updatedProduto = await _service.UpdateAsync(id, produtoDto);
            return Ok(updatedProduto);
        }

        [HttpGet("{produtoId:guid}/categorias")]
        public async Task<IActionResult> GetCategoriasByProdutoId(Guid produtoId)
        {
            var produtos = await _service.GetCategoriasAsync(produtoId);
            return Ok(produtos);
        }
    }
}
