using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaProductos.Aplicacion.Contratos;
using TiendaProductos.Dominio.Entities;
using TiendaProductos.Dominio.Producto.ObjetoDeValor;
using TiendaProductos.Aplicacion.Excepciones;
using MediatR;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.ActualizarProducto
{
    public class CasoUsoActualizarProducto : IRequestHandler<ComandoActualizarProducto>
    {
        private readonly IRepositorioProductos _repositorioProductos;

        public CasoUsoActualizarProducto(IRepositorioProductos repositorioProductos) 
        {
            _repositorioProductos = repositorioProductos;
        }
        public async Task Handle(ComandoActualizarProducto comando, CancellationToken cancellationToken){

            var producto = await _repositorioProductos.ObtenerPorId(comando.Id);
            
            if(producto is null)
                throw new ExcepcionesNoEnconntradas($"no existe el producto con el id: {comando.Id}");
            
            var dinero = Dinero.crear(comando.Precio, comando.Moneda);
            var cantidadInventario = CantidadInventario.Crear(comando.CantidadInventario);

            producto.Actualizar(
                nombre: comando.Nombre,
                descripcion: comando.Descripcion,
                precio: dinero,
                cantidadInventario: cantidadInventario
            );

            await _repositorioProductos.ActualizarProducto(producto);
        }
        
    }
}