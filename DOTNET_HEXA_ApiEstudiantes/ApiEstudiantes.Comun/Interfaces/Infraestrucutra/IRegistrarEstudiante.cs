using ApiEstudiantes.Comun.Entidades;
namespace ApiEstudiantes.Comun.Interfaces.Infraestrucutra
{
    public interface IRegistrarEstudiante
    {
        int RegisEstudiante(Estudiante estudiante);

        bool ConsultarEmail(Estudiante estudiante);

        int ConsultarEstudiante(Estudiante estudiante);

        List<Estudiante> ConsultarRegisEstudiante();

    }
}
