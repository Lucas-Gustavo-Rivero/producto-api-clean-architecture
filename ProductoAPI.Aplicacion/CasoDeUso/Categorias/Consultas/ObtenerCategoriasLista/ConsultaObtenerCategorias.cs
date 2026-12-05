using ProductoAPI.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriasLista
{
    public sealed record ConsultaObtenerCategorias : IRequest<IReadOnlyList<CategoriasListaDto>>;
}
