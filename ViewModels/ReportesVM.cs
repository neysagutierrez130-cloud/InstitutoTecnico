using InstitutoTecnico.Models;

namespace InstitutoTecnico.ViewModels
{
    public class ReportesVM
    {
        public List<Estudiante> Estudiantes { get; set; } = new();
        public List<Pago> Pagos { get; set; } = new();
        public Dictionary<string, int> InscritosPorCarrera { get; set; } = new();
        public decimal TotalPagado { get; set; }
    }
}
