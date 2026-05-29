using CatalogoAPI.Context;
using CatalogoAPI.Models;
using CatalogoAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubCategoriaController : Controller
    {
        private readonly SubCategoriaService _subCategoriaService;
        public SubCategoriaController(SubCategoriaService subCategoriaService) => _subCategoriaService = subCategoriaService;

        /// <summary>
        /// Endpoint para obtener todas las subcategorías disponibles en el sistema.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<SubCategoria>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSubCategorias()
        {
            var categorias = await _subCategoriaService.GetSubCategoriasAsync();

            return Ok(categorias);
        }

        /// <summary>
        /// Endpoint para obtener una subcategoría específica por su ID. Si la categoría no existe, se devuelve un estado 404 Not Found.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SubCategoria), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSubCategoria(int id)
        {
            var categoria = await _subCategoriaService.GetSubCategoriaByIdAsync(id);
            if (categoria is null)
                return NotFound();
            return Ok(categoria);
        }

        [HttpGet("categoria/{idCategoria}")]
        [ProducesResponseType(typeof(IEnumerable<SubCategoria>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSubCategoriasByCategoria(int idCategoria)
        {
            var subcategorias = await _subCategoriaService.GetSubCategoriasByCategoriaIdAsync(idCategoria);
            return Ok(subcategorias);
        }

        /// <summary>
        /// Endpoint para crear una nueva subcategoría en el sistema. 
        /// Se espera un objeto SubCategoria en el cuerpo de la solicitud. Si la creación es exitosa, 
        /// se devuelve un estado 201 Created junto con la subcategoría creada.
        /// </summary>
        /// <param name="subCategoria"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(SubCategoria), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateSubCategoria([FromBody] SubCategoria subCategoria)
        {
            var createdSubCategoria = await _subCategoriaService.CreateSubCategoriaAsync(subCategoria);
            return CreatedAtAction(nameof(GetSubCategoria), new { id = createdSubCategoria }, createdSubCategoria);
        }

        /// <summary>
        /// Endpoint para eliminar una subcategoría existente por su ID. 
        /// Si la subcategoría no existe, se devuelve un estado 404 Not Found.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSubCategoria(int id)
        {
            await _subCategoriaService.DeleteSubCategoriaAsync(id);
            return NoContent();
        }

        /// <summary>
        /// Endpoint para actualizar una subcategoría existente por su ID.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="subCategoria"></param>
        /// <returns></returns>
        [HttpPut]
        [ProducesResponseType(typeof(SubCategoria), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateSubCategoria(int id, [FromBody] SubCategoria subCategoria)
        {
            var existingSubCategoria = await _subCategoriaService.GetSubCategoriaByIdAsync(subCategoria.IdSubCategoria);
            if (existingSubCategoria is null)
                return NotFound();
            var updatedSubCategoria = await _subCategoriaService.UpdateSubCategoriaAsync(existingSubCategoria.IdSubCategoria, subCategoria: subCategoria);
            return Ok(updatedSubCategoria);
        }
    }
}
