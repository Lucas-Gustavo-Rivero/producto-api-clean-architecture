using ProductoApi.Dominio.Entidades;
using ProductoApi.Dominio.ObjetosDeValor;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerProductosDeCategoria;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProdutosFiltroPaginado;
using ProductoAPI.Aplicacion.Helpers.Paginacion;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.Interfaces
{
    public interface IRepositorioProducto
    {
        Task CrearProductoAsync(Producto producto);
        Task<bool> ExisteSkuProductoAsync(Sku Sku);
        Task<bool> ExisteProductoActivoEnCategoriaAsync(Guid categoriaId);
        Task<IReadOnlyList<Producto>> ObtenerProductosAsync();
        Task<Producto?> ObtenerProductoPorIdAsync(Guid id);
        Task ActualizarProducto(Producto producto);
        Task<PaginacionResponse<ProductoListaConCategoria>> ObtenerProductosConCategoria(int numeroPagina, int tamPagina,
            string? nombreProducto, string? nombreCategoria, decimal? precioMin, decimal? precioMax);

        Task<IReadOnlyList<ProductosDto>> ObtenerProductosDeUnaCategoria(Guid categoriaId); 

    }
}
