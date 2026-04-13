using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaProductos.Aplicacion.Contratos;
using TiendaProductos.Dominio.Entities;
using TiendaProductos.Dominio.Excepciones;
using TiendaProductos.Dominio.Producto.ObjetoDeValor;
using MediatR;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.CrearProducto
{
    public class CasoUsoCrearProducto : IRequestHandler<ComandoCrearProducto, Guid>
    {

        private readonly IRepositorioProductos _repositorioProductos;

        public CasoUsoCrearProducto(IRepositorioProductos repositorioProductos) 
        {
            _repositorioProductos = repositorioProductos;
        }
        public async Task<Guid> Handle(ComandoCrearProducto comando, CancellationToken cancellationToken){

            var existe = await _repositorioProductos.Existe(comando.Nombre);
            
            if(existe)
                throw new ExcepcionDeReglaDeNegocio($"ya existe el prodcuto con el nombre: {comando.Nombre}");
            
            var dinero = Dinero.crear(comando.Precio, comando.Moneda);
            var cantidadInventario = CantidadInventario.Crear(comando.CantidadInventario);

            var producto = Producto.Crear(
                nombre: comando.Nombre,
                descripcion: comando.Descripcion,
                precio: dinero,
                cantidadInventario: cantidadInventario
            );

            await _repositorioProductos.AgregarProducto(producto);

            return producto.Id;
        }
    }
}