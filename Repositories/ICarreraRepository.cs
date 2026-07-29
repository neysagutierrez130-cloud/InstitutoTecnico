using InstitutoTecnico.Models;

namespace InstitutoTecnico.Repositories
{
    public interface ICarreraRepository
    {
        Task<IEnumerable<Carrera>> GetAllAsync();
        Task<Carrera?> GetByIdAsync(int id);
        Task AddAsync(Carrera c);
        Task UpdateAsync(Carrera c);
        Task DeleteAsync(int id);
    }
}
