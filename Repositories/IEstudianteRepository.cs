using InstitutoTecnico.Models;

namespace InstitutoTecnico.Repositories
{
    public interface IEstudianteRepository
    {
        Task<IEnumerable<Estudiante>> GetAllAsync(string? buscar = null);
        Task<Estudiante?> GetByIdAsync(int id);
        Task<Estudiante?> GetByUsuarioIdAsync(int usuarioId);
        Task AddAsync(Estudiante e);
        Task UpdateAsync(Estudiante e);
        Task DeleteAsync(int id);
    }
}
