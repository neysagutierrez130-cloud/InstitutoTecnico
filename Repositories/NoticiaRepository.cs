using Microsoft.EntityFrameworkCore;
using InstitutoTecnico.Data;
using InstitutoTecnico.Models;

namespace InstitutoTecnico.Repositories
{
    public class NoticiaRepository : INoticiaRepository
    {
        private readonly ApplicationDbContext _ctx;
        public NoticiaRepository(ApplicationDbContext ctx) => _ctx = ctx;
        public async Task<IEnumerable<Noticia>> GetAllAsync() => await _ctx.Noticias.OrderByDescending(n => n.Fecha).ToListAsync();
        public async Task<Noticia?> GetByIdAsync(int id) => await _ctx.Noticias.FindAsync(id);
        public async Task AddAsync(Noticia n) { _ctx.Noticias.Add(n); await _ctx.SaveChangesAsync(); }
        public async Task UpdateAsync(Noticia n) { _ctx.Noticias.Update(n); await _ctx.SaveChangesAsync(); }
        public async Task DeleteAsync(int id) { var n = await _ctx.Noticias.FindAsync(id); if (n != null) { _ctx.Noticias.Remove(n); await _ctx.SaveChangesAsync(); } }
    }
}
