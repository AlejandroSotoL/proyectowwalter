using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TiendaProductos.Blazor.ViewModel
{
    public record ProductoFiltradoViewModel(
        Guid Id,
        string Nombre,
        string Moneda,
        decimal Precio
    );
}