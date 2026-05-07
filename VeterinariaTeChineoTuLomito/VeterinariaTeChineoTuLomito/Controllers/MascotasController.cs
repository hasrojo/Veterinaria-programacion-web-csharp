using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using VeterinariaTeChineoTuLomito.Models;
using VeterinariaTeChineoTuLomito.Servicios;

namespace VeterinariaTeChineoTuLomito.Controllers
{
    public class MascotasController : Controller
    {
        //servicio para hablar con el api de mascotas
        private readonly IServicioBase<Mascota> _servicioMascota;

        //servicio para hablar con el api de clientes
        private readonly IServicioBase<Cliente> _servicioCliente;


        //constructor que recibe el servicio por inyección
        public MascotasController(IServicioBase<Mascota> servicioMascota,
                                  IServicioBase<Cliente> servicioCliente)
        {
            _servicioMascota = servicioMascota;
            _servicioCliente = servicioCliente;
        }


        // GET: Mascotas/Index  muestra la lista desde el api
        public async Task<ActionResult> Index()
        {
            //trae todas las mascotas
            var laLista = await _servicioMascota.Get();

            //armama un diccionario de dueños (cliente) por cédula
            //clave = CedulaDueno, valor = Cliente
            var clientesPorCedula = new Dictionary<int, Cliente>();

            foreach (var m in laLista)
            {
                //si ya pedimos este dueño, no lo volvemos a pedir
                if (!clientesPorCedula.ContainsKey(m.CedulaDueno))
                {
                    var cli = await _servicioCliente.Buscar(m.CedulaDueno);
                    if (cli != null)
                    {
                        clientesPorCedula[m.CedulaDueno] = cli;
                    }
                }
            }

            //envia el diccionario a la vista para poder mostrar nombre/teléfono del dueño
            ViewBag.ClientesPorCedula = clientesPorCedula;

            ///devuelve la lista de mascotas
            return View(laLista);
        }


        // GET: Mascotas/Details/5  muestra detalles de una mascota
        public async Task<ActionResult> Details(int id)
        {
            var mascota = await _servicioMascota.Buscar(id);
            if (mascota == null) return RedirectToAction(nameof(Index));

            //busca el cliente dueño de la mascota
            var cliente = await _servicioCliente.Buscar(mascota.CedulaDueno);

            //guarda el cliente para mostrar sus datos en la vista
            ViewBag.Cliente = cliente;

            return View(mascota);
        }


        // GET: Mascotas/Cliente?cedula=114070263
        //devuelve datos mínimos del cliente en JSON para autollenar en Create
        [HttpGet]
        public async Task<IActionResult> Cliente(int cedula)
        {
            //busca el cliente en el API por cédula
            var cli = await _servicioCliente.Buscar(cedula);

            // si no existe, 404 la vista manejará este caso
            if (cli == null) return NotFound();

            // devolvemos solo lo que necesitamos para autollenar
            return Json(new
            {
                nombre = cli.NombreCompleto,
                telefono = cli.Telefono,
                preferencia = cli.PreferenciaContacto
            });
        }

        // GET: Mascotas/Create  abre la página de creación
        [HttpGet]
        public ActionResult Create()
        {
            //devuelve la vista vacía
            return View();
        }


        // POST: Mascotas/Create  guarda y vuelve a index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Mascota mascota)
        {
            try
            {
                //busca el cliente dueño por la cédula digitada
                var cliente = await _servicioCliente.Buscar(mascota.CedulaDueno);

                //si no existe el cliente, mostramos aviso y dejamos el formulario en pantalla
                if (cliente == null)
                {
                    //agrega error de validación para que aparezca en el summary
                    ModelState.AddModelError(nameof(Mascota.CedulaDueno),
                        "no existe un cliente con esa cédula");

                    // mensaje para la alerta en la vista
                    ViewBag.Mensaje = "no existe un cliente con esa cédula. puedes crear el cliente ahora y luego regresar a registrar la mascota";

                    // devolvemos el modelo para que no se pierda lo digitado
                    return View(mascota);
                }

                //si existe el cliente, sigue el flujo normal
                ViewBag.Cliente = cliente;

                //guarda la mascota normalmente
                await _servicioMascota.Guardar(mascota);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                //si ocurre error vuelve a mostrar el formulario con el modelo
                return View(mascota);
            }
        }


        // GET: Mascotas/Edit/5  abre edición cargando del api
        public async Task<ActionResult> Edit(int id)
        {
            var mascota = await _servicioMascota.Buscar(id);
            if (mascota == null) return RedirectToAction(nameof(Index));

            //busca el cliente dueño para mostrar sus datos en la vista (solo lectura)
            var cliente = await _servicioCliente.Buscar(mascota.CedulaDueno);
            ViewBag.Cliente = cliente;

            return View(mascota);
        }



        // POST: Mascotas/Edit/5  guarda cambios y vuelve a index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Mascota mascota)
        {
            //Valida que el id de la URL coincide con el del formulario
            if (id != mascota.IdMascota)
            {
                ModelState.AddModelError(nameof(Mascota.IdMascota), "El ID de la URL no coincide con el del formulario.");
                //Recarga datos del dueño para que la vista no pierda esos campos de solo lectura
                ViewBag.Cliente = await _servicioCliente.Buscar(mascota.CedulaDueno);
                return View(mascota);
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Cliente = await _servicioCliente.Buscar(mascota.CedulaDueno);
                return View(mascota);
            }

            try
            {
                var ok = await _servicioMascota.Editar(mascota); // PUT api/Mascotas/{IdMascota}
                if (!ok)
                {
                    ModelState.AddModelError("", "No se pudieron guardar los cambios (el API devolvió error).");
                    ViewBag.Cliente = await _servicioCliente.Buscar(mascota.CedulaDueno);
                    return View(mascota);
                }

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewBag.Cliente = await _servicioCliente.Buscar(mascota.CedulaDueno);
                return View(mascota);
            }

        }


        // GET: Mascotas/Delete/5  confirmación de eliminación
        public async Task<ActionResult> Delete(int id)
        {
            var mascota = await _servicioMascota.Buscar(id);
            if (mascota == null) return RedirectToAction(nameof(Index));

            //busca el cliente dueño para mostrar sus datos al confirmar
            var cliente = await _servicioCliente.Buscar(mascota.CedulaDueno);
            ViewBag.Cliente = cliente;

            return View(mascota);
        }


        // POST: Mascotas/Delete/5  elimina y vuelve a index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, IFormCollection _)
        {
            try
            {
                await _servicioMascota.Eliminar(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                var mascota = await _servicioMascota.Buscar(id);
                return View(mascota);
            }
        }

        // GET: Mascotas/Buscar  abre la página de búsqueda
        public ActionResult Buscar()
        {
            return View();
        }

        // POST: Mascotas/Buscar  busca por cédula del dueño (devuelve TODAS las mascotas del dueño)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Buscar(Mascota entrada)
        {
            //Trae todas y filtra por cédula del dueño
            var todas = await _servicioMascota.Get();
            var resultados = todas
                .Where(m => m.CedulaDueno == entrada.CedulaDueno)
                .OrderBy(m => m.IdMascota)
                .ToList();

            //Si no hay resultados, mostramos mensaje
            if (resultados.Count == 0)
            {
                ViewBag.Mensaje = "no existen mascotas registradas para esa cédula de dueño";
                return View(); // sin modelo
            }

            //Obtenemos el cliente para mostrar sus datos (una sola vez)
            var cliente = await _servicioCliente.Buscar(entrada.CedulaDueno);
            ViewBag.Cliente = cliente;

            //nvia la lista a la vista vía ViewBag (para no cambiar el model fuertemente tipado)
            ViewBag.Resultados = resultados;

            //devolvemos la vista sin modelo (la vista detectará ViewBag.Resultados)
            return View();
        }

        ///
        /// POST: Mascotas/BuscarPorId  busca por id de mascota
        ///
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> BuscarPorId(int idMascota)
        {
            //buscamos la mascota por su id
            var encontrada = await _servicioMascota.Buscar(idMascota);

            //si no hay mascota, avisamos y devolvemos la misma vista de buscar
            if (encontrada == null)
            {
                ViewBag.Mensaje = "no existe una mascota con ese id";
                return View("Buscar"); // reutilizamos la misma vista
            }

            //busca el cliente dueño de la mascota encontrada
            var cliente = await _servicioCliente.Buscar(encontrada.CedulaDueno);

            //guarda el cliente para mostrar sus datos en la vista (solo lectura)
            ViewBag.Cliente = cliente;

            // devolvemos la misma vista de buscar con el resultado
            return View("Buscar", encontrada);
        }

        // GET: Mascotas/ListaPorDueno?cedula=114070263
        // devuelve id y nombre de las mascotas de ese dueño en formato json
        [HttpGet]
        public async Task<IActionResult> ListaPorDueno(int cedula)
        {
            var todas = await _servicioMascota.Get(); //trae todas las mascotas del api
            var lista = todas
                .Where(m => m.CedulaDueno == cedula) //filtra por cedula del dueño
                .Select(m => new
                {
                    id = m.IdMascota,                 //id de la mascota
                    nombre = m.NombreMascota ?? ""    //nombre de la mascota
                })
                .ToList();

            if (lista.Count == 0) return NotFound(); //si no hay, 404
            return Json(lista);                      //devuelve json
        }
    }
}
