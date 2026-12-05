using ProductoApi.Dominio.ObjetosDeValor;
using ProductoAPI.Aplicacion.Excepciones;
using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.ActualizarProducto
{
    public class CasoDeUsoActualiarProducto(IRepositorioProducto repositorioProducto, IRepositorioCategoria repositorioCategoria) :
        IRequestHandle<ComandoActualizarProducto>
    {
        public async Task Handle(ComandoActualizarProducto request)
        {
            var existeCategoria = await repositorioCategoria.ExisteCategoriaActivaAsync(request.CategoriaId);

            if(!existeCategoria)
            {
                throw new ExcepcionNoExiste($"No existe una categoria con el id: {request.CategoriaId}");
            }

            var producto = await repositorioProducto.ObtenerProductoPorIdAsync(request.Id);

            if(producto is null)
            {
                throw new ExcepcionNoExiste($"No existe un producto con el id: {request.Id}");
            }

            var dinero = Dinero.Crear(request.Precio, request.Moneda);
            var inventario = CantidadInventario.Crear(request.StockActual, request.StockMinimo);
            producto.ActualizarProducto(request.Nombre, dinero, inventario, request.Activo, request.CategoriaId);

            await repositorioProducto.ActualizarProducto(producto);
        }
    }
}
