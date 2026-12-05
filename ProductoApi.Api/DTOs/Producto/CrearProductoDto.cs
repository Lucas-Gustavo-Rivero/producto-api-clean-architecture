namespace ProductoApi.Api.DTOs.Producto
{
    public sealed record CrearProductoDto(string Nombre, string Sku, decimal Precio, string Moneda, int StockInicial, int StockMinimo, Guid CategoriaId);
}
