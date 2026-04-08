using ApiEstudiantes.Comun.Interfaces.Aplicacion;
using ApiEstudiantes.Infraestructura.Datos.Materia_Estudiante;
using Microsoft.AspNetCore.Mvc;

namespace DOTNET_HEXA_ApiEstudiantes_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MateriasEstudianteController : ControllerBase
    {

        private readonly IDatosMateriasEstudianteService _datosMateriasEstudianteService;
        public MateriasEstudianteController(IDatosMateriasEstudianteService datosMateriasEstudianteService)
        {
            _datosMateriasEstudianteService = datosMateriasEstudianteService;
        }

        [HttpGet(Name = "GetMateriaEstudiantes")]
        public ActionResult<List<string>> Get(string id)
        {
            try
            {
                return _datosMateriasEstudianteService.ConsultarMateriasEstudiante(id);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
