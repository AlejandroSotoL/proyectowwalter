using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TiendaProductos.Dominio.Entities;

namespace TiendaProductos.Infraestructura.Persistencia
{
    public class ProductoConfig : IEntityTypeConfiguration<Producto>
    {
        public void Configure(EntityTypeBuilder<Producto> builder){
            
            builder.Property(p => p.Nombre)
            .IsRequired()
            .HasMaxLength(200);
            
            builder.HasIndex(p => p.Nombre).IsUnique();
            
            builder.Property(p => p.Descripcion).HasMaxLength(2000);

            
            builder.ComplexProperty(p => p.Precio, accion => {
                accion.Property(p => p.Monto).HasColumnName("Precio").HasPrecision(18,2);
                accion.Property(p => p.Moneda).HasColumnName("Moneda");
            });
            
            builder.OwnsOne(p => p.CantidadInventario, accion => {
                accion.Property(p => p.Valor).HasColumnName("Inventario");
            });
        }
    }
}