using ProductoApi.Dominio.Entidades;
using ProductoApi.Dominio.Excepciones;
using ProductoApi.Dominio.ObjetosDeValor;
using ProductoAPI.Aplicacion.Excepciones;
using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.CrearProducto
{
    public class CasoDeUsoCrearProducto(IRepositorioProducto repositorioProducto, IRepositorioCategoria repositorioCategoria) : IRequestHandle<ComandoCrearProducto, Guid>
    {
        public async Task<Guid> Handle(ComandoCrearProducto request)
        {
            var sku = Sku.Crear(request.Sku);
            var dinero = Dinero.Crear(request.Precio, request.Moneda);
            var inventario = CantidadInventario.Crear(request.StockInicial, request.StockMinimo);
            var producto = Producto.Crear(sku, request.Nombre, dinero, inventario, request.CategoriaId);

            var existe = await repositorioProducto.ExisteSkuProductoAsync(sku);

            if(existe)
            {
                throw new ExcepcionConflict($"Ya existe un producto con el sku: {sku.Valor}");
            }

            if(!(await repositorioCategoria.ExisteCategoriaActivaAsync(request.CategoriaId)))
            {
                throw new ExcepcionNoExiste($"No existe la categoria con el id: {request.CategoriaId}");
            }

            await repositorioProducto.CrearProductoAsync(producto);

            return producto.Id;
        }
    }
}
