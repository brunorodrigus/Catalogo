using Catalogo.Domain.DTOs;
using Catalogo.Services;
using Microsoft.AspNetCore.Mvc;

namespace Catalogo.Controllers
{
    [ApiController]
    [Route("api/categorias")]
    public class CategoriaController : ControllerBase
    {

        private readonly ICategoriaService _service;
        public CategoriaController(ICategoriaService service)
        {
            _service = service;
        }   

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categorias = await _service.GetAllAsync();
            return Ok(categorias);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var categoria = await _service.GetByIdAsync(id);
            if (categoria == null)
                return NotFound();
            return Ok(categoria);
        }

        [HttpGet("{categoriaId:guid}/produtos")]
        public async Task<IActionResult> GetProdutosByCategoriaId(Guid categoriaId)
        {
            var produtos = await _service.GetProdutosAsync(categoriaId);
            return Ok(produtos);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoriaCreateDto categoriaDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var createdCategoria = await _service.CreateAsync(categoriaDto);
            return CreatedAtAction(nameof(GetById), new { id = createdCategoria.Id }, createdCategoria);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var categoria = await _service.GetByIdAsync(id);
            if (categoria == null)
                return NotFound();
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
