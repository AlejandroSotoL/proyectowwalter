using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaProductos.Dominio.Excepciones;

namespace TiendaProductos.Dominio.Producto.ObjetoDeValor
{
    public class CantidadInventario
    {
        public int Valor {get; private set;}

        private CantidadInventario(int valor )
        {
            Valor = valor;
        }

        public static CantidadInventario Crear(int valor){

            if(valor < 0)
                throw new ExcepcionDeReglaDeNegocio(" el inventario no puede ser negativo");
            return new  CantidadInventario(valor);
        }

    }
}