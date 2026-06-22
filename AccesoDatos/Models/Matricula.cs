using System;
using System.Collections.Generic;

namespace AccesoDatos.Models
{
    public partial class Matricula
    {
        public Matricula()
        {
            Calificacions = new HashSet<Calificacion>();
        }

        public int Id { get; set; }
        public int AlumnoId { get; set; }
        public int AsignaturaId { get; set; }

        public virtual Alumno Alumno { get; set; } = null!;
        public virtual Asignatura Asignatura { get; set; } = null!;
        public virtual ICollection<Calificacion> Calificacions { get; set; }
    }
}
