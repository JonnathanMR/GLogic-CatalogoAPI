using CatalogoAPI.Models;
using CatalogoAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : Controller
    {
        private readonly CategoriaService _categoriaService;
        public CategoriaController(CategoriaService categoriaService) => _categoriaService = categoriaService;

        /// <summary>
        /// Endpoint para obtener todas las categorías disponibles en el sistema.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Categoria>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategorias()
        {
            var categorias = await _categoriaService.GetCategoriasAsync();

            return Ok(categorias);
        }

        /// <summary>
        /// Endpoint para obtener una categoría específica por su ID. Si la categoría no existe, se devuelve un estado 404 Not Found.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCategoria(int id)
        {
            var categoria = await _categoriaService.GetCategoriaByIdAsync(id);
            if (categoria is null)
                return NotFound();
            return Ok(categoria);
        }

        /// <summary>
        /// Endpoint para crear una nueva categoría en el sistema. 
        /// Recibe un objeto Categoria en el cuerpo de la solicitud y devuelve la categoría creada con un estado 201 Created. 
        /// Si los datos proporcionados no son válidos, se devuelve un estado 400 Bad Request.
        /// </summary>
        /// <param name="categoria"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(Categoria), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateCategoria([FromBody] Categoria categoria)
        {
            var createdCategoria = await _categoriaService.CreateCategoriaAsync(categoria);
            return CreatedAtAction(nameof(GetCategoria), new { id = createdCategoria.IdCategoria }, createdCategoria);
        }

        /// <summary>
        /// Endpoint para eliminar una categoría existente por su ID. Si la categoría no existe, se devuelve un estado 404 Not Found.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            var categoria = await _categoriaService.GetCategoriaByIdAsync(id);
            if (categoria is null)
                return NotFound();
            await _categoriaService.DeleteCategoriaAsync(id);
            return NoContent();

        }

        /// <summary>
        /// Endpoint para actualizar una categoría existente. 
        /// Recibe un objeto Categoria con los datos actualizados en el cuerpo de la solicitud.
        /// </summary>
        /// <param name="categoria"></param>
        /// <returns></returns>
        [HttpPut]
        [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCategoria([FromBody] Categoria categoria)
        {
            var existingCategoria = await _categoriaService.GetCategoriaByIdAsync(categoria.IdCategoria);
            if (existingCategoria is null)
                return NotFound();
            var updatedCategoria = await _categoriaService.UpdateCategoriaAsync(categoria.IdCategoria, categoria);
            return Ok(updatedCategoria);
        }
    }
}
