using ApiEstudiantes.Comun.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Comun.Interfaces.Aplicacion
{
    public interface IGuardarMateriasService
    {
        void GuardarMaterias(GuardarMateria materia);

        List<MateriaProfesor> ConsultarMateriaEstudiante(string id);
    }
}
