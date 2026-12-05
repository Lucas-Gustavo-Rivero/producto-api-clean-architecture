using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Helpers.Paginacion;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProdutosFiltroPaginado
{
    public class CasoDeUsoObtenerProductosFiltroPaginado(IRepositorioProducto repositorio) :
        IRequestHandle<ConsultaObtenerProductosFiltroPaginado, PaginacionResponse<ProductoListaConCategoria>>
    {
        public async Task<PaginacionResponse<ProductoListaConCategoria>> Handle(ConsultaObtenerProductosFiltroPaginado request)
        {
            return await repositorio.ObtenerProductosConCategoria(request.NumeroPagina, request.TamPagina ,request.NombreProducto, 
                request.NombreCategoria, request.PrecioMin, request.PrecioMax);
        }
    }
}
