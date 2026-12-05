using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.Excepciones
{
    public class ExcepcionConflict: Exception
    {
        public ExcepcionConflict(string mesaje): base(mesaje) { }
    }
}
