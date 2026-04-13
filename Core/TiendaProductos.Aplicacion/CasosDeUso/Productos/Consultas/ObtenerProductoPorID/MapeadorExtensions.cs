using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaProductos.Dominio.Entities;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.ObtenerProductoPorID
{
    public static class MapeadorExtensions
    {
        public static ProductoDetalleDTO AProductoDetalleDTO(this Producto producto){
            return new ProductoDetalleDTO(
                Id: producto.Id,
                Nombre: producto.Nombre,
                Descripcion: producto.Descripcion,
                Precio: producto.Precio.Monto,
                Moneda: producto.Precio.Moneda,
                CantidadInventario: producto.CantidadInventario.Valor,
                Activo: producto.Activo
            );
        }
    }
}