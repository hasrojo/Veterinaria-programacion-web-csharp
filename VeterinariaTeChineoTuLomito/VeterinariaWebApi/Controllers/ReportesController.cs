using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaWebApi.BaseDatos;
using VeterinariaTeChineoTuLomito.Models;


namespace VeterinariaWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportesController : ControllerBase
    {

        private readonly DBContexto _contexto;

        public ReportesController(DBContexto contexto)
        {
            _contexto = contexto;
        }

        // GET: api/<ReportesController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<ReportesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ReportesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ReportesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ReportesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }

        // obtiene las vacunas programadas para la próxima semana
        [HttpGet("VacunasProximas")]
        public async Task<ActionResult<IEnumerable<Reporte>>> GetVacunasProximas()
        {
            // hoy
            var hoy = DateTime.Today;

            // lunes de la próxima semana
            var proximoLunes = hoy.AddDays(7 - (int)hoy.DayOfWeek + 1);
            // si hoy es domingo, DayOfWeek = 0 → ajustamos
            if (hoy.DayOfWeek == DayOfWeek.Sunday)
                proximoLunes = hoy.AddDays(1);

            // viernes de la próxima semana (lunes + 4)
            var proximoViernes = proximoLunes.AddDays(4);

            var query = from p in _contexto.Procedimientos
                        where
                            // regla 1: tipo vacunación
                            (p.Tipo == "Vacunación" || p.Tipo.Contains("Vacuna")) &&
                            // regla 2: estado agendado
                            p.Estado == "Agendado" &&
                            // regla 3: fecha dentro del rango lunes-viernes próxima semana
                            p.FechaProgramada >= proximoLunes &&
                            p.FechaProgramada <= proximoViernes
                        join m in _contexto.Mascotas
                            on new { IdDueno = p.IdDueno, p.NombreMascota }
                            equals new { IdDueno = m.CedulaDueno, m.NombreMascota }
                        join c in _contexto.Clientes
                            on p.IdDueno equals c.Identificacion
                        select new Reporte
                        {
                            Cliente = c,
                            Mascota = m,
                            Procedimiento = p,
                            FechaVacunacion = p.FechaProgramada
                        };

            var lista = await query.ToListAsync();

            if (!lista.Any())
                return NoContent();

            return Ok(lista);
        }


    }
}
