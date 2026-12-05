using ProductoApi.Dominio.Excepciones;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoApi.Dominio.ObjetosDeValor
{
    public sealed record CantidadInventario
    {
        public int StockActual { get; }
        public int StockMinimo { get; }

        private CantidadInventario(int stockActual, int stockMinimo)
        {
            StockActual = stockActual;
            StockMinimo = stockMinimo;
        }

        public static CantidadInventario Crear(int stockActual, int stockMinimo)
        {
            if(stockActual < 0)
            {
                throw new ExcepcionReglaDeNegocio("El stock actual no puede ser negativo");
            }

            if(stockMinimo < 0)
            {
                throw new ExcepcionReglaDeNegocio("El stock minimo no puede ser negativo");
            }

            return new CantidadInventario(stockActual, stockMinimo);
        }
    }
}
