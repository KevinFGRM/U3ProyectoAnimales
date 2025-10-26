using U3ProyectoAnimales.Models.Entities;
using U3ProyectoAnimales.Models.ViewModels;
using U3ProyectoAnimales.Repositories;

namespace U3ProyectoAnimales.Services
{
    public class ClasesServices
    {
        private readonly Repository<Clase> claseRepository;

        public ClasesServices(Repository<Clase> claseRepository)
        {
            this.claseRepository = claseRepository;
        }
        public IEnumerable<string> GetNombreClases()
        {
            return claseRepository.GetAll().Select(c => c.Nombre ?? "").OrderBy(x => x);
        }
        public IndexClasesViewModel GetClases()
        {
            var vm = new IndexClasesViewModel();
            vm.Clases = claseRepository.GetAll().OrderBy(x => x.Nombre).Select(c => new ClaseModel
            {
                Id = c.Id,
                Nombre = c.Nombre ?? "",
                Descripcion = c.Descripcion ?? ""
            }
            );
            return vm;
        }
    }
}
