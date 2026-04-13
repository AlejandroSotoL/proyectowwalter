using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.FiltrarProductos
{
    public record ConsultasFiltrarProductos(string? Nombre, bool? Activo) : IRequest<List<ProductoFiltradoDTO>>;
}