using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaWebApi.BaseDatos;           // para usar DBContexto
using VeterinariaTeChineoTuLomito.Models;    // para usar Cliente y Mascota


namespace VeterinariaWebApi.Controllers
{
    //controlador web api para clientes
    [ApiController]
    [Route("api/[controller]")] // api/Clientes
    public class ClientesController : ControllerBase
    {
      
        //contexto de base de datos inyectado mediante entity framework
        
        private readonly DBContexto _contexto;

        
        //constructor que recibe el contexto de base de datos
        
        public ClientesController(DBContexto contexto)
        {
            _contexto = contexto;
        }

        
        //obtiene la lista completa de clientes desde la base de datos
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetTodos()
        {
            var lista = await _contexto.Clientes.ToListAsync();
            return Ok(lista);
        }


        //obtiene todas las mascotas de un dueño a partir de la cédula
   
       
        [HttpGet("dueno/{cedulaDueno:int}")]
        public async Task<ActionResult<IEnumerable<Mascota>>> GetPorDueno(int cedulaDueno)
        {
            var lista = await _contexto.Mascotas
                                       .Where(m => m.CedulaDueno == cedulaDueno)
                                       .ToListAsync();

            if (lista == null || lista.Count == 0)
            {
                return NotFound();
            }

            return Ok(lista);
        }

       
        //obtiene un cliente por su identificación
        
        [HttpGet("{identificacion:int}")]
        public async Task<ActionResult<Cliente>> GetUno(int identificacion)
        {
            var cli = await _contexto.Clientes
                                     .FirstOrDefaultAsync(c => c.Identificacion == identificacion);

            if (cli == null) return NotFound();

            return Ok(cli);
        }
       
        //crea un nuevo cliente en la base de datos
        
        [HttpPost]
        public async Task<ActionResult> Crear([FromBody] Cliente nuevo)
        {
            if (nuevo == null) return BadRequest();

            //verifica si ya existe un cliente con la misma identificación
            var existe = await _contexto.Clientes
                                        .AnyAsync(c => c.Identificacion == nuevo.Identificacion);
            if (existe)
            {
                return Conflict("ya existe un cliente con esa identificación");
            }

            _contexto.Clientes.Add(nuevo);
            await _contexto.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUno),
                                   new { identificacion = nuevo.Identificacion },
                                   nuevo);
        }

   
        //actualiza los datos de un cliente existente
        
        [HttpPut("{identificacion:int}")]
        public async Task<ActionResult> Editar(int identificacion, [FromBody] Cliente datos)
        {
            if (datos == null || datos.Identificacion != identificacion)
            {
                return BadRequest();
            }

            var existente = await _contexto.Clientes
                                           .FirstOrDefaultAsync(c => c.Identificacion == identificacion);

            if (existente == null)
            {
                return NotFound();
            }

            //copia todos los valores del objeto datos sobre la entidad existente
            _contexto.Entry(existente).CurrentValues.SetValues(datos);

            await _contexto.SaveChangesAsync();

            return NoContent(); 
        }


        
        //elimina un cliente por identificación
        
        [HttpDelete("{identificacion:int}")]
        public async Task<ActionResult> Borrar(int identificacion)
        {
            var cliente = await _contexto.Clientes
                                         .FirstOrDefaultAsync(c => c.Identificacion == identificacion);

            if (cliente == null)
            {
                return NotFound();
            }

            _contexto.Clientes.Remove(cliente);
            await _contexto.SaveChangesAsync();

            return NoContent(); 
        }

    }
}
