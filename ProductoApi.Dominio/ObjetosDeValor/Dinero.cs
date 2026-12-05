using ProductoApi.Dominio.Excepciones;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoApi.Dominio.ObjetosDeValor
{
    public sealed record Dinero
    {
        public decimal Monto { get; }
        public string Moneda { get; } = string.Empty;

        private Dinero(decimal monto, string moneda)
        {
            Monto = monto;
            Moneda = moneda;
        }

        public static Dinero Crear(decimal monto, string moneda)
        {
            if(monto <= 0)
            {
                throw new ExcepcionReglaDeNegocio("El monto debe de ser positivo.");
            }

            if(string.IsNullOrWhiteSpace(moneda))
            {
                throw new ExcepcionReglaDeNegocio("El campo moneda es obligatorio.");
            }

            if(moneda.Trim().Length != 3)
            {
                throw new ExcepcionReglaDeNegocio("El campo moneda solo puede tener 3 caracteres.");
            }

            return new Dinero(monto, moneda.Trim().ToUpperInvariant());
        }

        
    }
}
