using CatalogoAPI.Models;
using CatalogoAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : Controller
    {
        private readonly ProductoService _productoService;
        public ProductoController(ProductoService productoService) => _productoService = productoService;

        /// <summary>
        /// Endpoint para obtener todos los productos disponibles en el sistema. 
        /// Devuelve una lista de objetos Producto con un estado 200 OK.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Producto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductos()
        {
            var productos = await _productoService.GetProductosAsync();
            return Ok(productos);
        }

        /// <summary>
        /// Endpoint para obtener un producto específico por su ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Producto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetProducto(int id)
        {
            var producto = await _productoService.GetProductoByIdAsync(id);
            if (producto is null)
                return NotFound();
            return Ok(producto);
        }

        /// <summary>
        /// Endpoint para crear un nuevo producto en el sistema. 
        /// Recibe un objeto Producto en el cuerpo de la solicitud y devuelve el producto creado con un estado 201 Created.
        /// </summary>
        /// <param name="producto"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(Producto), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateProducto([FromBody] Producto producto)
        {
            var createdProducto = await _productoService.CreateProductoAsync(producto);
            return CreatedAtAction(nameof(GetProducto), new { id = createdProducto }, createdProducto);
        }

        /// <summary>
        /// Endpoint para eliminar un producto específico por su ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var producto = await _productoService.GetProductoByIdAsync(id);
            if (producto is null)
                return NotFound();
            await _productoService.DeleteProductoAsync(id);
            return NoContent();
        }

        /// <summary>
        /// Endpoint para actualizar un producto existente en el sistema.
        /// </summary>
        /// <param name="producto"></param>
        /// <returns></returns>
        [HttpPut]
        [ProducesResponseType(typeof(Producto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateProducto([FromBody] Producto producto)
        {
            var updatedProducto = await _productoService.UpdateProductoAsync(producto);
            if (updatedProducto is null)
                return NotFound();
            return Ok(updatedProducto);
        }

        /// <summary>
        /// Endpoint para obtener todos los productos que pertenecen a una subcategoría específica, identificada por su ID.
        /// </summary>
        /// <param name="idSubCategoria"></param>
        /// <returns></returns>
        [HttpGet("subcategoria/{idSubCategoria}")]
        [ProducesResponseType(typeof(IEnumerable<Producto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetProductosBySubCategoria(int idSubCategoria)
        {
            var productos = await _productoService.GetProductosBySubCategoriaAsync(idSubCategoria);
            if (productos is null || !productos.Any())
                return NotFound();
            return Ok(productos);
        }

        /// <summary>
        /// Endpoint para obtener todos los productos que pertenecen a una categoría específica, identificada por su ID.
        /// </summary>
        /// <param name="idCategoria"></param>
        /// <returns></returns>
        [HttpGet("categoria/{idCategoria}")]
        [ProducesResponseType(typeof(IEnumerable<Producto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductosByCategoria(int idCategoria)
        {
            var productos = await _productoService.GetProductosByCategoriaAsync(idCategoria);
            return Ok(productos);
        }
    }
}
