using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaWebApi.BaseDatos;
using VeterinariaTeChineoTuLomito.Models;


namespace VeterinariaWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProcedimientosController : ControllerBase
    {

        private readonly DBContexto _contexto;

        public ProcedimientosController(DBContexto contexto)
        {
            _contexto = contexto;
        }


        //GET: api/Procedimientos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Procedimiento>>> GetAll()
        {
            var lista = await _contexto.Procedimientos.ToListAsync();
            return Ok(lista);
        }


        //GET: api/Procedimientos/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Procedimiento>> GetById(int id)
        {
            var proc = await _contexto.Procedimientos.FindAsync(id);
            if (proc == null) return NotFound();
            return Ok(proc);
        }


        //GET: api/Procedimientos/por-dueno/114070263
        [HttpGet("por-dueno/{idDueno:int}")]
        public async Task<ActionResult<IEnumerable<Procedimiento>>> GetByDueno(int idDueno)
        {
            var lista = await _contexto.Procedimientos
                                       .Where(p => p.IdDueno == idDueno)
                                       .ToListAsync();
            return Ok(lista);
        }

        //POST: api/Procedimientos
        [HttpPost]
        public async Task<ActionResult<Procedimiento>> Post([FromBody] Procedimiento nuevo)
        {
            if (nuevo == null) return BadRequest();

            _contexto.Procedimientos.Add(nuevo);
            await _contexto.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = nuevo.IdProcedimiento }, nuevo);
        }

        //PUT: api/Procedimientos/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] Procedimiento datos)
        {
            if (id != datos.IdProcedimiento)
                return BadRequest("El id del path y del body no coinciden.");

            var existente = await _contexto.Procedimientos.FindAsync(id);
            if (existente == null) return NotFound();

            existente.IdDueno = datos.IdDueno;
            existente.NombreMascota = datos.NombreMascota;
            existente.Tipo = datos.Tipo;
            existente.Incluye = datos.Incluye;
            existente.Precio = datos.Precio;
            existente.Estado = datos.Estado;
            existente.FechaProgramada = datos.FechaProgramada;

            await _contexto.SaveChangesAsync();
            return NoContent();
        }

        //DELETE: api/Procedimientos/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var proc = await _contexto.Procedimientos.FindAsync(id);
            if (proc == null) return NotFound();

            _contexto.Procedimientos.Remove(proc);
            await _contexto.SaveChangesAsync();
            return NoContent();
        }

        //GET: api/Procedimientos/siguiente-id
        //devuelve el siguiente id de procedimiento basado en la tabla
        [HttpGet("siguiente-id")]
        public async Task<ActionResult<int>> GetSiguienteId()
        {
            //si no hay procedimientos registrados devuelve 1
            var hayRegistros = await _contexto.Procedimientos.AnyAsync();
            if (!hayRegistros)
            {
                return Ok(1);
            }

            //si hay registros toma el id mayor y le suma 1
            var maxId = await _contexto.Procedimientos
                                       .MaxAsync(p => p.IdProcedimiento);

            return Ok(maxId + 1);
        }

    }
}
