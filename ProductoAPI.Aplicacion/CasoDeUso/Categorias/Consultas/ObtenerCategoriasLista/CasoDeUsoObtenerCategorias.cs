using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategorias;
using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriasLista
{
    public class CasoDeUsoObtenerCategorias(IRepositorioCategoria repositorio) :
        IRequestHandle<ConsultaObtenerCategorias, IReadOnlyList<CategoriasListaDto>>
    {
        public async Task<IReadOnlyList<CategoriasListaDto>> Handle(ConsultaObtenerCategorias request)
        {
            var categorias = await repositorio.ObtenerCategoriasAsync();
            return categorias.Select(c => c.ToDto()).ToList();
        }
    }
}
