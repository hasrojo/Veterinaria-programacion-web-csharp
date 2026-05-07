using System.ComponentModel.DataAnnotations;

namespace VeterinariaTeChineoTuLomito.Models
{
    ///
    ///clase que representa una mascota atendida en la veterinaria
    ///
    public class Mascota
    {
        ///Identificador de la mascota //  autoincremental y único
        [Key]
        [Display(Name = "ID de la mascota")]
        public int IdMascota { get; set; }

        ///cédula del dueño la mascota
        [Display(Name = "Cédula del dueño")]
        public int CedulaDueno { get; set; }

        ///especie de la mascota (caballo, perro, gato, pez, cabra, conejo, vaca, cerdo, roedor, serpiente, otro)
        public string Especie { get; set; }

        ///raza de la mascota
        public string Raza { get; set; }

        ///edad de la mascota
        public int Edad { get; set; }

        ///color principal de la mascota
        public string Color { get; set; }

        ///nombre de la mascota
        [Display(Name = "Nombre de la mascota")]
        public string NombreMascota { get; set; } //guarda el nombre que identifica la mascota

        ///última fecha de atención registrada, se usa "?" para indicar que puede ser nulo
        [Display(Name = "Última fecha de atención")]
        public DateTime? UltimaFechaAtencion { get; set; }

        ///teléfono del dueño de la mascota // AHORA se obtiene del objeto cliente asociado base de datos
        //[Display(Name = "Teléfono del dueño")]
        //public string TelefonoDueno { get; set; }

        ///correo electrónico del dueño de la mascota // AHORA se obtiene del objeto cliente asociado base de datos
        //[Display(Name = "Email del dueño")]
        //public string EmailDueno { get; set; }
    }
}
