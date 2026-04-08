using ApiEstudiantes.Aplicacion.UsesCases.Materia_Profesor;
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
    public class MateriaProfesorService(IDatosMateriaProfesor datosMateriaProfesor): IDatosMateriaProfesorService
    {
        public List<MateriaProfesor> ConsultarMateriaProfesor()
        {
            MateriaProfesorUserCase materiaProfesorUserCase = new(datosMateriaProfesor);
            return materiaProfesorUserCase.ConsultarMateriaProfesor();  
        }
    }
}
