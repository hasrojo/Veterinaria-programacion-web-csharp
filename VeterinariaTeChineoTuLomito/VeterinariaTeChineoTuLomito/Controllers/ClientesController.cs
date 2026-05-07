using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using VeterinariaTeChineoTuLomito.Models;
using VeterinariaTeChineoTuLomito.Servicios;

namespace VeterinariaTeChineoTuLomito.Controllers
{
    public class ClientesController : Controller
    {
        ///servicio para hablar con el api de clientes
        private readonly IServicioBase<Cliente> _servicioCliente;

        ///constructor que recibe el servicio por inyección
        public ClientesController(IServicioBase<Cliente> servicioCliente)
        {
            _servicioCliente = servicioCliente;
        }

        // GET: Clientes/Index  muestra la lista de clientes desde el api
        public async Task<ActionResult> Index()
        {
            var laLista = await _servicioCliente.Get();
            return View(laLista);
        }

        // GET: Clientes/Details/5  muestra detalles de un cliente
        public async Task<ActionResult> Details(int id)
        {
            var cli = await _servicioCliente.Buscar(id);
            if (cli == null) return RedirectToAction(nameof(Index));
            return View(cli);
        }

        // GET: Clientes/Create  abre la página de creación
        public ActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create  guarda un nuevo cliente en el api y vuelve a index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Cliente cliente)
        {
            try
            {
                await _servicioCliente.Guardar(cliente);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(cliente);
            }
        }

        // GET: Clientes/Edit/5  abre la página de edición cargando el cliente desde el api
        public async Task<ActionResult> Edit(int id)
        {
            var cli = await _servicioCliente.Buscar(id);
            if (cli == null) return RedirectToAction(nameof(Index));
            return View(cli);
        }

        // POST: Clientes/Edit/5  guarda cambios en el api y vuelve a index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Cliente cliente)
        {
            if (id != cliente.Identificacion) return RedirectToAction(nameof(Index));
            try
            {
                await _servicioCliente.Editar(cliente);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(cliente);
            }
        }

        // GET: Clientes/Delete/5  abre confirmación de eliminación
        public async Task<ActionResult> Delete(int id)
        {
            var cli = await _servicioCliente.Buscar(id);
            if (cli == null) return RedirectToAction(nameof(Index));
            return View(cli);
        }

        // POST: Clientes/Delete/5  elimina en el api y vuelve a index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, IFormCollection _)
        {
            try
            {
                await _servicioCliente.Eliminar(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                //si falla, intenta recargar el cliente para volver a mostrar la vista
                var cli = await _servicioCliente.Buscar(id);
                return View(cli);
            }
        }

        // GET: Clientes/Buscar  abre la página de búsqueda
        public ActionResult Buscar()
        {
            return View();
        }

        // POST: Clientes/Buscar  busca por identificación y muestra resultado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Buscar(Cliente cliente)
        {
            var encontrado = await _servicioCliente.Buscar(cliente.Identificacion);

            if (encontrado == null)
            {
                ViewBag.Mensaje = "No existe un cliente con esa identificación.";
                return View(); //muestra el mensaje
            }

            return View(encontrado); //devuelve la vista con el modelo encontrado
        }
    }
}
