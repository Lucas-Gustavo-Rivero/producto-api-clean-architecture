using Microsoft.EntityFrameworkCore;
using ProductoApi.Dominio.Entidades;
using ProductoApi.Dominio.ObjetosDeValor;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerProductosDeCategoria;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProdutosFiltroPaginado;
using ProductoAPI.Aplicacion.Helpers.Paginacion;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoApi.Infraestructura.Persistencia.Repositorios
{
    public class RepositorioProducto(AppDbContext context) : IRepositorioProducto
    {
        public async Task ActualizarProducto(Producto producto)
        {
            context.Update(producto);
            await context.SaveChangesAsync();
        }

        public async Task CrearProductoAsync(Producto producto)
        {
            context.Add(producto);
            await context.SaveChangesAsync();
        }

        public async Task<bool> ExisteProductoActivoEnCategoriaAsync(Guid categoriaId)
        {
            return await context.Productos.AnyAsync(p => p.CategoriaId == categoriaId && p.Activo);
        }

        public async Task<bool> ExisteSkuProductoAsync(Sku sku)
        {
            return await context.Productos.AnyAsync(p => p.Sku == sku);
        }

        public async Task<Producto?> ObtenerProductoPorIdAsync(Guid id)
        {
            return await context.Productos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IReadOnlyList<Producto>> ObtenerProductosAsync()
        {
            return await context.Productos.AsNoTracking().ToListAsync();
        }

        public async Task<PaginacionResponse<ProductoListaConCategoria>> ObtenerProductosConCategoria(int numeroPagina, int tamPagina,
            string? nombreProducto, string? nombreCategoria, decimal? precioMin, decimal? precioMax)
        {
            var query = from producto in context.Productos.AsNoTracking()
                        join categoria in context.Categorias.AsNoTracking()
                            on producto.CategoriaId equals categoria.Id
                        where producto.Activo && categoria.Activa
                        select new {Producto = producto, Categoria =  categoria};

            if(!string.IsNullOrWhiteSpace(nombreProducto))
            {
                query = query.Where(x => x.Producto.Nombre.Contains(nombreProducto.Trim()));
            }

            if(!string.IsNullOrWhiteSpace(nombreCategoria))
            {
                query = query.Where(x => x.Categoria.Nombre.Contains(nombreCategoria.Trim()));
            }

            if(precioMin.HasValue)
            {
                query = query.Where(x => x.Producto.Precio.Monto >= precioMin.Value);
            }
            
            if(precioMax.HasValue)
            {
                query = query.Where(x => x.Producto.Precio.Monto <= precioMax.Value);
            }

            var cantidadTotal = await query.CountAsync();

            var items = await query
                .OrderBy(x => x.Producto.Nombre)
                .ThenBy(x => x.Producto.Id)
                .Skip((numeroPagina - 1) * tamPagina)
                .Take(tamPagina)
                .Select(x => new ProductoListaConCategoria(
                    Id: x.Producto.Id,
                    Sku: x.Producto.Sku.Valor,
                    Nombre: x.Producto.Nombre,
                    Precio: x.Producto.Precio.Monto,
                    Moneda: x.Producto.Precio.Moneda,
                    StockActual: x.Producto.Inventario.StockActual,
                    StockMinimo: x.Producto.Inventario.StockMinimo,
                    NombreCategoria: x.Categoria.Nombre
                    )).ToListAsync();

            return new PaginacionResponse<ProductoListaConCategoria>(items, numeroPagina, tamPagina, cantidadTotal);
        }

        public async Task<IReadOnlyList<ProductosDto>> ObtenerProductosDeUnaCategoria(Guid categoriaId)
        {
            return await context.Productos.AsNoTracking().Where(p => p.CategoriaId == categoriaId && p.Activo)
                .Select(p => new ProductosDto(
                    Sku: p.Sku.Valor,
                    Nombre: p.Nombre,
                    Precio: p.Precio.Monto,
                    StockActual: p.Inventario.StockActual
                    )).ToListAsync();
        }
    }
}
