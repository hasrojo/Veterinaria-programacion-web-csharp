// Universidad Estatal a Distancia UNED, tercer cuatrimestre del 2025
// Curso: Fundamentos de programación web (03075)
// Proyecto: Proyecto #3 – Veterinaria te chineo tu lomito: Este proyecto de programación es una aplicación web desarrollado con MVC y programación orientada a objetos, además de consumir un API RESTful para la gestión de datos y los datos se guardan en la base de datos.
// Este sistema permite la inserción y gestión de datos para una veterinaria, los cuales incluyen: cliente, empleado, mascota y sus procedimientos, rutinas; dando unos listados de dicha información tales como el precio entre otros.
// Está estructurada de tal forma que se pueda ordenar su código en, Models; donde vienen los objetos y sus atributos, Controllers donde viene la programación de la lógica de control, y en Views donde encontramos todas las páginas de las interfaces visuales. y tiene su respectiva Api RESTful para la gestión directa de la base de datos.
// Estudiante: Héctor Andrés Arrieta Sancho, ced: 114070263
// Fecha: 16 noviembre 2025. Tercer cuatrimestre


using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VeterinariaTeChineoTuLomito.Models;

namespace VeterinariaTeChineoTuLomito.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

/*
Referencias Bibliográficas
Charpenter Gonzalez, L. F. (5 de noviembre de 2024). Youtube. Obtenido de AprendeU: https://www.youtube.com/watch?v=b_eFSbMSCMQ
Charpenter Gonzalez, L. F. (5 de noviembre de 2024). Youtube. Obtenido de AprendeU: https://www.youtube.com/watch?v=de9B5ispdB4&t=3s
Charpenter Gonzalez, L. F. (9 de noviembre de 2024). Youtube. Obtenido de AprendeU: https://www.youtube.com/watch?v=zVeyVveGNpk&t=4s
Deitel, H. M., & Deitel, P. J. (2007). Cómo programar en C#. México: Pearson.
Méndez Jimnénez, D. (10 de noviembre de 2025). Youtube. Obtenido de AprendeU: https://www.youtube.com/watch?v=bhHjANAmVaM
midulive. (14 de agosto de 2023). youtube. Obtenido de https://www.youtube.com/watch?v=ev3Yxva4wI4
*/


