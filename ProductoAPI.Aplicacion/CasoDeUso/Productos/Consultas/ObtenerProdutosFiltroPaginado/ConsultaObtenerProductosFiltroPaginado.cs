using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Helpers.Paginacion;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProdutosFiltroPaginado
{
    public sealed record ConsultaObtenerProductosFiltroPaginado(int NumeroPagina, int TamPagina, string? NombreProducto, string? NombreCategoria, decimal? PrecioMin, decimal? PrecioMax) :
        IRequest<PaginacionResponse<ProductoListaConCategoria>>;
}
