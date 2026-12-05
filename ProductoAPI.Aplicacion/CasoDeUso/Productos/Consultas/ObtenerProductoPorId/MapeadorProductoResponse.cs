using ProductoApi.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductoPorId
{
    internal static class MapeadorProductoResponse
    {
        internal static ProductoResponse ToDto(this Producto producto) =>
            new ProductoResponse(Id: producto.Id, Sku: producto.Sku.Valor, Nombre: producto.Nombre, Precio: producto.Precio.Monto,
                Moneda: producto.Precio.Moneda, StockInicial: producto.Inventario.StockActual, StockMinimo: producto.Inventario.StockMinimo, Activo: producto.Activo,
                CategoriaId: producto.CategoriaId);
    }
}
