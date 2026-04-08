using ApiEstudiantes.Aplicacion.UsesCases.Materia_Estudiante;
using ApiEstudiantes.Comun.Interfaces.Aplicacion;
using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Aplicacion.Servicios
{
    public class MateriasEstudianteService(IDatosMateriasEstudiante datosMateriasEstudiante) : IDatosMateriasEstudianteService
    {
        public List<string> ConsultarMateriasEstudiante(string id)
        {
            MateriasEstudianteUserCase materiasEstudianteUserCase = new(datosMateriasEstudiante);
            return materiasEstudianteUserCase.ConsultarMateriasEstudiante(id);
        }

    }
}
