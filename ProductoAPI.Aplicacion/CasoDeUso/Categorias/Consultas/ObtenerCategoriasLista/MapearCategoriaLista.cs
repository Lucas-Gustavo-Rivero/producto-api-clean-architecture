using ProductoApi.Dominio.Entidades;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriasLista;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategorias
{
    internal static class MapearCategoriaLista
    {
        internal static CategoriasListaDto ToDto(this Categoria categoria) =>
            new CategoriasListaDto(Id: categoria.Id, Nombre: categoria.Nombre, Descripcion: categoria.Descripcion, Activo: categoria.Activa);
    }
}
