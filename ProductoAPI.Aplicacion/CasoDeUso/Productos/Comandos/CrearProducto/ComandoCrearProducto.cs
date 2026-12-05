using ProductoAPI.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.CrearProducto
{
    public sealed record ComandoCrearProducto(string Nombre, string Sku, decimal Precio, string Moneda,
        int StockInicial, int StockMinimo, Guid CategoriaId) : IRequest<Guid>;
    
}
