using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.CrearProducto;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.ActualizarProducto;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.AjustarInventario;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.ObtenerProductoPorID;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Consultas.FiltrarProductos;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;

namespace TiendaProductos.Aplicacion.InyeccionDependecias
{
    public static class InyeccionDependencias
    {
        public static IServiceCollection AddAplicacion(this IServiceCollection services){
        
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(InyeccionDependencias).Assembly));
            services.AddValidatorsFromAssembly(typeof(InyeccionDependencias).Assembly);
            return services;
        }
    }
}