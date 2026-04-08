using ApiEstudiantes.Comun.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Comun.Interfaces.Infraestrucutra
{
    public interface IDatosMateriaProfesor
    {
        List<MateriaProfesor> ConsultarMateriaProfesor();
    }
}
