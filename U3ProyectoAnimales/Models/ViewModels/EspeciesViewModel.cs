namespace U3ProyectoAnimales.Models.ViewModels
{
    public class EspeciesViewModel
    {
        public string NombreClase { get; set; } = null!;
        public IEnumerable<EspeciesModel> Especies { get; set; } = null!;
    }
    public class EspeciesModel
    {
        public int Id { get; set; }
        public string NombreEspecie { get; set; } = null!;
    }
}
