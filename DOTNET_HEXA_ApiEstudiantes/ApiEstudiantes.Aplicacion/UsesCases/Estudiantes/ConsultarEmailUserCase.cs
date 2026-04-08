using ApiEstudiantes.Comun.Entidades;
using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Aplicacion.UsesCases.Estudiantes
{
    public class ConsultarEmailUserCase(IRegistrarEstudiante registrarEstudiante)
    {
        public bool ConsultarEmail(Estudiante estudiante)
        { 
            return registrarEstudiante.ConsultarEmail(estudiante);
        }
    }
}
