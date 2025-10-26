using Microsoft.AspNetCore.Mvc;
using U3ProyectoAnimales.Models.ViewModels;
using U3ProyectoAnimales.Services;

namespace U3ProyectoAnimales.Controllers
{
    public class HomeController : Controller
    {
        private readonly ClasesServices clasesServices;
        private readonly EspeciesServices especiesServices;
        public HomeController(ClasesServices clasesServices, EspeciesServices especiesServices)
        {
            this.clasesServices = clasesServices;
            this.especiesServices = especiesServices;
        }
        public IActionResult Index()
        {
            IndexClasesViewModel vm = clasesServices.GetClases();
            return View(vm);
        }
        public IActionResult Clases(string? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            EspeciesViewModel vm = especiesServices.GetEspecies(id);
            return View(vm);
        }
        public IActionResult Detalles(string? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }
            var vm = especiesServices.GetEspecieByNombre(id);
            return View(vm);

        }
    }
}
