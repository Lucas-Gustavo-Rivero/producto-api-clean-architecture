using ProductoAPI.Aplicacion.Excepciones;
using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.DesactivarProducto
{
    public class CasoDeUsoDesactivarProducto(IRepositorioProducto repositorio) :
        IRequestHandle<ComandoDesactivarProducto>
    {
        public async Task Handle(ComandoDesactivarProducto request)
        {
            var producto = await repositorio.ObtenerProductoPorIdAsync(request.Id);

            if(producto is null)
            {
                throw new ExcepcionNoExiste($"No existe un producto con el id: {request.Id}");
            }

            if(!producto.Activo)
            {
                throw new ExcepcionConflict("No se puede desactivar un producto ya desactivado");
            }

            producto.DesactivarProducto();

            await repositorio.ActualizarProducto(producto);
        }
    }
}
