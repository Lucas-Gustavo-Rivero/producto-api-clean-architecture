using ProductoApi.Dominio.Entidades;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerProductosDeCategoria;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.Interfaces
{
    public interface IRepositorioCategoria
    {
        Task CrearCategoriaAsync(Categoria categoria);
        Task<bool> ExisteCategoriaActivaAsync(Guid categoriaId);
        Task<bool> ExisteCategoriaNombreAsync(string nombre);
        Task<bool> ExisteCategoriaNombreAsync(string nombre, Guid id);
        Task<IReadOnlyList<Categoria>> ObtenerCategoriasAsync();
        Task<Categoria?> ObtenerCategoriaPorIdAsync(Guid id);
        Task ActualizarCategoria(Categoria categoria);
        Task<Categoria?> ObtenerCategoriaActivaPorIdAsync(Guid id);
    }
}
