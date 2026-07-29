using Microsoft.EntityFrameworkCore;
using InstitutoTecnico.Data;
using InstitutoTecnico.Models;

namespace InstitutoTecnico.Repositories
{
    public class CarreraRepository : ICarreraRepository
    {
        private readonly ApplicationDbContext _ctx;
        public CarreraRepository(ApplicationDbContext ctx) => _ctx = ctx;
        public async Task<IEnumerable<Carrera>> GetAllAsync() => await _ctx.Carreras.Include(c => c.Materias).ToListAsync();
        public async Task<Carrera?> GetByIdAsync(int id) =>
            await _ctx.Carreras.Include(c => c.Materias).FirstOrDefaultAsync(c => c.Id == id);
        public async Task AddAsync(Carrera c) { _ctx.Carreras.Add(c); await _ctx.SaveChangesAsync(); }
        public async Task UpdateAsync(Carrera c) { _ctx.Carreras.Update(c); await _ctx.SaveChangesAsync(); }
        public async Task DeleteAsync(int id) { var c = await _ctx.Carreras.FindAsync(id); if (c != null) { _ctx.Carreras.Remove(c); await _ctx.SaveChangesAsync(); } }
    }
}
