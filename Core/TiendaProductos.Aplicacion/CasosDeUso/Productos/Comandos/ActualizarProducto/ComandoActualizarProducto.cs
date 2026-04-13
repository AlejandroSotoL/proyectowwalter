using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.ActualizarProducto
{
    public record ComandoActualizarProducto(
        Guid Id,
        string Nombre,
        string? Descripcion,
        decimal Precio,
        string Moneda,
        int CantidadInventario,
        bool Activo
    ) : IRequest;
}