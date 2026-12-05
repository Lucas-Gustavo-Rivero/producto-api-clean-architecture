namespace ProductoApi.Api.DTOs.Producto
{
    public sealed record ModificarProductoDto(string Nombre, decimal Precio, string Moneda, int StockActual, int StockMinimo, bool Activo, Guid CategoriaId);
}
