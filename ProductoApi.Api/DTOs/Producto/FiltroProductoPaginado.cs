namespace ProductoApi.Api.DTOs.Producto
{
    public sealed record FiltroProductoPaginado(int NumeroPagina, int TamPagina, string? NombreProducto, string? NombreCategoria, decimal? PrecioMin, decimal? PrecioMax);
}
