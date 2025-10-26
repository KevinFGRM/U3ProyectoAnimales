using U3ProyectoAnimales.Models.ViewModels;

namespace U3ProyectoAnimales.Areas.Admin.Models
{
    public class AgregarEspecieAdminViewModel
    {

        public string Especie { get; set; } = null!;
        public IEnumerable<ClaseAdminModel> Clases { get; set; } = null!;

        public int? IdClase { get; set; }

        public string? Habitat { get; set; }

        public double? Peso { get; set; }

        public int? Tamaño { get; set; }

        public string? Observaciones { get; set; }
        public IFormFile? Imagen { get; set; }

    }
    public class ClaseAdminModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
    }
}
