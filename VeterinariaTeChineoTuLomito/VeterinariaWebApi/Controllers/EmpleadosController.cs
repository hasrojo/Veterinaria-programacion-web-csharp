using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaWebApi.BaseDatos;           // para usar DBContexto
using VeterinariaTeChineoTuLomito.Models;    // para usar la clase Empleado


namespace VeterinariaWebApi.Controllers
{
    //controlador web api para empleados
    [ApiController]
    [Route("api/[controller]")] //api/Empleados
    public class EmpleadosController : ControllerBase
    {
        
        //contexto de base de datos inyectado mediante entity framework
        
        private readonly DBContexto _contexto;

       
        //constructor que recibe el contexto de base de datos
       
        public EmpleadosController(DBContexto contexto)
        {
            _contexto = contexto;
        }
       
        //obtiene la lista completa de empleados desde la base de datos
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetTodos()
        {
            var lista = await _contexto.Empleados.ToListAsync();
            return Ok(lista);
        }
       
        //obtiene un empleado por su cédula
       
        [HttpGet("{cedula:int}")]
        public async Task<ActionResult<Empleado>> GetUno(int cedula)
        {
            var emp = await _contexto.Empleados
                                     .FirstOrDefaultAsync(e => e.Cedula == cedula);

            if (emp == null) return NotFound();

            return Ok(emp);
        }
      
        //crea un nuevo empleado en la base de datos
        
        [HttpPost]
        public async Task<ActionResult> Crear([FromBody] Empleado nuevo)
        {
            if (nuevo == null) return BadRequest();

            //verifica si ya existe un empleado con la misma cédula
            var existe = await _contexto.Empleados
                                        .AnyAsync(e => e.Cedula == nuevo.Cedula);
            if (existe)
            {
                return Conflict("ya existe un empleado con esa cédula");
            }

            _contexto.Empleados.Add(nuevo);
            await _contexto.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUno),
                                   new { cedula = nuevo.Cedula },
                                   nuevo);
        }
     
        //actualiza los datos de un empleado existente
       
        [HttpPut("{cedula:int}")]
        public async Task<ActionResult> Editar(int cedula, [FromBody] Empleado datos)
        {
            if (datos == null || datos.Cedula != cedula)
            {
                return BadRequest();
            }

            var existente = await _contexto.Empleados
                                           .FirstOrDefaultAsync(e => e.Cedula == cedula);

            if (existente == null)
            {
                return NotFound();
            }

            //copia todos los valores del objeto datos sobre la entidad existente
            _contexto.Entry(existente).CurrentValues.SetValues(datos);

            await _contexto.SaveChangesAsync();

            return NoContent(); 
        }
        
        //elimina un empleado por cédula
      
        [HttpDelete("{cedula:int}")]
        public async Task<ActionResult> Borrar(int cedula)
        {
            var empleado = await _contexto.Empleados
                                          .FirstOrDefaultAsync(e => e.Cedula == cedula);

            if (empleado == null)
            {
                return NotFound();
            }

            _contexto.Empleados.Remove(empleado);
            await _contexto.SaveChangesAsync();

            return NoContent(); 
        }

    }
}
