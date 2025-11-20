using System.ComponentModel.DataAnnotations;

namespace AppUdies.Models
{
    //tabla para futuros usos, conexion entre foros y estudiantes, no fue usada en front y vista de usuario por cuestiones de privacidad 
    public class EstudianteForo
    {
        [Key]
        public int Id { get; set; }

        public int EstudianteId { get; set; }
        public virtual Estudiante Estudiante { get; set; }
        public int ForoId { get; set; }
        public virtual Foro Foro { get; set; }

    }
}
