using ProductoApi.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductos
{
    public sealed record ProductosListaDto(Guid Id, string Sku, string Nombre, decimal Precio, string Moneda, int StockInicial, int StockMinimo, bool Activo, Guid CategoriaId);
}
