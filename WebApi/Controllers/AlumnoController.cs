using AccesoDatos.Models;
using AccesoDatos.Operaciones;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api")]
    [ApiController]
    public class AlumnoController : ControllerBase
    {
        private AlumnoDAO alumnoDAO = new AlumnoDAO();

        [HttpGet("alumnosprofesor")]
        public List<AlumnoProfesor> AlumnosProfesor(string usuario)
        {
            return alumnoDAO.SeleccionarAlumnosProfesor(usuario);
        }
        [HttpGet("alumno")]
        public Alumno getAlumno(int id)
        {
            return alumnoDAO.Seleccionar(id);
        }
        [HttpPut("alumno")]
        public bool ActualizarAlumno([FromBody]Alumno alumno)
        {
            return alumnoDAO.Actualizar(alumno.Id, alumno.Dni, alumno.Nombre, alumno.Direccion, alumno.Edad, alumno.Email);
        }
        [HttpPost("alumno")]
        
        public bool InsertarMatricular([FromBody] Alumno alumno, [FromQuery] int id_asig)

        {
            return alumnoDAO.InsertarYMatricular(alumno.Dni, alumno.Nombre, alumno.Direccion, alumno.Edad, alumno.Email, id_asig);
        }
        [HttpDelete("alumno")]
        public bool EliminarAlumno(int id)
        {
            return alumnoDAO.eliminarAlumno(id);
        }
    }
}
