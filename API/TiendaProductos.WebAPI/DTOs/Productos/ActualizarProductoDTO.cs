using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TiendaProductos.WebAPI.DTOs.Productos
{
    public class ActualizarProductoDTO : CrearProductoDTO
    {
        public bool Activo { get; set; }
    }
}