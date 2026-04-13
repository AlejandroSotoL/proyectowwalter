using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaProductos.Aplicacion.Contratos;
using TiendaProductos.Aplicacion.Excepciones;
using MediatR;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.AjustarInventario
{
    public class CasoUsoAjustarInventario : IRequestHandler<ComandoAjustarIInventario>
    {
        private readonly IRepositorioProductos _repositorioProductos;

        public CasoUsoAjustarInventario(IRepositorioProductos repositorioProductos) 
        {
            _repositorioProductos = repositorioProductos;
        }
        public async Task Handle(ComandoAjustarIInventario comando, CancellationToken cancellationToken){

            var producto = await _repositorioProductos.ObtenerPorId(comando.Id);
            
            if(producto is null)
                throw new ExcepcionesNoEnconntradas($"no existe el producto con el id: {comando.Id}");
            
            producto.ActualizarCantidadInventario(comando.Cantidad);

            await _repositorioProductos.ActualizarProducto(producto);
        }
    }
}