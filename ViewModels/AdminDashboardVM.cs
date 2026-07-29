using InstitutoTecnico.Models;

namespace InstitutoTecnico.ViewModels
{
    public class AdminDashboardVM
    {
        public int TotalEstudiantes { get; set; }
        public int InscripcionesAprobadas { get; set; }
        public int InscripcionesPendientes { get; set; }
        public int TotalPagos { get; set; }
        public int TotalNoticias { get; set; }
        public int TotalCarreras { get; set; }
        public decimal IngresoTotal { get; set; }
        public List<Estudiante> Estudiantes { get; set; } = new();
        public List<Pago> Pagos { get; set; } = new();
        public List<string> CategoriasNoticias { get; set; } = new();
        public Dictionary<string, int> EstudiantesPorCarrera { get; set; } = new();
    }
}
