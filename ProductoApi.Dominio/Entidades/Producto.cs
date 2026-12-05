using ProductoApi.Dominio.Excepciones;
using ProductoApi.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoApi.Dominio.Entidades
{
    public class Producto
    {
        public Guid Id { get; private set; }
        public Sku Sku { get; private set; } = null!;
        public string Nombre { get; private set; } = string.Empty;
        public Dinero Precio { get; private set; } = null!;
        public CantidadInventario Inventario { get; private set; } = null!;
        public bool Activo { get; private set; }
        public Guid CategoriaId { get; private set; }

        private Producto() { }

        private Producto(Sku sku, string nombre, Dinero precio, CantidadInventario inventario, Guid categoriaId)
        {
            Id = Guid.CreateVersion7();
            Sku = sku;
            Nombre = nombre;
            Precio = precio;
            Inventario = inventario;
            Activo = true;
            CategoriaId = categoriaId;
        }

        public static Producto Crear(Sku sku, string nombre, Dinero precio, CantidadInventario inventario, Guid categoriaId)
        {
            ValidarNombre(nombre);   
            return new Producto(sku, nombre.Trim(), precio, inventario, categoriaId);
        }

        public void DesactivarProducto()
        {
            Activo = false;
        }

        public void AjustarInventario(int delta)
        {
            var valor = Inventario.StockActual + delta;

            if(valor < 0)
            {
                throw new ExcepcionReglaDeNegocio("No hay stock suficiente para la operacion.");
            }

            Inventario = CantidadInventario.Crear(valor, Inventario.StockMinimo);
        }

        public void ActualizarProducto(string nombre, Dinero precio, CantidadInventario inventario, bool activo, Guid categoriaId)
        {
            ValidarNombre(nombre);
            Nombre = nombre;
            Precio = precio;
            Inventario = inventario;
            Activo = activo;
            CategoriaId = categoriaId;
        }

        private static void ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ExcepcionReglaDeNegocio("El nombre es obligatorio.");
            }

            if (nombre.Trim().Length > 200)
            {
                throw new ExcepcionReglaDeNegocio("El nombre puede tener hasta 200 caracteres.");
            }

        }
    }
}
