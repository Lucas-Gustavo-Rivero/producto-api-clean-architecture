using ProductoAPI.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Comandos.ActualizarCategoria
{
    public sealed record ComandoActualizarCategoria(Guid Id, string Nombre, string? Descripcion) : IRequest;
}
