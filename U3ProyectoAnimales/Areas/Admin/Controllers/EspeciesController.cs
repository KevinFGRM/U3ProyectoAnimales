using Microsoft.AspNetCore.Mvc;
using U3ProyectoAnimales.Areas.Admin.Models;
using U3ProyectoAnimales.Services;

namespace U3ProyectoAnimales.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EspeciesController : Controller
    {
        private readonly EspeciesServices especiesServices;

        public EspeciesController(EspeciesServices especiesServices)
        {
            this.especiesServices = especiesServices;
        }
        public IActionResult Index()
        {
            var vm = especiesServices.GetEspeciesAdmin();
            return View(vm);
        }
        [HttpGet]
        public IActionResult Agregar()
        {
            var vm = especiesServices.GetClasesForAgregarEspecies();
            return View(vm);
        }

        [HttpPost]
        public IActionResult Agregar(AgregarEspecieAdminViewModel vm)
        {
            especiesServices.AgregarEspecie(vm);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Editar(int id)
        {
            var vm = especiesServices.GetEditarEspecie(id);
            return View(vm);
        }
        [HttpPost]
        public IActionResult Editar(EditarEspecieAdminViewModel vm)
        {
            especiesServices.EditarEspecie(vm);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            var vm = especiesServices.GetEliminarForEspecie(id);
            return View(vm);
        }
        [HttpPost]
        public IActionResult Eliminar(EliminarEspecieAdminViewModel vm)
        {
            especiesServices.EliminarEspecie(vm.Id);
            return RedirectToAction("Index");
        }
    }
}
