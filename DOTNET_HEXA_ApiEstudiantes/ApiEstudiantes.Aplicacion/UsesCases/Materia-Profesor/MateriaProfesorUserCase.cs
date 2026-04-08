using ApiEstudiantes.Comun.Entidades;
using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Aplicacion.UsesCases.Materia_Profesor
{
    public class MateriaProfesorUserCase(IDatosMateriaProfesor datosMateriaProfesor)
    {
        public List<MateriaProfesor> ConsultarMateriaProfesor()
        {
            return datosMateriaProfesor.ConsultarMateriaProfesor(); 
        }

    }
}
