using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TiendaProductos.Dominio.Excepciones
{
    public class ExcepcionDeReglaDeNegocio : Exception
    {
        
        public ExcepcionDeReglaDeNegocio(string mensaje) : base(mensaje)
        {
            
        }
    }
}