using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoApi.Dominio.Excepciones
{
    public class ExcepcionReglaDeNegocio: Exception
    {
        public ExcepcionReglaDeNegocio(string mensaje): base(mensaje) { }
    }
}
