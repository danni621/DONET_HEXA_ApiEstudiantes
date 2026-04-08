using ApiEstudiantes.Aplicacion.UsesCases.Asignaciones;
using ApiEstudiantes.Aplicacion.UsesCases.Estudiantes;
using ApiEstudiantes.Comun.Entidades;
using ApiEstudiantes.Comun.Interfaces.Aplicacion;
using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Aplicacion.Servicios
{
    public class RegistrarEstudianteService(IRegistrarEstudiante registrarEstudiante): IRegistrarEstudianteService
    {
        public int RegisEstudiante(Estudiante estudiante)
        {
            int idestudiante = 0;

            ConsultarEmailUserCase consultarEmailUserCase = new(registrarEstudiante);
            ConsultarEstudianteUserCase consultarEstudianteUserCase = new(registrarEstudiante);
            RegistrarEstudianteUserCase registrarEstudianteUserCase = new(registrarEstudiante);


            try
            {
                if (!consultarEmailUserCase.ConsultarEmail(estudiante))
                {

                    idestudiante = registrarEstudianteUserCase.RegisEstudiante(estudiante);

                }
                else
                {
                    idestudiante = consultarEstudianteUserCase.ConsultarEstudiante(estudiante);
                    if (idestudiante == 0)
                    {
                        throw new ApplicationException("Credenciales Invalidas");
                    }

                }

            }
            catch (ApplicationException ex)
            {

                throw ex;
            }
            return idestudiante;
        }

        public List<Estudiante> ConsultarRegisEstudiante()
        {
            ConsultarEstudianteUserCase consultarEstudianteUserCase = new(registrarEstudiante);
            return consultarEstudianteUserCase.ConsultarRegisEstudiante();


        }
    }
}
