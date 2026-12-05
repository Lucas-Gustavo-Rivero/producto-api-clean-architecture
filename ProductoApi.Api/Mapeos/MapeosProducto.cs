using ProductoApi.Api.DTOs.Producto;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.CrearProducto;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductos;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProdutosFiltroPaginado;

namespace ProductoApi.Api.Mapeos
{
    public static class MapeosProducto
    {
        public static ComandoCrearProducto ToComando(this CrearProductoDto dto) => new ComandoCrearProducto(
            Nombre: dto.Nombre,
            Sku: dto.Sku,
            Precio: dto.Precio,
            Moneda: dto.Moneda,
            StockInicial: dto.StockInicial,
            StockMinimo: dto.StockMinimo,
            CategoriaId: dto.CategoriaId
            );

        public static ConsultaObtenerProductosFiltroPaginado ToConsulta(this FiltroProductoPaginado dto) => new ConsultaObtenerProductosFiltroPaginado(
            NumeroPagina: dto.NumeroPagina,
            TamPagina: dto.TamPagina,
            NombreProducto: dto.NombreProducto,
            NombreCategoria: dto.NombreCategoria,
            PrecioMin: dto.PrecioMin,
            PrecioMax: dto.PrecioMax
            );
    }
}
