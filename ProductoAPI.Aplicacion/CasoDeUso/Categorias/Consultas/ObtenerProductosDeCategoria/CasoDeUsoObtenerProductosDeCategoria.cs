using ProductoAPI.Aplicacion.Excepciones;
using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerProductosDeCategoria
{
    public class CasoDeUsoObtenerProductosDeCategoria(IRepositorioCategoria repositorioCategoria, IRepositorioProducto repositorioProducto) :
        IRequestHandle<ConsultaObtenerProductosDeCategoria, ProductosCategoriaDto>
    {
        public async Task<ProductosCategoriaDto> Handle(ConsultaObtenerProductosDeCategoria request)
        {
            var categoria = await repositorioCategoria.ObtenerCategoriaActivaPorIdAsync(request.Id);

            if(categoria is null)
            {
                throw new ExcepcionNoExiste($"No existe una categoria con el id: {request.Id}");
            }

            var productos = await repositorioProducto.ObtenerProductosDeUnaCategoria(request.Id);

            return new ProductosCategoriaDto(categoria.Nombre, productos);
        }
    }
}
