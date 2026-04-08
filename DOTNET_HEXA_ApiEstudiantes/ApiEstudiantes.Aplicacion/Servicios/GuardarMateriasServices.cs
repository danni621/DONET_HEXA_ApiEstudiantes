using ApiEstudiantes.Aplicacion.UsesCases.Asignaciones;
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
    public class GuardarMateriasServices(IDatosAsignaciones datosAsignaciones) : IGuardarMateriasService
    {
        public void GuardarMaterias(GuardarMateria materia)
        {

            GuardarMateriaUserCase guardarMateriaUserCase = new(datosAsignaciones);
            UpdateMateriasUserCase updateMateriasUserCase = new(datosAsignaciones);

            updateMateriasUserCase.UpdateMaterias(materia.id);
            foreach (var item in materia.materias)
            {
                guardarMateriaUserCase.GuardarMateria(materia.id, item.id_materia_profesor);
            }

        }

        public List<MateriaProfesor> ConsultarMateriaEstudiante(string id)
        {
            return datosAsignaciones.ConsultarMateriaEstudiante(id);
        }
    }
}
