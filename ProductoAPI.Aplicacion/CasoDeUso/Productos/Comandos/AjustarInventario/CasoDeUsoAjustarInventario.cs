using ProductoAPI.Aplicacion.Excepciones;
using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.AjustarInventario
{
    public class CasoDeUsoAjustarInventario(IRepositorioProducto repositorio) :
        IRequestHandle<ComandoAjustarInventario>
    {
        public async Task Handle(ComandoAjustarInventario request)
        {
            var producto = await repositorio.ObtenerProductoPorIdAsync(request.Id);

            if(producto is null)
            {
                throw new ExcepcionNoExiste($"No existe el producto con el id: {request.Id}");
            }

            producto.AjustarInventario(request.Delta);

            await repositorio.ActualizarProducto(producto);
        }
    }
}
