using InstitutoTecnico.Models;

namespace InstitutoTecnico.Repositories
{
    public interface INoticiaRepository
    {
        Task<IEnumerable<Noticia>> GetAllAsync();
        Task<Noticia?> GetByIdAsync(int id);
        Task AddAsync(Noticia n);
        Task UpdateAsync(Noticia n);
        Task DeleteAsync(int id);
    }
}
