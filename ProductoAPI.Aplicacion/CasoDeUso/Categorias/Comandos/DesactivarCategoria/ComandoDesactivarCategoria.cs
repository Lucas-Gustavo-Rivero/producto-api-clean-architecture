using ProductoAPI.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Comandos.DesactivarCategoria
{
    public sealed record ComandoDesactivarCategoria(Guid Id) : IRequest;
}
