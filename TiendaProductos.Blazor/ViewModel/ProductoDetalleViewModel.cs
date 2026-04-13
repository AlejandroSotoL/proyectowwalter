using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TiendaProductos.Blazor.ViewModel
{
    public record ProductoDetalleViewModel(
        Guid Id,
        string Nombre,
        string? Descripcion,
        string Moneda,
        decimal Precio,
        int CantidadInventario,
        bool Activo
    );
}