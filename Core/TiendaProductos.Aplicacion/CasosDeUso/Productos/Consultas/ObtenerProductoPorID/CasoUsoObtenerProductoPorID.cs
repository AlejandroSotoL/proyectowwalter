using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaProductos.Aplicacion.Contratos;
using TiendaProductos.Aplicacion.Excepciones;
using MediatR;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.ObtenerProductoPorID
{
    public class CasoUsoObtenerProductoPorID : IRequestHandler<ConsultaObtenerProductoPorID, ProductoDetalleDTO>
    {
        private readonly IRepositorioProductos _repositorioProductos;

        public CasoUsoObtenerProductoPorID(IRepositorioProductos repositorioProductos) 
        {
            _repositorioProductos = repositorioProductos;
        }
        
        public async Task<ProductoDetalleDTO> Handle(ConsultaObtenerProductoPorID consulta, CancellationToken cancellationToken){
            
            var producto = await _repositorioProductos.ObtenerPorId(consulta.Id);
            
            if(producto is null)
                throw new ExcepcionesNoEnconntradas($"no existe el producto con el id: {consulta.Id}");
            
            return producto.AProductoDetalleDTO();
        }
    }
}