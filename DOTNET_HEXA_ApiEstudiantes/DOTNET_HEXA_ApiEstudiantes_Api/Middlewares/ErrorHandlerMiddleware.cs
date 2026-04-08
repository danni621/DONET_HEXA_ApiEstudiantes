using ApiEstudiantes.Aplicacion.Excepciones;
using ApiEstudiantes.Comun.Envoltorios;
using ApiEstudiantes.Comun.Excepciones;
using System.Net;
using System.Text.Json;

namespace DOTNET_HEXA_ApiEstudiantes_Api.Middlewares
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlerMiddleware> _logger;

        public ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception error)
            {
                var respuesta = context.Response;
                respuesta.ContentType = "application/json";
                var respuestaModelo = new Respuesta<string>() { RespuestaEstado = false, Mensaje = error.Message!, CodigoEstado = HttpStatusCode.InternalServerError };
                var codigoEstado = 500;

                switch (error)
                {
                    case ApiException e:
                        codigoEstado = (int)HttpStatusCode.OK;
                        respuestaModelo.CodigoEstado = (HttpStatusCode)codigoEstado;
                        break;
                    case KeyNotFoundException e:
                        codigoEstado = (int)HttpStatusCode.NotFound;
                        respuestaModelo.CodigoEstado = (HttpStatusCode)codigoEstado;
                        break;
                    case ValidationException e:
                        codigoEstado = (int)HttpStatusCode.BadRequest;
                        respuestaModelo.CodigoEstado = (HttpStatusCode)codigoEstado;
                        respuestaModelo.Mensaje = "Se han producido errores de validación.";
                        respuestaModelo.Errores = e.Errors;
                        break;
                    case UnauthorizedAccessException e:
                        codigoEstado = (int)HttpStatusCode.Unauthorized;
                        respuestaModelo.CodigoEstado = (HttpStatusCode)codigoEstado;
                        respuestaModelo.Mensaje = $"Acceso no autorizado: {e.Message}";
                        break;
                    default:
                        codigoEstado = (int)HttpStatusCode.InternalServerError;
                        respuestaModelo.CodigoEstado = (HttpStatusCode)codigoEstado;
                        break;
                }

                await SetContext(context, respuestaModelo, codigoEstado, error);
            }
        }

        private async Task SetContext(HttpContext context, Respuesta<string> result, int statusCode, Exception ex)
        {
            _logger.LogError("Error en ErrorHandlerMiddleware a las {datetime}, con código de estado {statusCode} y excepción {exception}", DateTime.Now, statusCode, ex);

            Console.WriteLine(ex?.Message);
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            await context.Response.WriteAsync(JsonSerializer.Serialize(result, options));
        }
    }
}
