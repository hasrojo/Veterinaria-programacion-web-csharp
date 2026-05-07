using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;            //para Task
using System.Collections.Generic;        //para List<>
using VeterinariaTeChineoTuLomito.Models;      //para Reporte
using VeterinariaTeChineoTuLomito.Servicios;   //para ServicioReporte


namespace VeterinariaTeChineoTuLomito.Controllers
{
    public class ReportesController : Controller

    {
        //servicio para hablar con el api de reportes
        private readonly ServicioReporte _servicioReporte;

        //constructor que inicializa el servicio
        public ReportesController()
        {
            _servicioReporte = new ServicioReporte(); //inicializa el servicio
        }

        // GET: ReportesController
        public async Task<ActionResult> Index()
        {
            //obtiene la lista desde el api
            var lista = await _servicioReporte.GetVacunasProximas(); //busca en la lista

            //si no hay datos muestra mensaje y devuelve lista vacía
            if (lista == null || lista.Count == 0)
            {
                ViewBag.Mensaje = "no hay vacunas programadas para la próxima semana";
                return View(new List<Reporte>()); //envía una lista vacía
            }

            //devuelve la lista con datos
            return View(lista);
        }


        // GET: ReportesController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ReportesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ReportesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ReportesController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ReportesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ReportesController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ReportesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
