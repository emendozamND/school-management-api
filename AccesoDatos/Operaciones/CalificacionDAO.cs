using AccesoDatos.Models; // Importa los modelos y el contexto de la base de datos
using System; // Importa clases básicas del sistema
using System.Collections.Generic; // Permite usar listas como List<T>
using System.Linq; // Permite usar LINQ, por ejemplo Where()
using System.Text; // Librería para manejo de texto, aunque aquí no se usa
using System.Threading.Tasks; // Librería para tareas asíncronas, aunque aquí no se usa

namespace AccesoDatos.Operaciones // Define el espacio de nombres donde estará esta clase
{
    public class CalificacionDAO // Clase DAO encargada de operaciones de base de datos para Calificacion
    {
        ProyectoContext contexto = new ProyectoContext(); // Crea una instancia del contexto para acceder a la base de datos

        public List<Calificacion> Seleccionar(int id) // Método que devuelve una lista de calificaciones según el id de matrícula
        {
            var calificaciones = contexto.Calificacions.Where(c => c.MatriculaId == id).ToList(); // Busca las calificaciones donde MatriculaId sea igual al id recibido
            return calificaciones; // Regresa la lista de calificaciones encontradas
        }
        public bool agregarCalificacion(Calificacion calif) 
        {
            try
            {
                contexto.Calificacions.Add(calif);
                contexto.SaveChanges();
                return true;
            }
            catch(Exception ex) 
            {
                    Console.WriteLine(ex.ToString());
                    return false;
            }
        }
        public bool eliminarCalificacion(int id)
        {
            try 
            {
                var calificacion = contexto.Calificacions.Where(c => c.Id == id).FirstOrDefault();

                if(calificacion !=null)
                {
                    contexto.Calificacions.Remove(calificacion);
                    contexto.SaveChanges();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }

        }
            

    }
}