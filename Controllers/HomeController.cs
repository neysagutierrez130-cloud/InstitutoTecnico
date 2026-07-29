using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InstitutoTecnico.Data;
using InstitutoTecnico.Models;

namespace InstitutoTecnico.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public HomeController(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Index()
        {
            var cfg = await _ctx.Configuraciones.FirstOrDefaultAsync() ?? new Configuracion();
            ViewBag.Noticias = await _ctx.Noticias.OrderByDescending(n => n.Fecha).Take(3).ToListAsync();
            ViewBag.Carreras = await _ctx.Carreras.ToListAsync();
            return View(cfg);
        }

        public async Task<IActionResult> Nosotros()
        {
            var cfg = await _ctx.Configuraciones.FirstOrDefaultAsync() ?? new Configuracion();
            return View(cfg);
        }

        public async Task<IActionResult> Carreras()
        {
            var lista = await _ctx.Carreras.Include(c => c.Materias).ToListAsync();
            return View(lista);
        }

        public IActionResult Admisiones() => View();

        public async Task<IActionResult> Noticias() => View(await _ctx.Noticias.OrderByDescending(n => n.Fecha).ToListAsync());

        public async Task<IActionResult> Contacto()
        {
            ViewBag.Config = await _ctx.Configuraciones.FirstOrDefaultAsync();
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new Models.ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
