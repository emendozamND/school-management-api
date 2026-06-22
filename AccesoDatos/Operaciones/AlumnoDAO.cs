using AccesoDatos.Context;
using AccesoDatos.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace AccesoDatos.Operaciones
{
    public class AlumnoDAO
    {
        private readonly ProyectoContext contexto = new ProyectoContext();

        public List<Alumno> SeleccionarTodos()
        {
            return contexto.Alumnos.ToList();
        }

        public Alumno Seleccionar(int id)
        {
            // Asegúrate de que la propiedad en Alumno se llame "Id"
            return contexto.Alumnos.FirstOrDefault(a => a.Id == id);
        }
        public Alumno SeleccionarPorDni(string dni)
        {
            return contexto.Alumnos.FirstOrDefault(a => a.Dni == dni);
        }
        public bool Insertar(string dni, string nombre, string direccion, int edad, string email)
        {
            try
            {
                Alumno alumno = new Alumno
                {
                    Dni = dni,
                    Nombre = nombre,
                    Direccion = direccion,
                    Edad = edad,
                    Email = email
                };

                contexto.Alumnos.Add(alumno);
                contexto.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error al insertar: " + e.Message);
                return false;
            }
        }
        public bool Actualizar(int id, string dni, string nombre, string direccion, int edad, string email)
        {
            try 
            {
                var alumno = Seleccionar(id);
                if (alumno == null)
                {
                    return false;
                }
                else 
                { 
                    alumno.Dni = dni;
                    alumno.Nombre = nombre;
                    alumno.Direccion = direccion;
                    alumno.Edad = edad;
                    alumno.Email = email;

                    contexto.SaveChanges();

                }
                return true;

            }
            catch(Exception e)
            {
                return false;
            }
        }
        public bool Eliminar(int id)
        {
            try 
            {
                var alumno = Seleccionar(id);
                if (alumno == null)
                {
                    return false;
                }
                else
                {
                    contexto.Alumnos.Remove(alumno);
                    contexto.SaveChanges(true);
                    return true;
                }
            }
            catch(Exception e)
            {
                return false;
            }
        }
        public List<AlumnoAsignatura> SeleccionarAlumnosAsignaturas()
        {
            var query = from a in contexto.Alumnos
                        join m in contexto.Matriculas on a.Id equals m.AlumnoId
                        join asig in contexto.Asignaturas on m.AsignaturaId equals asig.Id
                        select new AlumnoAsignatura
                        {
                            NombreAlumno = a.Nombre,
                            NombreAsignatura = asig.Nombre
                        };
            return query.ToList();
        }
        public List<AlumnoProfesor> SeleccionarAlumnosProfesor(string usuario)
        {
            var query = from a in contexto.Alumnos
                        join m in contexto.Matriculas on a.Id equals m.AlumnoId
                        join asig in contexto.Asignaturas on m.AsignaturaId equals asig.Id
                        where asig.Profesor == usuario
                        select new AlumnoProfesor
                        {
                            Id = a.Id,
                            Dni = a.Dni,
                            Nombre = a.Nombre,
                            Direccion = a.Direccion,
                            Edad = a.Edad,
                            Email = a.Email,
                            Asignatura = asig.Nombre,   
                            MatriculaId = m.Id
                        };

            return query.ToList();
        }
        public bool InsertarYMatricular(string dni, string nombre, string direccion, int edad, string email, int id_asig)
        {
            try
            {
                var existe = SeleccionarPorDni(dni);
                if (existe == null)
                {
                    Insertar(dni, nombre, direccion, edad, email);
                    var insertado = SeleccionarPorDni(dni);
                    Matricula m = new Matricula
                    {
                        AlumnoId = insertado.Id,
                        AsignaturaId = id_asig
                    };
                    contexto.Matriculas.Add(m);
                    contexto.SaveChanges();
                }
                else
                {
                    Matricula m = new Matricula
                    {
                        AlumnoId = existe.Id,
                        AsignaturaId = id_asig
                    };
                    contexto.Matriculas.Add(m);
                    contexto.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool eliminarAlumno(int id)
        {
            try
            {
                var alumno = contexto.Alumnos
                    .FirstOrDefault(a => a.Id == id);

                if (alumno == null)
                    return false;

                var matriculaIds = contexto.Matriculas
                    .Where(m => m.AlumnoId == id)
                    .Select(m => m.Id)
                    .ToList();

                var calificaciones = contexto.Calificacions
                    .Where(c => matriculaIds.Contains(c.MatriculaId))
                    .ToList();

                contexto.Calificacions.RemoveRange(calificaciones);

                var matriculas = contexto.Matriculas
                    .Where(m => m.AlumnoId == id)
                    .ToList();

                contexto.Matriculas.RemoveRange(matriculas);

                contexto.Alumnos.Remove(alumno);

                contexto.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }


    }
}