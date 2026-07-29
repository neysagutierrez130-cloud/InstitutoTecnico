using Microsoft.EntityFrameworkCore;
using InstitutoTecnico.Data;
using InstitutoTecnico.Models;

namespace InstitutoTecnico.Repositories
{
    public class PagoRepository : IPagoRepository
    {
        private readonly ApplicationDbContext _ctx;
        public PagoRepository(ApplicationDbContext ctx) => _ctx = ctx;
        public async Task<IEnumerable<Pago>> GetAllAsync() => await _ctx.Pagos.Include(p => p.Estudiante).OrderByDescending(p => p.Fecha).ToListAsync();
        public async Task<IEnumerable<Pago>> GetByEstudianteAsync(int estId) => await _ctx.Pagos.Where(p => p.EstudianteId == estId).OrderByDescending(p => p.Fecha).ToListAsync();
        public async Task<Pago?> GetByIdAsync(int id) => await _ctx.Pagos.FindAsync(id);
        public async Task AddAsync(Pago p) { _ctx.Pagos.Add(p); await _ctx.SaveChangesAsync(); }
        public async Task UpdateAsync(Pago p) { _ctx.Pagos.Update(p); await _ctx.SaveChangesAsync(); }
        public async Task DeleteAsync(int id) { var p = await _ctx.Pagos.FindAsync(id); if (p != null) { _ctx.Pagos.Remove(p); await _ctx.SaveChangesAsync(); } }
    }
}
