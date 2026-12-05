using ProductoApi.Api.DTOs.Categoria;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Comandos.CrearCategoria;

namespace ProductoApi.Api.Mapeos
{
    public static class MepeosCategoria
    {
        public static ComandoCrearCategoria toComando(this CrearCategoriaDto dto) => 
            new ComandoCrearCategoria(Nombre: dto.Nombre, Descripcion: dto.Descripcion);
    }
}
