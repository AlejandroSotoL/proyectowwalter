using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TiendaProductos.WebAPI.DTOs.Productos;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.CrearProducto;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.ActualizarProducto;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.AjustarInventario;
using TiendaProductos.WebAPI.DTOs;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.ObtenerProductoPorID;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.FiltrarProductos;
using MediatR;

    

namespace TiendaProductos.WebAPI.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {

        private readonly IMediator _mediador;

        public ProductoController(IMediator mediador){
            _mediador = mediador;
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearProductoDTO dto, CancellationToken ct){
            
            var comando = new ComandoCrearProducto(
                Nombre: dto.Nombre,
                Descripcion: dto.Descripcion,
                Precio: dto.Precio,
                Moneda: dto.Moneda,
                CantidadInventario: dto.CantidadInventario
            );

            var id = await _mediador.Send(comando, ct);
            
            return CreatedAtAction(nameof(Get), new { id }, id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar([FromRoute] Guid id, [FromBody] ActualizarProductoDTO dto, CancellationToken ct){
            
            var comando = new ComandoActualizarProducto(
                Id: id,
                Nombre: dto.Nombre,
                Descripcion: dto.Descripcion,
                Precio: dto.Precio,
                Moneda: dto.Moneda,
                CantidadInventario: dto.CantidadInventario,
                Activo: dto.Activo
            );

            await _mediador.Send(comando, ct);
            
            return NoContent();
        }

        [HttpPut("{id}/Inventario")]
        public async Task<IActionResult> AjustarInventario([FromRoute] Guid id, [FromBody] AjusteInventarioDTO dto, CancellationToken ct){
            
            var comando = new ComandoAjustarIInventario(
                Id: id,
                Cantidad: dto.Cantidad
            );

            await _mediador.Send(comando, ct);
            
            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] Guid id, CancellationToken ct){
            
            var consulta = new ConsultaObtenerProductoPorID(id);
            var producto = await _mediador.Send(consulta, ct);
            
            return Ok(producto);
        }

        [HttpGet]
        public async Task<IActionResult> GetFiltrado(string? nombre, bool? activo, CancellationToken ct){
            var consulta = new ConsultasFiltrarProductos(nombre, activo);
            var productos = await _mediador.Send(consulta, ct);
            return Ok(productos);
        }
    }
}