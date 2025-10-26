using U3ProyectoAnimales.Models.Entities;

namespace U3ProyectoAnimales.Models.ViewModels
{
    public class IndexClasesViewModel
    {
        public IEnumerable<ClaseModel> Clases { get; set; } = null!;
    }
    public class ClaseModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
    }
}
