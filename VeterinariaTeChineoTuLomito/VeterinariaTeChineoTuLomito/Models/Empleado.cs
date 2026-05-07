using System.ComponentModel.DataAnnotations;

namespace VeterinariaTeChineoTuLomito.Models
{
    ///
    ///clase que representa un empleado de la veterinaria
    ///
    public class Empleado
    {
        ///cédula del empleado (identificador único)
        [Key]
        [Display(Name = "Cédula del empleado")]
        public int Cedula { get; set; }

        ///fecha de nacimiento del empleado
        [Display(Name = "Fecha de nacimiento")]
        public DateTime FechaNacimiento { get; set; }

        ///fecha en la que ingresó a la empresa
        [Display(Name = "Fecha de ingreso")]
        public DateTime FechaIngreso { get; set; }

        ///salario por día que recibe el empleado
        [Display(Name = "Salario por día")]
        public decimal SalarioDia { get; set; }

        ///fecha de retiro si ya no trabaja en la empresa, se usa "?" para indicar que puede ser nulo
        [Display(Name = "Fecha de retiro")]
        public DateTime? FechaRetiro { get; set; }

        ///tipo de empleado (veterinario, asistente, administrativo, mantenimiento, groomer)
        [Display(Name = "Tipo de empleado")]
        public string TipoEmpleado { get; set; }
    }
}
