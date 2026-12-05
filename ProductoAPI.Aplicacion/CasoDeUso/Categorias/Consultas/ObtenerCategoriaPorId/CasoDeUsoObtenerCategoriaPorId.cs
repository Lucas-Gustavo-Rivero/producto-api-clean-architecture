using ProductoAPI.Aplicacion.Excepciones;
using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriaPorId
{
    public class CasoDeUsoObtenerCategoriaPorId(IRepositorioCategoria repositorio) :
        IRequestHandle<ConsultaObtenerCategoriaPorId, CategoriaResponse>
    {
        public async Task<CategoriaResponse> Handle(ConsultaObtenerCategoriaPorId request)
        {
            var categoria = await repositorio.ObtenerCategoriaPorIdAsync(request.id);
            if(categoria is null)
            {
                throw new ExcepcionNoExiste($"No existe la categoria con el id: {request.id}");
            }

            return categoria.ToDto();
        }
    }
}
