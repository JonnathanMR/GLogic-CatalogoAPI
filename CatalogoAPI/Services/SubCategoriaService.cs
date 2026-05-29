using CatalogoAPI.Context;
using CatalogoAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogoAPI.Services
{
    public class SubCategoriaService
    {
        CatalogoRopaContext _context;

        public SubCategoriaService(CatalogoRopaContext context) => _context = context;

        /// <summary>
        /// Metodo para obtener todas las subcategorias, 
        /// se maneja la excepcion general para capturar cualquier error que pueda ocurrir durante la consulta a la base de datos
        /// </summary>
        /// <returns>Lista de subcategorias</returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<List<SubCategoria>> GetSubCategoriasAsync()
        {
            try
            {
                return await _context.SubCategorias.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para obtener una subcategoria por su ID, 
        /// se maneja la excepcion general para capturar cualquier error que pueda ocurrir durante la consulta a la base de datos,
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Subcategoria encontrada</returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<SubCategoria> GetSubCategoriaByIdAsync(int id)
        {
            try
            {
                var subCategoria = await _context.SubCategorias.FindAsync(id);
                if (subCategoria == null)
                    throw new ArgumentException($"No se encontró la subcategoría con ID {id}");
                return subCategoria;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para crear una nueva subcategoria, 
        /// se maneja la excepcion general para capturar cualquier error que pueda ocurrir durante la insercion a la base de datos,
        /// </summary>
        /// <param name="subCategoria"></param>
        /// <returns>ID de la subcategoria creada</returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<int> CreateSubCategoriaAsync(SubCategoria subCategoria)
        {
            try
            {
                _context.SubCategorias.Add(subCategoria);
                await _context.SaveChangesAsync();
                return subCategoria.IdSubCategoria;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para actualizar una subcategoria existente
        /// </summary>
        /// <param name="id"></param>
        /// <param name="subCategoria"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<SubCategoria> UpdateSubCategoriaAsync(int id, SubCategoria subCategoria)
        {
            try
            {
                var existingSubCategoria = await _context.SubCategorias.FindAsync(id);
                if (existingSubCategoria == null)
                    throw new ArgumentException($"No se encontró la subcategoría con ID {id}");
                existingSubCategoria.NombreSubCategoria = subCategoria.NombreSubCategoria;
                existingSubCategoria.IdCategoria = subCategoria.IdCategoria;
                _context.SubCategorias.Update(existingSubCategoria);
                await _context.SaveChangesAsync();
                return existingSubCategoria;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para eliminar una subcategoria por su ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task DeleteSubCategoriaAsync(int id)
        {
            try
            {
                var subCategoria = await _context.SubCategorias.FindAsync(id);
                if (subCategoria == null)
                    throw new ArgumentException($"No se encontró la subcategoría con ID {id}");
                _context.SubCategorias.Remove(subCategoria);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para obtener las subcategorias por el ID de la categoria a la que pertenecen
        /// </summary>
        /// <param name="categoriaId"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<List<SubCategoria>> GetSubCategoriasByCategoriaIdAsync(int categoriaId)
        {
            try
            {
                return await _context.SubCategorias.Where(sc => sc.IdCategoria == categoriaId).ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Se presento el siguiente error {ex.Message}");
            }
        }
    }
}
