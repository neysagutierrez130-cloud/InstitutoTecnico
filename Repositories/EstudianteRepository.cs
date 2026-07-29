using Microsoft.EntityFrameworkCore;
using InstitutoTecnico.Data;
using InstitutoTecnico.Models;

namespace InstitutoTecnico.Repositories
{
    public class EstudianteRepository : IEstudianteRepository
    {
        private readonly ApplicationDbContext _ctx;
        public EstudianteRepository(ApplicationDbContext ctx) => _ctx = ctx;
        public async Task<IEnumerable<Estudiante>> GetAllAsync(string? buscar = null)
        {
            var q = _ctx.Estudiantes.Include(e => e.Usuario).Include(e => e.Carrera).AsQueryable();
            if (!string.IsNullOrEmpty(buscar))
                q = q.Where(e => e.Nombres.Contains(buscar) || e.Apellidos.Contains(buscar) || e.CI.Contains(buscar));
            return await q.OrderByDescending(e => e.FechaInscripcion).ToListAsync();
        }
        public async Task<Estudiante?> GetByIdAsync(int id) =>
            await _ctx.Estudiantes.Include(e => e.Usuario).Include(e => e.Carrera).FirstOrDefaultAsync(e => e.Id == id);
        public async Task<Estudiante?> GetByUsuarioIdAsync(int usuarioId) =>
            await _ctx.Estudiantes.Include(e => e.Usuario).Include(e => e.Carrera).FirstOrDefaultAsync(e => e.UsuarioId == usuarioId);
        public async Task AddAsync(Estudiante e) { _ctx.Estudiantes.Add(e); await _ctx.SaveChangesAsync(); }
        public async Task UpdateAsync(Estudiante e) { _ctx.Estudiantes.Update(e); await _ctx.SaveChangesAsync(); }
        public async Task DeleteAsync(int id) { var x = await _ctx.Estudiantes.FindAsync(id); if (x != null) { _ctx.Estudiantes.Remove(x); await _ctx.SaveChangesAsync(); } }
    }
}
