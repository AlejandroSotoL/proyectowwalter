using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using TiendaProductos.Aplicacion.CasosDeUso.Productos.Comandos.CrearProducto;

namespace TiendaProductos.Aplicacion.CasosDeUso.Productos.Validadores
{
    public class CrearProductoValidator : AbstractValidator<ComandoCrearProducto>
    {
        public CrearProductoValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre es requerido.")
                .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres.");

            RuleFor(x => x.Descripcion)
                .MaximumLength(500).WithMessage("La descripción no puede exceder 500 caracteres.");

            RuleFor(x => x.Precio)
                .GreaterThan(0).WithMessage("El precio debe ser mayor a 0.");

            RuleFor(x => x.CantidadInventario)
                .GreaterThanOrEqualTo(0).WithMessage("La cantidad en inventario no puede ser negativa.");
        }
    }
}