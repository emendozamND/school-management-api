using AccesoDatos.Models; // Importa las clases modelo (Calificacion, Alumno, etc.)
using AccesoDatos.Operaciones; // Importa los DAO que realizan operaciones sobre la base de datos
using Microsoft.AspNetCore.Http; // Librería para manejo de peticiones y respuestas HTTP
using Microsoft.AspNetCore.Mvc; // Librería que permite crear controladores y APIs REST

namespace WebApi.Controllers // Espacio de nombres donde se agrupan los controladores
{
    [Route("api")] // Define la ruta base de todos los endpoints de este controlador
    [ApiController] // Indica que esta clase es un controlador API de ASP.NET Core
    public class CalificacionController : ControllerBase // Controlador encargado de gestionar las calificaciones
    {
        // Se crea una instancia del DAO para acceder a las operaciones de la base de datos
        private CalificacionDAO calificacionDAO = new CalificacionDAO();

        // Endpoint GET:
        // URL: https://localhost:7113/api/calificaciones?idMatricula=6
        [HttpGet("calificaciones")]
        public List<Calificacion> get([FromQuery] int idMatricula)
        {
            // Llama al DAO para obtener las calificaciones asociadas a la matrícula recibida
            return calificacionDAO.Seleccionar(idMatricula);
        }

        // Endpoint POST:
        // URL: https://localhost:7113/api/calificacion
        [HttpPost("calificacion")]
        public bool agregar([FromBody] Calificacion calif)
        {
            // Recibe un objeto Calificacion en formato JSON desde el Body
            // y lo envía al DAO para insertarlo en la base de datos
            return calificacionDAO.agregarCalificacion(calif);
        }
        [HttpDelete("calificacion")]
        public bool eliminar(int id)
        {
            return calificacionDAO.eliminarCalificacion(id);
        }
    }
}