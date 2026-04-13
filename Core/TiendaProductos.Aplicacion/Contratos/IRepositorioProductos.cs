using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaProductos.Dominio.Entities;

namespace TiendaProductos.Aplicacion.Contratos
{
    public interface IRepositorioProductos
    {
        Task AgregarProducto(Producto producto);
        Task<bool> Existe(string nombre);

        Task<Producto> ObtenerPorId(Guid id);

        Task ActualizarProducto(Producto producto);

        Task<List<Producto>> ObtenerFiltrado(string? nombre, bool? activo);
    }
}