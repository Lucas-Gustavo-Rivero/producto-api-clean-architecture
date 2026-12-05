using ProductoAPI.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Comandos.CrearCategoria
{
    public sealed record ComandoCrearCategoria(string Nombre, string? Descripcion) : IRequest<Guid>;
}
