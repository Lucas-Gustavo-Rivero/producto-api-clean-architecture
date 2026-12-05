using ProductoApi.Dominio.Excepciones;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoApi.Dominio.Entidades
{
    public class Categoria
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; } = string.Empty;
        public string? Descripcion { get; private set; } 
        public bool Activa { get; private set; }


        private Categoria(string nombre, string? descripcion)
        {
            Id = Guid.CreateVersion7();
            Nombre = nombre.Trim();
            Descripcion = descripcion;
            Activa = true;
        }

        public static Categoria Crear(string nombre, string? descripcion)
        {
            ValidarNombre(nombre);
            ValidarDescripcion(descripcion);

            return new Categoria(nombre.Trim(), descripcion);
        }

        public void DesactivarCategoria()
        {
            Activa = false;
        }

        public void ModificarCategoria(string nombre, string? descripcion)
        {
            ValidarNombre(nombre);
            ValidarDescripcion(descripcion);

            Nombre = nombre.Trim();
            Descripcion = descripcion;
        }

        private static void ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ExcepcionReglaDeNegocio("El nombre de la categoria es obligatorio.");
            }

            if (nombre.Trim().Length > 200)
            {
                throw new ExcepcionReglaDeNegocio("El nombre de la categoria puede tener hasta 200 caracteres.");
            }
        }

        private static void ValidarDescripcion(string? descripcion)
        {
            if (descripcion is null)
            {
                return;
            }

            if (descripcion.Length > 500)
            {
                throw new ExcepcionReglaDeNegocio("La descripcion de la categoria puede tener hasta 500 caracteres.");
            }
        }
    }
}
