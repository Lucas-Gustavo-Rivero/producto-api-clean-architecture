using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductos
{
    public class CasoDeUsoObtenerProductos(IRepositorioProducto repositorio) :
        IRequestHandle<ConsultaObtenerProductos, IReadOnlyList<ProductosListaDto>>
    {
        public async Task<IReadOnlyList<ProductosListaDto>> Handle(ConsultaObtenerProductos request)
        {
            var productos = await repositorio.ObtenerProductosAsync();
            return productos.Select(p => p.ToDto()).ToList();
        }
    }
}
