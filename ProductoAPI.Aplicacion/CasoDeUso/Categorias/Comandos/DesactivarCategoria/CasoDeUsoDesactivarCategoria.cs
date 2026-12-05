using ProductoApi.Dominio.Entidades;
using ProductoAPI.Aplicacion.Excepciones;
using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Comandos.DesactivarCategoria
{
    public class CasoDeUsoDesactivarCategoria(IRepositorioCategoria repositorioCategoria, IRepositorioProducto repositorioProducto) :
        IRequestHandle<ComandoDesactivarCategoria>
    {
        public async Task Handle(ComandoDesactivarCategoria request)
        {
            var categoria = await repositorioCategoria.ObtenerCategoriaPorIdAsync(request.Id);

            if(categoria is null)
            {
                throw new ExcepcionNoExiste($"No existe una categoria con el id: {request.Id}");
            }

            var productoActivo = await repositorioProducto.ExisteProductoActivoEnCategoriaAsync(request.Id);

            if(productoActivo)
            {
                throw new ExcepcionConflict("No se puede desactivar la categoria porque tiene productos activos.");
            }

            categoria.DesactivarCategoria();

            await repositorioCategoria.ActualizarCategoria(categoria);
        }
    }
}
