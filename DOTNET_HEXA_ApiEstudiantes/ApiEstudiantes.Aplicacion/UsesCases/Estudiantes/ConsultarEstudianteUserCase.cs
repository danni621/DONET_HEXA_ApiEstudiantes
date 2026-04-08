using ApiEstudiantes.Comun.Entidades;
using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;


namespace ApiEstudiantes.Aplicacion.UsesCases.Estudiantes
{
    public class ConsultarEstudianteUserCase(IRegistrarEstudiante registrarEstudiante)
    {
        public int ConsultarEstudiante(Estudiante estudiante)
        {

            return registrarEstudiante.ConsultarEstudiante(estudiante);
        }

        public List<Estudiante> ConsultarRegisEstudiante()
        {
            return registrarEstudiante.ConsultarRegisEstudiante();
        }
    }
}
