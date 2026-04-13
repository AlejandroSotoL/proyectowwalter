using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.CrearProducto
{
    public record ComandoCrearProducto(
        string Nombre,
        string? Descripcion,
        decimal Precio,
        string Moneda,
        int CantidadInventario
    ) : IRequest<Guid>;
    
}