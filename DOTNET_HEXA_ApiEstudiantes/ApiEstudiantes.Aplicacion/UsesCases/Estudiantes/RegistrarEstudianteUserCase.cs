using ApiEstudiantes.Comun.Entidades;
using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;

namespace ApiEstudiantes.Aplicacion.UsesCases.Estudiantes
{
    public class RegistrarEstudianteUserCase(IRegistrarEstudiante registrarEstudiante)
    {
        public int RegisEstudiante(Estudiante estudiante)
        {
            return registrarEstudiante.RegisEstudiante(estudiante);
        }
    }
}
