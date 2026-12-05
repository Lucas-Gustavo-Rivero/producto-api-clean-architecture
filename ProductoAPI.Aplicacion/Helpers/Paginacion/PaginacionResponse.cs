using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.Helpers.Paginacion
{
    public sealed record PaginacionResponse<T>(IReadOnlyList<T> Items, int NumeroPagina, int TamPagina, int CantidadTotal)
    {
        public int PaginasTotales => TamPagina == 0 ? 0 : (int)Math.Ceiling(CantidadTotal / (double)TamPagina); 
    }
}
