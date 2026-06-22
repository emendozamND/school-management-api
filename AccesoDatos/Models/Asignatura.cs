using System;
using System.Collections.Generic;

namespace AccesoDatos.Models
{
    public partial class Asignatura
    {
        public Asignatura()
        {
            Matriculas = new HashSet<Matricula>();
        }

        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public int Creditos { get; set; }
        public string? Profesor { get; set; }

        public virtual Profesor? ProfesorNavigation { get; set; }
        public virtual ICollection<Matricula> Matriculas { get; set; }
    }
}
