using Microsoft.EntityFrameworkCore;
using InstitutoTecnico.Data;
using InstitutoTecnico.Models;

namespace InstitutoTecnico.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ApplicationDbContext _ctx;
        public UsuarioRepository(ApplicationDbContext ctx) => _ctx = ctx;
        public async Task<IEnumerable<Usuario>> GetAllAsync() => await _ctx.Usuarios.ToListAsync();
        public async Task<Usuario?> GetByIdAsync(int id) => await _ctx.Usuarios.FindAsync(id);
        public async Task<Usuario?> GetByUsernameOrEmailAsync(string input) =>
            await _ctx.Usuarios.FirstOrDefaultAsync(u => u.Username == input || u.Correo == input);
        public async Task AddAsync(Usuario u) { _ctx.Usuarios.Add(u); await _ctx.SaveChangesAsync(); }
        public async Task UpdateAsync(Usuario u) { _ctx.Usuarios.Update(u); await _ctx.SaveChangesAsync(); }
        public async Task DeleteAsync(int id) { var u = await _ctx.Usuarios.FindAsync(id); if (u != null) { _ctx.Usuarios.Remove(u); await _ctx.SaveChangesAsync(); } }
    }
}
