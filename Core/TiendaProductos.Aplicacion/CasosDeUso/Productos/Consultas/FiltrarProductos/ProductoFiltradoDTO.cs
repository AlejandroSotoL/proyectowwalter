using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.FiltrarProductos
{
    public record ProductoFiltradoDTO(
        Guid Id,
        string Nombre,
        string Moneda,
        decimal Precio
    );
}