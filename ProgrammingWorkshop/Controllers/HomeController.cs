using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProgrammingWorkshop.Models;

namespace ProgrammingWorkshop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ViewResult RegForm()
        {
            return View();
        }

        [HttpPost]
        public ViewResult RegForm(DatoFormulario datoFormulario)
        {
            if (ModelState.IsValid)
            {
                Almacenamiento.AgregarDatoFomulario(datoFormulario);
                return View("Gracias", datoFormulario);
            }
            else
            {
                return View();
            }
        }
        public ViewResult ListaDeRegistrados()
        {
            return View(Almacenamiento.DatosFormulario.Where(d => d.Age >= 13));
        }
    }
}
