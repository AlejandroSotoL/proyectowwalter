using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;
using TiendaProductos.Dominio.Excepciones;
using TiendaProductos.Aplicacion.Excepciones;

namespace TiendaProductos.WebAPI.Middleware
{
    public class MenejadorEcxcepcionesMiddleware
    {
        private readonly RequestDelegate _next;

        public MenejadorEcxcepcionesMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await ManejarExcepcionAsync(context, ex);
            }
        }

        private async Task ManejarExcepcionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = ex switch
            {
                ExcepcionDeReglaDeNegocio => StatusCodes.Status400BadRequest,
                ExcepcionesNoEnconntradas => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status500InternalServerError
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = ex.Message }));
        }
    }

    public static class ManejadorExcepcionesMiddlewareExtensions{
        public static IApplicationBuilder UseManejadorExcepciones(this IApplicationBuilder builder){
            return builder.UseMiddleware<MenejadorEcxcepcionesMiddleware>();
        }
    }
}