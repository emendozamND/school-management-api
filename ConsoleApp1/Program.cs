using System;
using AccesoDatos.Models;
using AccesoDatos.Operaciones;

class Program
{
    static void Main(string[] args)
    {
        AlumnoDAO opAlumno = new AlumnoDAO();
        //opAlumno.Insertar("45456T", "Jose Antonio Ruiz", "C/Paraguay 7", 20, "jaruiz@gmail.com");
        //opAlumno.Actualizar(11, "45456T", "Jose Antonio Ruiz", "C/Argentina 52", 25, "jaruiz@gmail.com");
        opAlumno.Eliminar(11);

        var alumnos = opAlumno.SeleccionarTodos();

        Console.WriteLine("Hello, World!");
        foreach (var alum in alumnos)
        {
            Console.WriteLine(alum.Nombre);
        }

        Console.WriteLine("############");

        var alumno = opAlumno.Seleccionar(1);
        if (alumno != null)
        {
            Console.WriteLine("El alumno con Id = 1 es: " + alumno.Nombre);
        }
        else
        {
            Console.WriteLine("El alumno no existe");
        }
        Console.WriteLine("############");
        var alumasig = opAlumno.SeleccionarAlumnosAsignaturas();
        foreach (AlumnoAsignatura alasig in alumasig)
        {
            Console.WriteLine(alasig.NombreAlumno + "->" + alasig.NombreAsignatura);
        }

        
       
    }
}