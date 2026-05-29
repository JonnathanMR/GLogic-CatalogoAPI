using CatalogoAPI.Context;
using CatalogoAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogoAPI.Services
{
    public class CategoriaService
    {
        CatalogoRopaContext _context;

        public CategoriaService(CatalogoRopaContext context) => _context = context;

        /// <summary>
        /// Metodo para obtener todas las categorias, se maneja la excepcion general para capturar cualquier error que pueda ocurrir durante la consulta a la base de datos
        /// y se lanza una nueva excepcion con un mensaje personalizado que incluye el mensaje original del error.
        /// </summary>
        /// <returns>Lita de categorias</returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<List<Categoria>> GetCategoriasAsync()
        {
            try
            {
                return await _context.Categorias.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para obtener una categoria por su id, se maneja la excepcion general para capturar cualquier error que pueda ocurrir durante la consulta a la base de datos 
        /// y se lanza una nueva excepcion con un mensaje personalizado que incluye el mensaje original del error.
        /// Ademas, si no se encuentra la categoria con el id proporcionado, se lanza una excepcion con un mensaje indicando que no se encontro la categoria.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Categoria encontrada</returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<Categoria> GetCategoriaByIdAsync(int id)
        {
            try
            {
                var categoria = await _context.Categorias.FindAsync(id);
                if (categoria == null)
                    throw new ArgumentException($"No se encontró la categoría con ID {id}");
                return categoria;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para crear una nueva categoria, se maneja la excepcion general para capturar cualquier error que pueda ocurrir durante la insercion a la base de datos 
        /// y se lanza una nueva excepcion con un mensaje personalizado que incluye el mensaje original del error.
        /// </summary>
        /// <param name="categoria"></param>
        /// <returns>ID de la nueva categoria</returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<Categoria> CreateCategoriaAsync(Categoria categoria)
        {
            try
            {
                _context.Categorias.Add(categoria);
                await _context.SaveChangesAsync();
                return categoria;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para actualizar una categoria existente, 
        /// se maneja la excepcion general para capturar cualquier error que pueda ocurrir durante la actualizacion a la base de datos 
        /// y se lanza una nueva excepcion con un mensaje personalizado que incluye el mensaje original del error. 
        /// Ademas, si no se encuentra la categoria con el id proporcionado, se lanza una excepcion con un mensaje indicando que no se encontro la categoria. 
        /// Si la actualizacion es exitosa, se devuelve la categoria actualizada.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="categoria"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<ActionResult<Categoria>> UpdateCategoriaAsync(int id, Categoria categoria)
        {
            try
            {
                var existingCategoria = await _context.Categorias.FindAsync(id);
                if (existingCategoria == null)
                    throw new ArgumentException($"No se encontró la categoría con ID {id}");
                existingCategoria.NombreCategoria = categoria.NombreCategoria;
                await _context.SaveChangesAsync();
                return existingCategoria;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para eliminar una categoria por su id, 
        /// se maneja la excepcion general para capturar cualquier error que pueda ocurrir durante la eliminacion a la base de datos
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task DeleteCategoriaAsync(int id)
        {
            try
            {
                var categoria = await _context.Categorias.FindAsync(id);
                if (categoria == null)
                    throw new ArgumentException($"No se encontró la categoría con ID {id}");
                _context.Categorias.Remove(categoria);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }
    }
}
