using ProductoAPI.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.DesactivarProducto
{
    public sealed record ComandoDesactivarProducto(Guid Id) : IRequest;
    
}
