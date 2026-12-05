using ProductoApi.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductos
{
    internal static class MapeadorProductoLista
    {
        internal static ProductosListaDto ToDto(this Producto producto) =>
            new ProductosListaDto(Id: producto.Id, Sku: producto.Sku.Valor, Nombre: producto.Nombre, Precio: producto.Precio.Monto, Moneda: producto.Precio.Moneda,
                StockInicial: producto.Inventario.StockActual, StockMinimo: producto.Inventario.StockMinimo, Activo: producto.Activo, CategoriaId: producto.CategoriaId);
    }
}
