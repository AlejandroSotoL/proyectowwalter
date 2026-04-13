using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TiendaProductos.Aplicacion.Excepciones
{
    public class ExcepcionesNoEnconntradas : Exception
    {
        public ExcepcionesNoEnconntradas(string message) : base(message)
        {
            
        }
    }
}