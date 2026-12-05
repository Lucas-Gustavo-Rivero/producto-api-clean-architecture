using ProductoAPI.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.ActualizarProducto
{
    public sealed record ComandoActualizarProducto(Guid Id, string Nombre, decimal Precio, string Moneda, int StockActual, int StockMinimo, bool Activo, Guid CategoriaId) : IRequest;
}
