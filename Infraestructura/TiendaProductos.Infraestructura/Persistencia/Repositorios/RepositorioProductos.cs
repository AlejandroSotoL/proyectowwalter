using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TiendaProductos.Aplicacion.Contratos;
using TiendaProductos.Dominio.Entities;


namespace TiendaProductos.Infraestructura.Persistencia.Repositorios
{
    public class RepositorioProductos : IRepositorioProductos
    {
        private readonly ApplicationDbContext _context;

        public RepositorioProductos(ApplicationDbContext context){
            _context = context;
        }

        public async Task ActualizarProducto(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }

        public async Task AgregarProducto(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Existe(string nombre)
        {
            return await _context.Productos.AnyAsync(p => p.Nombre == nombre);
        }

        public async Task<List<Producto>> ObtenerFiltrado(string? nombre, bool? activo)
        {
            var query = _context.Productos.AsQueryable();
            if (!string.IsNullOrEmpty(nombre)){
                query = query.Where(p => p.Nombre.Contains(nombre));
            }
            if (activo.HasValue){
                query = query.Where(p => p.Activo == activo.Value);
            }
            return await query.ToListAsync();
        }

        public async Task<Producto> ObtenerPorId(Guid id)
        {
            return await _context.Productos.FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}