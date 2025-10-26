namespace U3ProyectoAnimales.Areas.Admin.Models
{
    public class IndexAdminViewModel
    {
        public IEnumerable<ListaEspeciesModel> ListaEspecies { get; set; } = null!;
    }
    public class ListaEspeciesModel
    {
        public int Id { get; set; }
        public string NombreEspecie { get; set; } = null!;
        public string NombreClase { get; set; } = null!;
    }
}
