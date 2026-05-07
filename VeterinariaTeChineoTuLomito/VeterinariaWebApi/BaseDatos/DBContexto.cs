using Microsoft.EntityFrameworkCore;
using VeterinariaTeChineoTuLomito.Models;


namespace VeterinariaWebApi.BaseDatos
{
    //La clase responsable de la conexión a la base de datos
    public class DBContexto : DbContext
    {
        public DBContexto(DbContextOptions<DBContexto> opciones) : base(opciones)
        {
            
        }

        // Mapeo de tablas clases del modelo
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Mascota> Mascotas { get; set; }
        public DbSet<Procedimiento> Procedimientos { get; set; }

    }
}
