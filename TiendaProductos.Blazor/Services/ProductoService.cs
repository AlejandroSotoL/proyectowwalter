using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.CrearProducto;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.ActualizarProducto;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.AjustarInventario;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.ObtenerProductoPorID;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.FiltrarProductos;
using TiendaProductos.Blazor.ViewModel;
using TiendaProductos.Blazor.Extensions;

namespace TiendaProductos.Blazor.Services
{
    public class ProductoService
    {
        private readonly IMediator _mediator;

        public ProductoService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<Guid> Crear(CrearProductoViewModel modelo, CancellationToken ct)
        {
            var comando = new ComandoCrearProducto(
                modelo.Nombre,
                modelo.Descripcion,
                modelo.Precio,
                modelo.Moneda,
                modelo.CantidadInventario
            );

            return await _mediator.Send(comando, ct);
        }

        public async Task Actualizar(Guid id, ActualizarProductoViewModel viewModel, CancellationToken ct)
        {
            var comando = new ComandoActualizarProducto(
                id,
                viewModel.Nombre,
                viewModel.Descripcion,
                viewModel.Precio,
                viewModel.Moneda,
                viewModel.CantidadInventario,
                viewModel.Activo
            );

            await _mediator.Send(comando, ct);
        }

        public async Task AjustarInventario(Guid id, int cantidad, CancellationToken ct)
        {
            var comando = new ComandoAjustarIInventario(id, cantidad);
            await _mediator.Send(comando, ct);
        }

        public async Task<ProductoDetalleViewModel> ObtenerPorId(Guid id, CancellationToken ct)
        {
            var consulta = new ConsultaObtenerProductoPorID(id);
            var producto = await _mediator.Send(consulta, ct);
            return producto.ToViewModel();
        }

        public async Task<IEnumerable<ProductoFiltradoViewModel>> Filtrar(string? nombre, bool? activo, CancellationToken ct)
        {
            var consulta = new ConsultasFiltrarProductos(nombre, activo);
            var productos = await _mediator.Send(consulta, ct);
            return productos.Select(p => p.ToViewModel());
        }
    }
}