using ProductoApi.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriaPorId
{
    internal static class MapearCategoriaResponse
    {
        internal static CategoriaResponse ToDto(this Categoria categoria) =>
            new CategoriaResponse(Id: categoria.Id, Nombre: categoria.Nombre, Descripcion: categoria.Descripcion);
    }
}
