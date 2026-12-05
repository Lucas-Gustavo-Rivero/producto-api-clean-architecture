using ProductoApi.Dominio.Entidades;
using ProductoAPI.Aplicacion.Excepciones;
using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Comandos.CrearCategoria
{
    public class CasoDeUsoCrearCategoria(IRepositorioCategoria repositorio) : IRequestHandle<ComandoCrearCategoria, Guid>
    {
        public async Task<Guid> Handle(ComandoCrearCategoria request)
        {
            var existeCategoria = await repositorio.ExisteCategoriaNombreAsync(request.Nombre.Trim());

            if(existeCategoria)
            {
                throw new ExcepcionConflict($"Ya existe una categoria con ese nombre: {request.Nombre.Trim()}");
            }

            var categoria = Categoria.Crear(request.Nombre, request.Descripcion);

            await repositorio.CrearCategoriaAsync(categoria);

            return categoria.Id;
        }
    }
}
