using InstitutoTecnico.Models;

namespace InstitutoTecnico.Repositories
{
    public interface IPagoRepository
    {
        Task<IEnumerable<Pago>> GetAllAsync();
        Task<IEnumerable<Pago>> GetByEstudianteAsync(int estudianteId);
        Task<Pago?> GetByIdAsync(int id);
        Task AddAsync(Pago p);
        Task UpdateAsync(Pago p);
        Task DeleteAsync(int id);
    }
}
