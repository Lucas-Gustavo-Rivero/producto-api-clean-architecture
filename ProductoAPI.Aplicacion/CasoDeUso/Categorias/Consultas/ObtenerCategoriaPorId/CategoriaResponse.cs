using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriaPorId
{
    public sealed record CategoriaResponse(Guid Id, string Nombre, string? Descripcion);
}
