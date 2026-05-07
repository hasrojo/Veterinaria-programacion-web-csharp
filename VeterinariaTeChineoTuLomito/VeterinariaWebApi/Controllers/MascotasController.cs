using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaWebApi.BaseDatos;           // para usar DBContexto
using VeterinariaTeChineoTuLomito.Models;    // para usar la clase Mascota


namespace VeterinariaWebApi.Controllers
{
    //controlador web api para mascotas
    [ApiController]
    [Route("api/[controller]")] // api/Mascotas
    public class MascotasController : ControllerBase
    {
     
        //contexto de base de datos inyectado mediante entity framework
      
        private readonly DBContexto _contexto;

      
        //constructor que recibe el contexto de base de datos
     
        public MascotasController(DBContexto contexto)
        {
            _contexto = contexto;
        }
    
        //obtiene la lista completa de mascotas desde la base de datos
      
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Mascota>>> GetTodos()
        {
            var lista = await _contexto.Mascotas.ToListAsync();
            return Ok(lista);
        }
     
        //obtiene todas las mascotas asociadas a la cédula de un dueño
     
        [HttpGet("dueno/{cedulaDueno:int}")]
        public async Task<ActionResult<IEnumerable<Mascota>>> GetPorDueno(int cedulaDueno)
        {

            //se llama CedulaDueno igual que en la tabla de sql
            var lista = await _contexto.Mascotas
                                       .Where(m => m.CedulaDueno == cedulaDueno)
                                       .ToListAsync();

            if (lista == null || lista.Count == 0)
            {
                return NotFound();
            }

            return Ok(lista);
        }


        //obtiene una mascota por su id
      
        [HttpGet("{idMascota:int}")]
        public async Task<ActionResult<Mascota>> GetUno(int idMascota)
        {
            var m = await _contexto.Mascotas
                                   .FirstOrDefaultAsync(x => x.IdMascota == idMascota);

            if (m == null) return NotFound();

            return Ok(m);
        }

       
        //crea una nueva mascota en la base de datos
        
        [HttpPost]
        public async Task<ActionResult> Crear([FromBody] Mascota nueva)
        {
            if (nueva == null) return BadRequest();

            //aquí no se valida id duplicado porque IdMascota es identity en la base
            _contexto.Mascotas.Add(nueva);
            await _contexto.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUno),
                                   new { idMascota = nueva.IdMascota },
                                   nueva);
        }
 
        //actualiza los datos de una mascota existente
       
        [HttpPut("{idMascota:int}")]
        public async Task<ActionResult> Editar(int idMascota, [FromBody] Mascota datos)
        {
            if (datos == null || datos.IdMascota != idMascota)
            {
                return BadRequest();
            }

            var existente = await _contexto.Mascotas
                                           .FirstOrDefaultAsync(m => m.IdMascota == idMascota);

            if (existente == null)
            {
                return NotFound();
            }

            //copia todos los valores del objeto datos sobre la entidad existente
            _contexto.Entry(existente).CurrentValues.SetValues(datos);

            await _contexto.SaveChangesAsync();

            return NoContent(); 
        }

        //elimina una mascota por id
       
        [HttpDelete("{idMascota:int}")]
        public async Task<ActionResult> Borrar(int idMascota)
        {
            var mascota = await _contexto.Mascotas
                                         .FirstOrDefaultAsync(m => m.IdMascota == idMascota);

            if (mascota == null)
            {
                return NotFound();
            }

            _contexto.Mascotas.Remove(mascota);
            await _contexto.SaveChangesAsync();

            return NoContent(); 
        }

    }
}
