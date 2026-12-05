using ProductoAPI.Aplicacion.Excepciones;
using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductoPorId
{
    public class CasoDeUsoObtenerProductoPorId(IRepositorioProducto repositorio) :
        IRequestHandle<ConsultaObtenerProductosPorId, ProductoResponse>
    {
        public async Task<ProductoResponse> Handle(ConsultaObtenerProductosPorId request)
        {
            var producto = await repositorio.ObtenerProductoPorIdAsync(request.Id);

            if(producto is null)
            {
                throw new ExcepcionNoExiste($"No existe un producto con el id: {request.Id}");
            }

            return producto.ToDto();
        }
    }
}
