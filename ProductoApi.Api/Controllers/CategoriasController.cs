using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductoApi.Api.DTOs.Categoria;
using ProductoApi.Api.Mapeos;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Comandos.ActualizarCategoria;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Comandos.DesactivarCategoria;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriaPorId;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriasLista;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerProductosDeCategoria;
using ProductoAPI.Aplicacion.Helpers.Mediador;

namespace ProductoApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController(IMediador mediador) : ControllerBase
    {

        [HttpGet("{id}/productos")]
        public async Task<ActionResult<ProductosCategoriaDto>> ObtenerProductosDeCategoria([FromRoute] Guid id)
        {
            var datos = await mediador.Send(new ConsultaObtenerProductosDeCategoria(id));
            return Ok(datos);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CategoriasListaDto>>> ObtenerCategorias()
        {
            var categorias = await mediador.Send(new ConsultaObtenerCategorias());
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaResponse>> ObtenerCategoriaPorId([FromRoute] Guid id)
        {
            var categoria = await mediador.Send(new ConsultaObtenerCategoriaPorId(id));
            return Ok(categoria);
        }

        [HttpPost]
        public async Task<ActionResult> CrearCategoria([FromBody] CrearCategoriaDto dto)
        {
            var comando = dto.toComando();
            var id = await mediador.Send(comando);
            return CreatedAtAction(nameof(ObtenerCategoriaPorId), new { id }, id);
        }

        [HttpPatch("{id}/desactivar")]
        public async Task<ActionResult> DesactivarCategoria([FromRoute] Guid id)
        {
            await mediador.Send(new ComandoDesactivarCategoria(id));
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> ActualizarCategoria(Guid id, [FromBody] ModificarCategoriaDto dto)
        {
            await mediador.Send(new ComandoActualizarCategoria(id, dto.Nombre, dto.Descripcion));
            return NoContent();
        }
        
    }
}
