using Microsoft.Extensions.DependencyInjection;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Comandos.ActualizarCategoria;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Comandos.CrearCategoria;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Comandos.DesactivarCategoria;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriaPorId;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriasLista;
using ProductoAPI.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerProductosDeCategoria;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.ActualizarProducto;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.AjustarInventario;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.CrearProducto;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Comandos.DesactivarProducto;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductoPorId;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductos;
using ProductoAPI.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProdutosFiltroPaginado;
using ProductoAPI.Aplicacion.Helpers.Mediador;
using ProductoAPI.Aplicacion.Helpers.Paginacion;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion
{
    public static class InyeccionDeDependecia
    {
        public static IServiceCollection AgregarAplicacion(this IServiceCollection service)
        {
            service.AddTransient<IMediador, Mediador>();

            service.AddScoped<IRequestHandle<ComandoCrearProducto, Guid>, CasoDeUsoCrearProducto>();

            service.AddScoped<IRequestHandle<ComandoCrearCategoria, Guid>, CasoDeUsoCrearCategoria>();

            service.AddScoped <IRequestHandle<ConsultaObtenerCategorias, IReadOnlyList<CategoriasListaDto>>, CasoDeUsoObtenerCategorias>();

            service.AddScoped<IRequestHandle<ConsultaObtenerCategoriaPorId, CategoriaResponse>, CasoDeUsoObtenerCategoriaPorId>();

            service.AddScoped<IRequestHandle<ComandoDesactivarCategoria>, CasoDeUsoDesactivarCategoria>();

            service.AddScoped<IRequestHandle<ComandoActualizarCategoria>, CasoDeUsoActualizarCategoria>();

            service.AddScoped<IRequestHandle<ConsultaObtenerProductos, IReadOnlyList<ProductosListaDto>>, CasoDeUsoObtenerProductos>();

            service.AddScoped<IRequestHandle<ConsultaObtenerProductosPorId, ProductoResponse>, CasoDeUsoObtenerProductoPorId>();

            service.AddScoped<IRequestHandle<ComandoDesactivarProducto>, CasoDeUsoDesactivarProducto>();

            service.AddScoped<IRequestHandle<ComandoActualizarProducto>, CasoDeUsoActualiarProducto>();

            service.AddScoped<IRequestHandle<ConsultaObtenerProductosFiltroPaginado, PaginacionResponse<ProductoListaConCategoria>>, CasoDeUsoObtenerProductosFiltroPaginado>();

            service.AddScoped<IRequestHandle<ComandoAjustarInventario>, CasoDeUsoAjustarInventario>();

            service.AddScoped<IRequestHandle<ConsultaObtenerProductosDeCategoria, ProductosCategoriaDto>, CasoDeUsoObtenerProductosDeCategoria>();

            return service;
        }
    }
}
