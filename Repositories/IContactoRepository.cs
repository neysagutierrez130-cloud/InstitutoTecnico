using InstitutoTecnico.Models;

namespace InstitutoTecnico.Repositories
{
    public interface IContactoRepository
    {
        Task<IEnumerable<Contacto>> GetAllAsync();
        Task AddAsync(Contacto c);
        Task DeleteAsync(int id);
    }
}
