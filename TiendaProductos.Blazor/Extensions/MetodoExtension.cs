using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.FiltrarProductos;
using TiendaProductos.Blazor.ViewModel;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.ObtenerProductoPorID;

namespace TiendaProductos.Blazor.Extensions
{
    public static class MetodoExtension
    {
        public static ProductoFiltradoViewModel ToViewModel(this ProductoFiltradoDTO dto)
        {
           return new ProductoFiltradoViewModel(
            Id: dto.Id,
            Nombre: dto.Nombre,
            Moneda: dto.Moneda,
            Precio: dto.Precio
           );
        }

        public static ProductoDetalleViewModel ToViewModel(this ProductoDetalleDTO dto)
        {
            return new ProductoDetalleViewModel(
                Id: dto.Id,
                Nombre: dto.Nombre,
                Descripcion: dto.Descripcion,
                Moneda: dto.Moneda,
                Precio: dto.Precio,
                CantidadInventario: dto.CantidadInventario,
                Activo: dto.Activo
            );
        }
    }
}