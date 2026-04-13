    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using TiendaProductos.Aplicacion.Contratos;
    using TiendaProductos.Infraestructura.Persistencia;
    using TiendaProductos.Infraestructura.Persistencia.Repositorios;
    using Microsoft.Extensions.Configuration;

    namespace TiendaProductos.Infraestructura.InyeccionDependecias
    {
        public static class InyeccionDependencia
        {   
            public static IServiceCollection AddInfraestructura(this IServiceCollection services, IConfiguration configuration){
                services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
                services.AddScoped<IRepositorioProductos, RepositorioProductos>();
                return services;
            }
        }
    }