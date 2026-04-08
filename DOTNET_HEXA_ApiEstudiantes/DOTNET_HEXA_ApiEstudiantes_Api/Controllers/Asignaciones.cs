using ApiEstudiantes.Comun.Entidades;
using ApiEstudiantes.Comun.Interfaces.Aplicacion;
using ApiEstudiantes.Infraestructura.Datos.Asignaciones;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace DOTNET_HEXA_ApiEstudiantes_Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class Asignaciones: ControllerBase
    {

        private readonly IGuardarMateriasService _guardarMateriasServices;
        public Asignaciones(IGuardarMateriasService guardarMateriasServices)
        {
            _guardarMateriasServices = guardarMateriasServices;
        }


        [HttpPost(Name = "PostGuardarMaterias")]
        public ActionResult<string> Post(GuardarMateria materia)
        {
            try
            {
                _guardarMateriasServices.GuardarMaterias(materia);  

                return JsonConvert.SerializeObject("Materias Asignadas");
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [HttpGet(Name = "GetMateriaEstudiante")]
        public ActionResult<List<MateriaProfesor>> Get(string id)
        {
            try
            {
                return _guardarMateriasServices.ConsultarMateriaEstudiante(id);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
