using ApiEstudiantes.Comun.Entidades;
using ApiEstudiantes.Comun.Interfaces.Aplicacion;
using Microsoft.AspNetCore.Mvc;

namespace DOTNET_HEXA_ApiEstudiantes_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MateriaProfesorController : ControllerBase
    {

        private readonly IDatosMateriaProfesorService _datosMateriaProfesorService;
        public MateriaProfesorController(IDatosMateriaProfesorService datosMateriaProfesorService)
        {
            _datosMateriaProfesorService = datosMateriaProfesorService;
        }


        [HttpGet(Name = "GetMateriaProfesor")]
        public ActionResult<List<MateriaProfesor>> Get()
        {
            try
            {
                return _datosMateriaProfesorService.ConsultarMateriaProfesor();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    };
}
