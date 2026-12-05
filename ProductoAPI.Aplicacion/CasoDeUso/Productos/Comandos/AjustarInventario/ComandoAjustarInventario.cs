using ProductoAPI.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.AjustarInventario
{
    public sealed record ComandoAjustarInventario(Guid Id, int Delta) : IRequest;
}
