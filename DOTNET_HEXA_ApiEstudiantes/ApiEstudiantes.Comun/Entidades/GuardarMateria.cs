using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Comun.Entidades
{
    public class GuardarMateria
    {
        public string id { get; set; }
        public List<MateriaProfesor> materias { get; set; }
    }
}
