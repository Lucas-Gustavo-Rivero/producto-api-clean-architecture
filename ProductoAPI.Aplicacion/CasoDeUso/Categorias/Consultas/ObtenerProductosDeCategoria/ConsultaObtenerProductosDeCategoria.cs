using ProductoAPI.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerProductosDeCategoria
{
    public sealed record ConsultaObtenerProductosDeCategoria(Guid Id) : IRequest<ProductosCategoriaDto>;
}
