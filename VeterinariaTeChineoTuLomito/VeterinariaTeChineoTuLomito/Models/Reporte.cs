using System;

namespace VeterinariaTeChineoTuLomito.Models
{
    public class Reporte
    {
        //guarda el cliente asociado al reporte
        public Cliente Cliente { get; set; }

        //guarda la mascota asociada al reporte
        public Mascota Mascota { get; set; }

        //guarda el procedimiento asociado al reporte
        public Procedimiento Procedimiento { get; set; }

        //guarda la fecha programada de vacunación o procedimiento
        public DateTime FechaVacunacion { get; set; }
    }
}
