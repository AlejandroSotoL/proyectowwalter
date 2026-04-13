using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaProductos.Dominio.Entities;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.FiltrarProductos;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.FiltrarProductos
{
    public static class MapeadorExtensions
    {
        public static ProductoFiltradoDTO ToProductoFiltradoDTO(this Producto producto){
            return new ProductoFiltradoDTO(
                Id: producto.Id,
                Nombre: producto.Nombre,
                Moneda: producto.Precio.Moneda,
                Precio: producto.Precio.Monto
            );
        }
    }
}