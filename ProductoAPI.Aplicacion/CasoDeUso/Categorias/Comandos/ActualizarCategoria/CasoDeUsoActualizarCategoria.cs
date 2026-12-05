using ProductoAPI.Aplicacion.Excepciones;
using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Comandos.ActualizarCategoria
{
    public class CasoDeUsoActualizarCategoria(IRepositorioCategoria repositorio) :
        IRequestHandle<ComandoActualizarCategoria>
    {
        public async Task Handle(ComandoActualizarCategoria request)
        {
            var categoria = await repositorio.ObtenerCategoriaPorIdAsync(request.Id);

            if(categoria is null)
            {
                throw new ExcepcionNoExiste($"No existe la categoria con el id: {request.Id}");
            }

            var existeNombre = await repositorio.ExisteCategoriaNombreAsync(request.Nombre.Trim(), request.Id);

            if(existeNombre)
            {
                throw new ExcepcionConflict($"Ya existe una categoria con el nombre: {request.Nombre.Trim()}");
            }
            
            categoria.ModificarCategoria(request.Nombre, request.Descripcion);

            await repositorio.ActualizarCategoria(categoria);
        }
    }
}
