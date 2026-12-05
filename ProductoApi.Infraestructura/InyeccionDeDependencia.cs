using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductoApi.Infraestructura.Persistencia;
using ProductoApi.Infraestructura.Persistencia.Repositorios;
using ProductoAPI.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoApi.Infraestructura
{
    public static class InyeccionDeDependencia
    {
        public static IServiceCollection AgregarInfraestructura(this IServiceCollection service, IConfiguration config)
        {
            service.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"));
            });

            service.AddScoped<IRepositorioProducto, RepositorioProducto>();

            service.AddScoped<IRepositorioCategoria, RepositorioCategoria>();

            return service;
        }
    }
}
