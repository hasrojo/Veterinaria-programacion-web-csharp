using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using VeterinariaTeChineoTuLomito.Models;
using VeterinariaTeChineoTuLomito.Servicios;

namespace VeterinariaTeChineoTuLomito.Controllers
{
    public class EmpleadosController : Controller
    {
        ///servicio para hablar con el api de empleados
        private readonly IServicioBase<Empleado> _servicioEmpleado;

        ///constructor que recibe el servicio por inyección
        public EmpleadosController(IServicioBase<Empleado> servicioEmpleado)
        {
            _servicioEmpleado = servicioEmpleado;
        }

        // GET: Empleados/Index  muestra la lista desde el api
        public async Task<ActionResult> Index()
        {
            var laLista = await _servicioEmpleado.Get();
            return View(laLista);
        }

        // GET: Empleados/Details/5  muestra detalles
        public async Task<ActionResult> Details(int id)
        {
            var emp = await _servicioEmpleado.Buscar(id);
            if (emp == null) return RedirectToAction(nameof(Index));
            return View(emp);
        }

        // GET: Empleados/Create  abre creación
        public ActionResult Create()
        {
            return View();
        }

        // POST: Empleados/Create  guarda y vuelve a index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Empleado empleado)
        {
            try
            {
                await _servicioEmpleado.Guardar(empleado);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(empleado);
            }
        }

        // GET: Empleados/Edit/5  abre edición cargando del api
        public async Task<ActionResult> Edit(int id)
        {
            var emp = await _servicioEmpleado.Buscar(id);
            if (emp == null) return RedirectToAction(nameof(Index));
            return View(emp);
        }

        // POST: Empleados/Edit/5  guarda cambios y vuelve a index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Empleado empleado)
        {
            if (id != empleado.Cedula) return RedirectToAction(nameof(Index));
            try
            {
                await _servicioEmpleado.Editar(empleado);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(empleado);
            }
        }

        // GET: Empleados/Delete/5  confirmación de eliminación
        public async Task<ActionResult> Delete(int id)
        {
            var emp = await _servicioEmpleado.Buscar(id);
            if (emp == null) return RedirectToAction(nameof(Index));
            return View(emp);
        }

        // POST: Empleados/Delete/5  elimina y vuelve a index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, IFormCollection _)
        {
            try
            {
                await _servicioEmpleado.Eliminar(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                var emp = await _servicioEmpleado.Buscar(id);
                return View(emp);
            }
        }

        // GET: Empleados/Buscar  abre la página
        public ActionResult Buscar()
        {
            return View();
        }

        // POST: Empleados/Buscar  busca por cédula y muestra resultado o mensaje
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Buscar(Empleado empleado)
        {
            var encontrado = await _servicioEmpleado.Buscar(empleado.Cedula);

            if (encontrado == null)
            {
                ViewBag.Mensaje = "No existe un empleado con esa cédula.";
                return View(); //sin modelo, muestra el mensaje
            }

            return View(encontrado); //devuelve la vista con el modelo
        }
    }
}
