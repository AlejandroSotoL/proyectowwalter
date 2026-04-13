using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.ObtenerProductoPorID
{
    public record ProductoDetalleDTO(
        Guid Id,
        string Nombre,
        string? Descripcion,
        decimal Precio,
        string Moneda,
        int CantidadInventario,
        bool Activo
    );
}