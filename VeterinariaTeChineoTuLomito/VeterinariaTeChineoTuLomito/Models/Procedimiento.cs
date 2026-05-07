using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaTeChineoTuLomito.Models
{
    ///
    ///clase que representa un procedimiento realizado a una mascota
    ///
    public class Procedimiento
    {
        ///identificador del procedimiento
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Id del procedimiento")]
        public int IdProcedimiento { get; set; }

        ///cédula del dueño de la mascota
        [Display(Name = "Id del dueño")]
        public int IdDueno { get; set; }

        ///nombre de la mascota atendida
        [Display(Name = "Nombre de la mascota")]
        public string NombreMascota { get; set; }

        ///tipo de procedimiento/consulta
        public string Tipo { get; set; }

        ///detalle de lo que incluye el procedimiento
        public string Incluye { get; set; }

        ///precio base del procedimiento
        public decimal Precio { get; set; }

        ///estado del procedimiento (en proceso, facturado, agendado)
        public string Estado { get; set; }

        ///fecha programada de la cita
        [Display(Name = "Fecha de cita")]
        public DateTime FechaProgramada { get; set; }

    }
}
