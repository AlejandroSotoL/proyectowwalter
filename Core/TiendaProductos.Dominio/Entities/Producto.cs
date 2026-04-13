using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TiendaProductos.Dominio.Excepciones;
using TiendaProductos.Dominio.Producto.ObjetoDeValor;

namespace TiendaProductos.Dominio.Entities
{
    public class Producto
    {
        public Guid Id {get; private set;} = Guid.CreateVersion7();

        public string Nombre {get; private set;}
        public string? Descripcion {get; private set;}

        public Dinero Precio {get; private set;}
        public CantidadInventario CantidadInventario {get; private set;}

    

        public bool Activo {get; private set;} = true;

        public static Producto Crear(string nombre, string? descripcion, Dinero precio, CantidadInventario cantidadInventario){

            ValidarNombre(nombre);

            return new Producto{
                Nombre = nombre,
                Descripcion = descripcion,
                Precio = precio,
                CantidadInventario = cantidadInventario
            
            };
        }


        public void Activar(){
            Activo = true;
        }

        public void Desactivar(){
            Activo = false;
        }

        public void ActualizarCantidadInventario(int nuevaCantidad){
            var nuevoValor = CantidadInventario.Valor + nuevaCantidad;
            if(nuevoValor < 0)
                throw new ExcepcionDeReglaDeNegocio("no hay suficiente stock para realizar la operacion");
            CantidadInventario = CantidadInventario.Crear(nuevoValor);
        }

        public void ActualizarPrecio(decimal precio, string moneda){
            Precio = Dinero.crear(precio, moneda);
        }

        public void Actualizar(string nombre, string? descripcion, Dinero precio, CantidadInventario cantidadInventario){
            ValidarNombre(nombre);
            Nombre = nombre;
            Descripcion = descripcion;
            Precio = precio;
            CantidadInventario = cantidadInventario;
        }


        private static void ValidarNombre(string nombre){
            if(string.IsNullOrWhiteSpace(nombre))
                throw new ExcepcionDeReglaDeNegocio("el nombre es obligatorio");
            
            if(nombre.Trim().Length > 200)
                throw new ExcepcionDeReglaDeNegocio("la maxima del nombre es de 200 caracteres");
        }

    }
}