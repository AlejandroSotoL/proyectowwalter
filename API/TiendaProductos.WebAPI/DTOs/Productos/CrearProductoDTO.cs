using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TiendaProductos.WebAPI.DTOs.Productos
{
    public class CrearProductoDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public string Moneda { get; set; } = string.Empty;
        public int CantidadInventario { get; set; }
    }
}