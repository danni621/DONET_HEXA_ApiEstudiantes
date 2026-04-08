using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Aplicacion.UsesCases.Materia_Estudiante
{
    public class MateriasEstudianteUserCase(IDatosMateriasEstudiante datosMateriasEstudiante)
    {
        public List<string> ConsultarMateriasEstudiante(string id)
        {
            return datosMateriasEstudiante.ConsultarMateriasEstudiante(id);
        }

    }
}
