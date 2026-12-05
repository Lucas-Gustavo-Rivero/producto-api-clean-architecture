using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.Excepciones
{
    public class ExcepcionNoExiste: Exception
    {
        public ExcepcionNoExiste(string mesage): base(mesage) { }
    }
}
