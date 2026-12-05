using ProductoApi.Dominio.Excepciones;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoApi.Dominio.ObjetosDeValor
{
    public sealed record Sku
    {
        public string Valor { get; }

        private Sku(string valor)
        {
            Valor = valor;
        }

        public static Sku Crear(string valor)
        {
            if(string.IsNullOrWhiteSpace(valor))
            {
                throw new ExcepcionReglaDeNegocio("El Sku es obligatorio.");
            }

            if(valor.Trim().Length > 20)
            {
                throw new ExcepcionReglaDeNegocio("El Sku puede tener hasta 20 caracteres");
            }

            return new Sku(valor.Trim().ToUpperInvariant());
        }
    }
}
