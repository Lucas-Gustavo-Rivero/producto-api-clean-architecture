using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerProductosDeCategoria
{
    public sealed record ProductosDto(string Sku, string Nombre, decimal Precio, int StockActual);
}
