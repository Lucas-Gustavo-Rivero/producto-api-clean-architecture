using ProductoAPI.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductos
{
    public sealed record ConsultaObtenerProductos : IRequest<IReadOnlyList<ProductosListaDto>>;
}
