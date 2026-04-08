using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;
using ApiEstudiantes.Infraestructura.Datos.Asignaciones;
using ApiEstudiantes.Infraestructura.Datos.DatosEstudiante;
using ApiEstudiantes.Infraestructura.Datos.Materia_Estudiante;
using ApiEstudiantes.Infraestructura.Datos.Materia_Profesor;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace ApiEstudiantes.Infraestructura
{
    public static class ServiceExtensions
    {
        public static void AddInstrastructureLayer(this IServiceCollection services, IConfiguration configuration)
        {
            var conexion = new Conexion.Conexion(configuration).ObtenerDatosConexion();

            services.AddScoped<IDatosAsignaciones>(_ =>
            {
                return new DatosAsignaciones(conexion);
            });

            services.AddScoped<IRegistrarEstudiante>(_ =>
            {
                return new RegistrarEstudiante(conexion);
            });


            services.AddScoped<IDatosMateriaProfesor>(_ =>
            {
                return new DatosMateriaProfesor(conexion);
            });


            services.AddScoped<IDatosMateriasEstudiante>(_ =>
            {
                return new DatosMateriasEstudiante(conexion);
            });
        }
    }
}
