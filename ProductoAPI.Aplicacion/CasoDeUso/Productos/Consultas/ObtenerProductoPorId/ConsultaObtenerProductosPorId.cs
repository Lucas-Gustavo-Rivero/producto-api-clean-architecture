using ProductoAPI.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductoPorId
{
    public sealed record ConsultaObtenerProductosPorId(Guid Id) : IRequest<ProductoResponse>;
}
