using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using VeterinariaTeChineoTuLomito.Models;
using VeterinariaTeChineoTuLomito.Servicios;

namespace VeterinariaTeChineoTuLomito.Controllers
{
    public class ProcedimientosController : Controller
    {
        //servicio para hablar con el api de procedimientos
        private readonly IServicioBase<Procedimiento> _servicio;

        //servicio para validar si existe el cliente (dueño)
        private readonly IServicioBase<Cliente> _servicioCliente; // //para buscar por cédula

        // constructor que recibe el servicio por inyección
        public ProcedimientosController(IServicioBase<Procedimiento> servicio,
                                  IServicioBase<Cliente> servicioCliente)
        {
            _servicio = servicio;                 //servicio de procedimientos
            _servicioCliente = servicioCliente;   //servicio de clientes para validar cédula
        }

        // GET: Procedimientos/Index   muestra la lista desde el api
        public async Task<ActionResult> Index()
        {
            //obtiene todos los procedimientos (el API devuelve Precio = total con IVA)
            var lista = await _servicio.Get();
            return View(lista);
        }

        // GET: Procedimientos/Details/5  -uestra detalles desde el api
        public async Task<ActionResult> Details(int id)
        {
            //busca por id; si no existe vuelve al listado
            var proc = await _servicio.Buscar(id);
            if (proc == null) return RedirectToAction(nameof(Index));
            return View(proc);
        }

        // GET: Procedimientos/Create   abre creación
        public async Task<ActionResult> Create()
        {
            //trae todos los procedimientos desde el api
            var lista = await _servicio.Get();

            //si hay registros, toma el id mayor + 1, si no, empieza en 1
              var nuevoId = (lista.Count > 0 ? lista.Max(p => p.IdProcedimiento) + 1 : 1);

            //crea el modelo con ese id
            var modelo = new Procedimiento
            {
               IdProcedimiento = nuevoId,
                FechaProgramada = DateTime.Today //carga la fecha actual para el input date
            };

            //envía el modelo a la vista
            return View(modelo);
        }


        // POST: Procedimientos/Create   guarda y vuelve al index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Procedimiento procedimiento)
        {
            // La vista envía "Precio" como BASE sin IVA (readonly).
            //El API (ProcedimientosData) convierte esa base a TOTAL con IVA y lo guarda.
            if (!ModelState.IsValid) return View(procedimiento);

            //validar que la cédula exista en clientes
            var cliente = await _servicioCliente.Buscar(procedimiento.IdDueno);
            if (cliente == null)
            {
                ModelState.AddModelError(nameof(Procedimiento.IdDueno), "no existe un cliente con esa cédula");
                ViewBag.Mensaje = "no existe un cliente con esa cédula. puedes crear el cliente ahora y luego regresar a registrar el procedimiento";
                return View(procedimiento);
            }

            try
            {
               // procedimiento.IdProcedimiento = 0; //ignora el id mostrado en la vista y deja que la base de datos genere el id real

                var ok = await _servicio.Guardar(procedimiento);
                if (!ok)
                {
                    //si el API responde 4xx/5xx, el servicio devuelve false
                    ModelState.AddModelError("", "No se pudo guardar el procedimiento (verifique Id único).");
                    return View(procedimiento);
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                //si hay excepción, permanecemos en Create con el modelo para no perder lo digitado
                ModelState.AddModelError("", "Ocurrió un error al guardar el procedimiento.");
                return View(procedimiento);
            }
        }

        // GET: Procedimientos/Edit/5   abre edición cargando del api
        public async Task<ActionResult> Edit(int id)
        {
            //carga el procedimiento actual desde el API
            var proc = await _servicio.Buscar(id);
            if (proc == null) return RedirectToAction(nameof(Index));

            //La vista Edit usa el "Tipo" seleccionado para rellenar "Incluye" y "Precio base".
            //Aunque el API guarda Precio como TOTAL con IVA, el script de la vista repone el base
            //desde el combo (data-precio) al cargar, manteniendo consistente la captura.
            return View(proc);
        }

        // POST: Procedimientos/Edit/5  guarda cambios y vuelve al index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Procedimiento procedimiento)
        {
            //validación: el id de la ruta debe coincidir con el id del modelo
            if (id != procedimiento.IdProcedimiento) return RedirectToAction(nameof(Index));
            if (!ModelState.IsValid) return View(procedimiento);

            try
            {
                // Igual que en Create:
                // Enviamos Precio como BASE sin IVA (la vista lo rellena según Tipo).
                // El API lo convertirá a TOTAL con IVA y actualizará.
                var ok = await _servicio.Editar(procedimiento);
                if (!ok)
                {
                    ModelState.AddModelError("", "No se pudo actualizar el procedimiento.");
                    return View(procedimiento);
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Ocurrió un error al actualizar el procedimiento.");
                return View(procedimiento);
            }
        }

        // GET: Procedimientos/Delete/5  confirmación
        public async Task<ActionResult> Delete(int id)
        {
            var proc = await _servicio.Buscar(id);
            if (proc == null) return RedirectToAction(nameof(Index));
            return View(proc);
        }

        // POST: Procedimientos/Delete/5  elimina y vuelve a index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, IFormCollection _)
        {
            try
            {
                var ok = await _servicio.Eliminar(id);
                if (!ok)
                {
                    var proc = await _servicio.Buscar(id);
                    ModelState.AddModelError("", "No se pudo eliminar el procedimiento.");
                    return View(proc ?? new Procedimiento { IdProcedimiento = id });
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                var proc = await _servicio.Buscar(id);
                ModelState.AddModelError("", "Ocurrió un error al eliminar el procedimiento.");
                return View(proc ?? new Procedimiento { IdProcedimiento = id });
            }
        }

        // GET: Procedimientos/Buscar  abre la página
        public ActionResult Buscar()
        {
            return View();
        }

        // POST: Procedimientos/BuscarPorCedula  busca todos los procedimientos del dueño
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> BuscarPorCedula(int idDueno)
        {

            //trae todos y filtra por cédula del dueño
            var todas = await _servicio.Get();
            var resultados = todas
                .Where(p => p.IdDueno == idDueno)
                .OrderBy(p => p.IdProcedimiento)
                .ToList();


            //si no hay resultados, muestra mensaje
            if (resultados.Count == 0)
            {
                ViewBag.Mensaje = "no existen procedimientos registrados para esa cédula de dueño";
                return View("Buscar"); 
            }

            //obtiene el cliente para mostrar sus datos
            var cliente = await _servicioCliente.Buscar(idDueno);
            ViewBag.Cliente = cliente;


            // envia lista a la vista vía ViewBag
            ViewBag.Resultados = resultados;

            //devuelve la MISMA vista de buscar
            return View("Buscar");
        }


        // POST: Procedimientos/Busca  busca por id y muestra resultado o mensaje
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Buscar(Procedimiento modelo)
        {
            //usa el id digitado en la vista
            var encontrado = await _servicio.Buscar(modelo.IdProcedimiento);

            if (encontrado == null)
            {
                ViewBag.Mensaje = "no existe un procedimiento con ese id";
                return View(); //sin modelo, muestra el mensaje
            }

            return View(encontrado); //devuelve la vista con el modelo encontrado

        }
        // GET: Procedimientos/ExisteCliente?cedula=123456789
        [HttpGet]
        public async Task<JsonResult> ExisteCliente(int cedula)
        {
            //busca el cliente en el api true si existe, false si no
            var cli = await _servicioCliente.Buscar(cedula);
            var nombre = cli == null ? "" : (cli.NombreCompleto ?? "");
            return Json(new { existe = (cli != null), nombre });
        }

    }
}
