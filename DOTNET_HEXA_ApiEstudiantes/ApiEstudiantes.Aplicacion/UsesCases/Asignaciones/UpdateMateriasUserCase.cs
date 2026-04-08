using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Aplicacion.UsesCases.Asignaciones
{
    public class UpdateMateriasUserCase(IDatosAsignaciones datosAsignaciones)
    {
        public void UpdateMaterias(string id) 
        {
            datosAsignaciones.UpdateMaterias(id);
        }
    }
}
