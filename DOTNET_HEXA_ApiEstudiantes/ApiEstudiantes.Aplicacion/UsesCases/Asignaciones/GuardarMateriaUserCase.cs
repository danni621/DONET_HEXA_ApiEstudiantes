using ApiEstudiantes.Comun.Entidades;
using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Aplicacion.UsesCases.Asignaciones
{
    public class GuardarMateriaUserCase(IDatosAsignaciones datosAsignaciones)
    {

        public void GuardarMateria(string id, int idmatpro)
        {
            datosAsignaciones.GuardarMaterias(id , idmatpro);

        }

    }
}
