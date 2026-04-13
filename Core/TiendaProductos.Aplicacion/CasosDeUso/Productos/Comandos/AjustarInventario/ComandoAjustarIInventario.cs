using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.AjustarInventario
{
    public record ComandoAjustarIInventario(
        Guid Id,
        int Cantidad
    ) : IRequest;
}