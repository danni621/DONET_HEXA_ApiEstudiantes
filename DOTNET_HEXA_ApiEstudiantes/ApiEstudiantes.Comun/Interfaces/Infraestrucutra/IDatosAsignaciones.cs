using ApiEstudiantes.Comun.Entidades;

namespace ApiEstudiantes.Comun.Interfaces.Infraestrucutra
{
    public interface IDatosAsignaciones
    {

        void GuardarMaterias(string id, int idmatpro);

        void UpdateMaterias(string id);

        List<MateriaProfesor> ConsultarMateriaEstudiante(string id);
    }
}
