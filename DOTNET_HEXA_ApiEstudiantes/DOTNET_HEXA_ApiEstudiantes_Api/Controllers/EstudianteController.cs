using ApiEstudiantes.Comun.Entidades;
using ApiEstudiantes.Comun.Interfaces.Aplicacion;
using Microsoft.AspNetCore.Mvc;

namespace DOTNET_HEXA_ApiEstudiantes_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstudianteController : ControllerBase
    {


        private readonly IRegistrarEstudianteService _registrarEstudianteService;
        public EstudianteController(IRegistrarEstudianteService registrarEstudianteService)
        {
            _registrarEstudianteService = registrarEstudianteService;
        }



        [HttpPost(Name = "PostEstudiante")]
        public ActionResult<int> Post(Estudiante estudiante)
        {
   
            try
            {
               return _registrarEstudianteService.RegisEstudiante(estudiante);

            }
            catch (ApplicationException ex)
            {

                return BadRequest(ex.Message);
            }
  
        }

        [HttpGet(Name = "GetRegistroEstudiantes")]
        public ActionResult<List<Estudiante>> Get()
        {
            try
            {
                return _registrarEstudianteService.ConsultarRegisEstudiante();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
