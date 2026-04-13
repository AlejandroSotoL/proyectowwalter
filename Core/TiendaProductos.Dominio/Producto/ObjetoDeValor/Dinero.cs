using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using TiendaProductos.Dominio.Excepciones;

namespace TiendaProductos.Dominio.Producto.ObjetoDeValor
{
    public class Dinero
    {
        public decimal Monto {get; private set;}
        public string Moneda {get; private set;} 

        private Dinero(decimal monto, string moneda ){
            Monto = monto;
            Moneda = moneda;
        }


        public static Dinero crear(decimal monto,string moneda){
            Console.WriteLine("monto: " + monto);
            if(monto < 0)
                throw new ExcepcionDeReglaDeNegocio("el monto es inferior  y igual a 0");
            
            if(string.IsNullOrWhiteSpace(moneda))
                throw new ExcepcionDeReglaDeNegocio("la moneda no puede ser null o vacia");

            return new Dinero(monto, moneda);
        }
    }
}