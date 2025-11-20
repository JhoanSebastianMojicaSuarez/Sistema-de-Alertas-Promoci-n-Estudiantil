using System.ComponentModel.DataAnnotations;

namespace AppUdies.Models
{
    public class EstadoSnies
    {
        [Key]
        public int Id { get; set; }

        public string Nombre { get; set; }


        public List<Estudiante> Estudiante { get; set; }
    }
}
