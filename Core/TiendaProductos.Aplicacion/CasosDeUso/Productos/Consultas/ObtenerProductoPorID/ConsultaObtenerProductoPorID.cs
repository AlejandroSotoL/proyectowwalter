using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.ObtenerProductoPorID
{
    public record ConsultaObtenerProductoPorID(Guid Id) : IRequest<ProductoDetalleDTO>;
}