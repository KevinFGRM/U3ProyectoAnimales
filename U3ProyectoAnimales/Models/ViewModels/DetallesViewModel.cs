namespace U3ProyectoAnimales.Models.ViewModels
{
    public class DetallesViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string NombreClase { get; set; } = null!;
        public string? Habitat { get; set; }
        public double? Peso { get; set; }
        public int? Tamaño { get; set; }
        public string? Observaciones { get; set; }
    }
}
