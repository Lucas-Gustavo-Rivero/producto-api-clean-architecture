using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriasLista
{
    public sealed record CategoriasListaDto(Guid Id, string Nombre, string? Descripcion, bool Activo);
    
}
