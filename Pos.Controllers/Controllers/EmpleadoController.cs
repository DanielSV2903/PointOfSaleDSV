using Microsoft.AspNetCore.Mvc;
using PointOfSale.Pos.Domain;
using Pos.Business;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Pos.Controllers.Controllers
{
    [Route("api/empleado")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly EmpleadoBusiness empleadoBusiness;

        public EmpleadoController(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("IF0009_ PointOfSaleC4J816")
                ??throw new InvalidOperationException("La cadena de conexión no está configurada.");
            this.empleadoBusiness = new EmpleadoBusiness(connectionString);
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetEmpleados()
        {
            try
            {
                var empleados = await empleadoBusiness.GetEmpleados();
                return Ok(empleados);
            }
            catch (Exception ex)
            {             
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
    }
}
