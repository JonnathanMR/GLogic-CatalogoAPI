using CatalogoAPI.Context;
using CatalogoAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogoAPI.Services
{
    public class ProductoService
    {
        CatalogoRopaContext _context;

        public ProductoService(CatalogoRopaContext context) => _context = context;

        /// <summary>
        /// Metodo para obtener todos los productos, 
        /// se maneja la excepcion general para capturar cualquier error que pueda ocurrir durante la consulta a la base de datos
        /// </summary>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<List<Producto>> GetProductosAsync()
        {
            try
            {
                return await _context.Productos.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para obtener un producto por su ID,
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<Producto> GetProductoByIdAsync(int id)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(id);
                if (producto == null)
                    throw new ArgumentException($"No se encontró el producto con ID {id}");
                return producto;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para crear un nuevo producto, 
        /// se maneja la excepcion general para capturar cualquier error que pueda ocurrir durante la insercion a la base de datos
        /// </summary>
        /// <param name="producto"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<int> CreateProductoAsync(Producto producto)
        {
            try
            {
                _context.Productos.Add(producto);
                await _context.SaveChangesAsync();
                return producto.IdProducto;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para actualizar un producto existente,
        /// </summary>
        /// <param name="producto"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<Producto> UpdateProductoAsync(Producto producto)
        {
            try
            {
                var existingProducto = await _context.Productos.FindAsync(producto.IdProducto);
                if (existingProducto == null)
                    throw new ArgumentException($"No se encontró el producto con ID {producto.IdProducto}");
                existingProducto.NombreProducto = producto.NombreProducto;
                existingProducto.Precio = producto.Precio;
                existingProducto.IdSubCategoria = producto.IdSubCategoria;
                await _context.SaveChangesAsync();
                return existingProducto;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para eliminar un producto por su ID,
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task DeleteProductoAsync(int id)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(id);
                if (producto == null)
                    throw new ArgumentException($"No se encontró el producto con ID {id}");
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para obtener productos por su subcategoria,
        /// </summary>
        /// <param name="idSubCategoria"></param>
        /// <returns></returns>
        public async Task<List<Producto>> GetProductosBySubCategoriaAsync(int idSubCategoria)
        {
            return await _context.Productos
                .Where(p => p.IdSubCategoria == idSubCategoria)
                .ToListAsync();
        }

        /// <summary>
        /// Metodo para obtener productos por su categoria, se hace un join con la tabla de subcategorias para obtener los productos que pertenecen a una categoria especifica
        /// </summary>
        /// <param name="idCategoria"></param>
        /// <returns></returns>
        public async Task<List<Producto>> GetProductosByCategoriaAsync(int idCategoria)
        {
            return await _context.Productos
                 .Where(p => _context.SubCategorias
                     .Any(s => s.IdSubCategoria == p.IdSubCategoria && s.IdCategoria == idCategoria))
                 .ToListAsync();
        }
    }
}
