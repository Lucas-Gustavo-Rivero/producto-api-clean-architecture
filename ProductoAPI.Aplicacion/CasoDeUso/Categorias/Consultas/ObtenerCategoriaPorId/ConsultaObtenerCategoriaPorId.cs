using ProductoAPI.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriaPorId
{
    public sealed record ConsultaObtenerCategoriaPorId(Guid id) : IRequest<CategoriaResponse>;
}
