using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppUdies.Models
{
    public class Rendimiento
    {
        [Key]
        public int Id { get; set; }

        public int Fallas { get; set; }
        
        
        //relaciones
        public int MateriaId { get; set; }
        [ForeignKey("MateriaId")]
        public Materia Materia { get; set; }


        public int EstudianteId {  get; set; }
        [ForeignKey("EstudianteId")]
        public Estudiante Estudiante { get; set; }

        [Display(Name = "Ajuste Razonable")]
        public bool AjusteRazonable {  get; set; }

        [StringLength(100, ErrorMessage = "El apellido no puede tener un largo mayor a 50.")]
        [Display(Name = "Descripcion de Ajuste Razonable")]
        public string? DescripcionAjusteRazonable { get; set; }



        //operaciones extra

        public string ObtenerSemaforo()
        {
            if (Materia != null)
            {
                // Definimos los umbrales como proporciones del total de clases
                double porcentajeRojo = 0.3;      // % de las clases → Rojo
                double porcentajeAmarillo = 0.2;  // % de las clases → Amarillo

                int umbralRojo = (int)Math.Ceiling(Materia.IntensidadHoraria * porcentajeRojo);
                int umbralAmarillo = (int)Math.Ceiling(Materia.IntensidadHoraria * porcentajeAmarillo);

                if (Fallas >= umbralRojo)
                    return "Rojo";
                else if (Fallas >= umbralAmarillo)
                    return "Amarillo";
                else
                    return "Verde";
            }
            return "Desconocido";
        }


    }
}
