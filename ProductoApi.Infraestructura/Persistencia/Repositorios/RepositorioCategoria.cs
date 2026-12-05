using Microsoft.EntityFrameworkCore;
using ProductoApi.Dominio.Entidades;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerProductosDeCategoria;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoApi.Infraestructura.Persistencia.Repositorios
{
    public class RepositorioCategoria(AppDbContext context) : IRepositorioCategoria
    {
        public async Task ActualizarCategoria(Categoria categoria)
        {
            context.Update(categoria);
            await context.SaveChangesAsync();
        }

        public async Task CrearCategoriaAsync(Categoria categoria)
        {
            context.Add(categoria);
            await context.SaveChangesAsync();
        }

        public async Task<bool> ExisteCategoriaActivaAsync(Guid categoriaId)
        {
            return await context.Categorias.AnyAsync(c => c.Id == categoriaId && c.Activa);
        }

        public async Task<bool> ExisteCategoriaNombreAsync(string nombre)
        {
            return await context.Categorias.AnyAsync(c => c.Nombre == nombre);
        }

        public async Task<bool> ExisteCategoriaNombreAsync(string nombre, Guid id)
        {
            return await context.Categorias.AnyAsync(c => c.Nombre == nombre && c.Id != id);
        }

        public async Task<Categoria?> ObtenerCategoriaActivaPorIdAsync(Guid id)
        {
            return await context.Categorias.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id && c.Activa);
        }

        public async Task<Categoria?> ObtenerCategoriaPorIdAsync(Guid id)
        {
            return await context.Categorias.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IReadOnlyList<Categoria>> ObtenerCategoriasAsync()
        {
            return await context.Categorias.AsNoTracking().ToListAsync();
        }
    }
}
