using ApiEstudiantes.Aplicacion.Servicios;
using ApiEstudiantes.Comun.Entidades;
using ApiEstudiantes.Comun.Interfaces.Aplicacion;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ApiEstudiantes.Aplicacion
{
    public static class ServiceExtensions
    {
        public static void AddApplicationLayer(this IServiceCollection services, IConfiguration configuration)
        {
            // Registro de AutoMapper
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            // Registro automático de todos los validadores en el ensamblado actual
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // Configuración de MediatR para todos los ensamblados del proyecto 
            var assemblies = AppDomain.CurrentDomain.GetAssemblies().ToArray();
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assemblies));


            #region Servicios
            // Configuración de servicios
            services.AddTransient<IGuardarMateriasService, GuardarMateriasServices>();
            services.AddTransient<IRegistrarEstudianteService, RegistrarEstudianteService>();
            services.AddTransient<IDatosMateriasEstudianteService, MateriasEstudianteService>();
            services.AddTransient<IDatosMateriaProfesorService, MateriaProfesorService>();
            #endregion
        }

    }
}
