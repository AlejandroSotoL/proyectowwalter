using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaProductos.Aplicacion.Contratos;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.FiltrarProductos;
using MediatR;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.FiltrarProductos
{
    public class CasoUsoFiltrarProductos : IRequestHandler<ConsultasFiltrarProductos, List<ProductoFiltradoDTO>>{
        
        private readonly IRepositorioProductos _repositorio;

        public CasoUsoFiltrarProductos(IRepositorioProductos repositorio){
            _repositorio = repositorio;
        }

        public async Task<List<ProductoFiltradoDTO>> Handle(ConsultasFiltrarProductos request, CancellationToken cancellationToken){
            var productos = await _repositorio.ObtenerFiltrado(request.Nombre, request.Activo);
            var productosDTO = productos.Select(producto => producto.ToProductoFiltradoDTO()).ToList();
            return productosDTO;
        }
    }
}