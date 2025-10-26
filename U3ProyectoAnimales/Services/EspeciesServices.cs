using U3ProyectoAnimales.Areas.Admin.Models;
using U3ProyectoAnimales.Models.Entities;
using U3ProyectoAnimales.Models.ViewModels;
using U3ProyectoAnimales.Repositories;

namespace U3ProyectoAnimales.Services
{
    public class EspeciesServices
    {
        public IWebHostEnvironment HostEnvironment { get; }
        private readonly Repository<Especies> especiesRepository;
        private readonly Repository<Clase> claseRepository;
        public EspeciesServices(Repository<Especies> especiesRepository,
            Repository<Clase> claseRepository,
            IWebHostEnvironment hostEnvironment)
        {
            this.especiesRepository = especiesRepository;
            this.claseRepository = claseRepository;
            HostEnvironment = hostEnvironment;
        }
        public EspeciesViewModel GetEspecies(string clase)
        {
            var vm = new EspeciesViewModel();
            vm.NombreClase = clase;
            vm.Especies = especiesRepository.GetAll().AsQueryable()
                .Where(x => x.IdClaseNavigation != null && x.IdClaseNavigation.Nombre == clase)
                .OrderBy(x => x.Especie)
                .Select(e => new EspeciesModel
                {
                    Id = e.Id,
                    NombreEspecie = e.Especie
                });
            return vm;
        }
        public DetallesViewModel GetEspecieByNombre(string nombreEspecie)
        {
            var vm = especiesRepository.GetAll().AsQueryable()
                .Where(x=>x.Especie == nombreEspecie && nombreEspecie != null)
                .Select(x=> new DetallesViewModel
                {
                    Id = x.Id,
                    Nombre = x.Especie,
                    NombreClase = x.IdClaseNavigation.Nombre ?? "",
                    Habitat = x.Habitat,
                    Peso = x.Peso,
                    Tamaño = x.Tamaño,
                    Observaciones = x.Observaciones
                }).FirstOrDefault();
            if(vm==null)
            {
                throw new NullReferenceException("Especie no encontrada");
            }
            return vm;
        }

        // Metodos para el area admin
        public IndexAdminViewModel GetEspeciesAdmin()
        {
            var vm = new IndexAdminViewModel();
            vm.ListaEspecies = especiesRepository.GetAll().AsQueryable()
                .OrderBy(x => x.Especie)
                .Select(e => new ListaEspeciesModel
                {
                    Id = e.Id,
                    NombreEspecie = e.Especie,
                    NombreClase = e.IdClaseNavigation.Nombre ?? ""
                });
            return vm;
        }
        public AgregarEspecieAdminViewModel GetClasesForAgregarEspecies()
        {
            var vm = new AgregarEspecieAdminViewModel();
            vm.Clases = especiesRepository.Context.Clase.OrderBy(x => x.Nombre)
                .Select(c => new ClaseAdminModel
                {
                    Id = c.Id,
                    Nombre = c.Nombre ?? ""
                });
            return vm;
        }
        public EditarEspecieAdminViewModel GetEditarEspecie(int idEspecie)
        {
            var vm = especiesRepository.Get(idEspecie);
            if (vm == null)
            {
                throw new NullReferenceException("Especie no encontrada");
            }
            var editarespecie = new EditarEspecieAdminViewModel
            {
                Id = vm.Id,
                Especie = vm.Especie,
                IdClase = vm.IdClase,
                Habitat = vm.Habitat,
                Peso = vm.Peso,
                Tamaño = vm.Tamaño,
                Observaciones = vm.Observaciones,
                Clases = claseRepository.GetAll().OrderBy(x=>x.Nombre).Select(x => new ClaseAdminModel
                {
                    Id = x.Id,
                    Nombre = x.Nombre ?? "Sin Nombre"
                })
            };
            return editarespecie;
        }
        public EliminarEspecieAdminViewModel GetEliminarForEspecie(int idEspecie)
        {
            var vm = especiesRepository.Get(idEspecie);
            if (vm == null)
                throw new NullReferenceException("Especie no encontrada");

            var clase = claseRepository.Get(vm.IdClase ?? 0);
            //var clase = vm.IdClase != null ? claseRepository.Get(vm.IdClase.Value) : null;
            return new EliminarEspecieAdminViewModel
            { 
                Id = vm.Id,
                NombreEspecie = vm.Especie,
                NombreClase = clase?.Nombre ?? "(Sin clase)" 
            };
        }
        public void AgregarEspecie(AgregarEspecieAdminViewModel vm)
        {
            var especie = new Especies
            {
                Id = 0,
                Especie = vm.Especie,
                IdClase = vm.IdClase,
                Habitat = vm.Habitat,
                Peso = vm.Peso,
                Tamaño = vm.Tamaño,
                Observaciones = vm.Observaciones
            };
            especiesRepository.Insert(especie);
            int idEspecie = especie.Id;

            if(vm.Imagen != null)
            {
                AgregarImagenEspecie(vm.Imagen, idEspecie);
            }
            else
            {
                UsarImagenPredeterminada(idEspecie);
            }
        }
        public void AgregarImagenEspecie(IFormFile imagen, int idEspecie)
        {
            var ruta = HostEnvironment.WebRootPath + $"/especies/{idEspecie}.jpg";
            var file = File.Create(ruta);
            imagen.CopyTo(file);
            file.Close();
        }
        public void UsarImagenPredeterminada(int idEspecie)
        {
            var rutaPredeterminada = HostEnvironment.WebRootPath + "/especies/nophoto.jpg";
            var rutaDestino = HostEnvironment.WebRootPath + $"/especies/{idEspecie}.jpg";
            if (File.Exists(rutaPredeterminada))
            {
                File.Copy(rutaPredeterminada, rutaDestino, true);
            }
        }
        public void EditarEspecie(EditarEspecieAdminViewModel vm)
        {
            var especie = especiesRepository.Get(vm.Id);

            if (especie == null)
                throw new NullReferenceException("Especie no encontrada");

            especie.Especie = vm.Especie;
            especie.IdClase = vm.IdClase;
            especie.Habitat = vm.Habitat;
            especie.Peso = vm.Peso;
            especie.Tamaño = vm.Tamaño;
            especie.Observaciones = vm.Observaciones;

            especiesRepository.Update(especie);

            if (vm.Imagen != null)
                AgregarImagenEspecie(vm.Imagen, vm.Id);
        }
        public void EliminarEspecie(int id)
        {
            var vm = especiesRepository.Get(id);
            if (vm == null)
                throw new NullReferenceException("Especie no encontrada");

            especiesRepository.Delete(vm.Id);

            var ruta = HostEnvironment.WebRootPath + $"/especies/{vm.Id}.jpg";
            if (File.Exists(ruta))
                File.Delete(ruta);
        }
    }
}
