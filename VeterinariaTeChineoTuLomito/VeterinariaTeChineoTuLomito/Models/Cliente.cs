using System.ComponentModel.DataAnnotations;

namespace VeterinariaTeChineoTuLomito.Models
{
    ///
    ///clase que representa un cliente de la veterinaria
    ///
    public class Cliente
    {
        ///identificación del cliente
        [Key]
        [Display(Name = "Cédula del cliente")]
        public int Identificacion { get; set; }

        ///nombre completo del cliente
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; }

        ///provincia del cliente
        public string Provincia { get; set; }

        ///cantón del cliente
        [Display(Name = "Cantón")]
        public string Canton { get; set; }

        ///distrito del cliente
        public string Distrito { get; set; }

        ///dirección exacta del cliente
        [Display(Name = "Dirección exacta")]
        public string DireccionExacta { get; set; }

        ///teléfono del cliente
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }

        ///preferencia de contacto (llamada o whatsapp)
        [Display(Name = "Preferencia de como contactar")]
        public string PreferenciaContacto { get; set; }
    }
}
