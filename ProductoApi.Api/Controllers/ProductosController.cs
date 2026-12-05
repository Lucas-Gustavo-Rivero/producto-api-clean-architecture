using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductoApi.Api.DTOs.Producto;
using ProductoApi.Api.Mapeos;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriasLista;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.ActualizarProducto;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.AjustarInventario;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.CrearProducto;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.DesactivarProducto;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductoPorId;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductos;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProdutosFiltroPaginado;
using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Helpers.Paginacion;

namespace ProductoApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController(IMediador mediador) : ControllerBase
    {

        [HttpGet("buscar")]
        public async Task<ActionResult<PaginacionResponse<ProductoListaConCategoria>>> ObtenerProductosPaginadoFiltro([FromQuery] FiltroProductoPaginado dto)
        {
            var consulta = dto.ToConsulta();
            var productos = await mediador.Send(consulta);
            return Ok(productos);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductosListaDto>>> ObtenerProductos()
        {
            var productos = await mediador.Send(new ConsultaObtenerProductos());
            return Ok(productos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoResponse>> ObtenerProductoPorId([FromRoute] Guid id)
        {
            var producto = await mediador.Send(new ConsultaObtenerProductosPorId(id));
            return Ok(producto);
        }

       
        [HttpPost]
        public async Task<ActionResult<Guid>> CrearProducto([FromBody] CrearProductoDto dto)
        {
            var comando = dto.ToComando();
            var id = await mediador.Send(comando);
            return Ok(id);
        }

        [HttpPatch("{id}/desactivar")]
        public async Task<ActionResult> DesactivarProducto([FromRoute] Guid id)
        {
            await mediador.Send(new ComandoDesactivarProducto(id));
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> ActualizarProducto([FromRoute] Guid id, [FromBody] ModificarProductoDto dto)
        {
            await mediador.Send(new ComandoActualizarProducto(id, dto.Nombre, dto.Precio, dto.Moneda, dto.StockActual, dto.StockMinimo, dto.Activo, dto.CategoriaId));
            return NoContent();
        }

        [HttpPut("{id}/ajustar")]
        public async Task<ActionResult> AjustarInventarioProducto([FromRoute] Guid id, [FromBody] AjustarProductoDto dto)
        {
            await mediador.Send(new ComandoAjustarInventario(id, dto.delta));
            return NoContent();
        }
    }
}
