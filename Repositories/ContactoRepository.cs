using Microsoft.EntityFrameworkCore;
using InstitutoTecnico.Data;
using InstitutoTecnico.Models;

namespace InstitutoTecnico.Repositories
{
    public class ContactoRepository : IContactoRepository
    {
        private readonly ApplicationDbContext _ctx;
        public ContactoRepository(ApplicationDbContext ctx) => _ctx = ctx;
        public async Task<IEnumerable<Contacto>> GetAllAsync() => await _ctx.Contactos.OrderByDescending(c => c.Fecha).ToListAsync();
        public async Task AddAsync(Contacto c) { _ctx.Contactos.Add(c); await _ctx.SaveChangesAsync(); }
        public async Task DeleteAsync(int id) { var c = await _ctx.Contactos.FindAsync(id); if (c != null) { _ctx.Contactos.Remove(c); await _ctx.SaveChangesAsync(); } }
    }
}
