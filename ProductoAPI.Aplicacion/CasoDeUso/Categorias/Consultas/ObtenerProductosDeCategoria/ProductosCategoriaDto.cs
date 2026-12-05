using ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerProductosDeCategoria
{
    public sealed record ProductosCategoriaDto(string NombreCategoria, IReadOnlyList<ProductosDto> Productos);
}
