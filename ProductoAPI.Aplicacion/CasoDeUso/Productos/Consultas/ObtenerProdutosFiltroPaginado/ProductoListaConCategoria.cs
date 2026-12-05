using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProdutosFiltroPaginado
{
    public sealed record ProductoListaConCategoria(Guid Id, string Sku, string Nombre, decimal Precio, string Moneda, int StockActual, int StockMinimo, string NombreCategoria);
}
