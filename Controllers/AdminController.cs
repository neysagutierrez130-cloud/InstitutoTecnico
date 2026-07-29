using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InstitutoTecnico.Data;
using InstitutoTecnico.Models;
using InstitutoTecnico.Repositories;
using InstitutoTecnico.ViewModels;

namespace InstitutoTecnico.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public AdminController(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Index(string? buscar)
        {
            var q = _ctx.Estudiantes.Include(e => e.Usuario).Include(e => e.Carrera).AsQueryable();
            if (!string.IsNullOrEmpty(buscar))
                q = q.Where(e => e.Nombres.Contains(buscar) || e.Apellidos.Contains(buscar) || e.CI.Contains(buscar));
            var vm = new AdminDashboardVM
            {
                TotalEstudiantes = await _ctx.Estudiantes.CountAsync(),
                InscripcionesAprobadas = await _ctx.Estudiantes.CountAsync(e => e.InscripcionAprobada),
                InscripcionesPendientes = await _ctx.Estudiantes.CountAsync(e => !e.InscripcionAprobada),
                TotalPagos = await _ctx.Pagos.CountAsync(),
                TotalNoticias = await _ctx.Noticias.CountAsync(),
                TotalCarreras = await _ctx.Carreras.CountAsync(),
                IngresoTotal = await _ctx.Pagos.Where(p => p.Estado == "Pagado").SumAsync(p => (decimal?)p.Monto) ?? 0,
                Estudiantes = await q.OrderByDescending(e => e.FechaInscripcion).Take(10).ToListAsync(),
                Pagos = await _ctx.Pagos.Include(p => p.Estudiante).OrderByDescending(p => p.Fecha).Take(5).ToListAsync()
            };
            var grupos = await _ctx.Estudiantes.Include(e => e.Carrera).GroupBy(e => e.Carrera!.Nombre)
                .Select(g => new { Nombre = g.Key, Cantidad = g.Count() }).ToListAsync();
            vm.EstudiantesPorCarrera = grupos.ToDictionary(x => x.Nombre, x => x.Cantidad);
            return View(vm);
        }

        [HttpPost] public async Task<IActionResult> Aprobar(int id) { var e = await _ctx.Estudiantes.FindAsync(id); if (e != null) { e.InscripcionAprobada = true; await _ctx.SaveChangesAsync(); TempData["Success"] = "Inscripción aprobada."; } return RedirectToAction(nameof(Index)); }
        [HttpPost] public async Task<IActionResult> Rechazar(int id) { var e = await _ctx.Estudiantes.FindAsync(id); if (e != null) { e.InscripcionAprobada = false; await _ctx.SaveChangesAsync(); TempData["Success"] = "Inscripción rechazada."; } return RedirectToAction(nameof(Index)); }

        // Estudiantes
        public async Task<IActionResult> Estudiantes(string? buscar) => View(await new EstudianteRepository(_ctx).GetAllAsync(buscar));
        public async Task<IActionResult> CrearEstudiante() { ViewBag.Carreras = await _ctx.Carreras.ToListAsync(); return View("EditarEstudiante", new Estudiante { FechaInscripcion = DateTime.Now }); }
        [HttpPost] public async Task<IActionResult> CrearEstudiante(Estudiante e) 
        { 
            // Crear usuario base para el estudiante
            var user = new Usuario { 
                Nombre = e.Nombres, 
                Apellido = e.Apellidos, 
                Username = e.CI, 
                Correo = $"{e.CI}@it.edu.bo", 
                PasswordHash = SeedData.HashPassword(e.CI), 
                Rol = "Estudiante" 
            };
            _ctx.Usuarios.Add(user);
            await _ctx.SaveChangesAsync();
            
            e.UsuarioId = user.Id;
            _ctx.Estudiantes.Add(e); 
            await _ctx.SaveChangesAsync(); 
            TempData["Success"] = "Estudiante creado."; 
            return RedirectToAction(nameof(Estudiantes)); 
        }
        public async Task<IActionResult> EditarEstudiante(int id) { var e = await _ctx.Estudiantes.FindAsync(id); ViewBag.Carreras = await _ctx.Carreras.ToListAsync(); return View(e); }
        [HttpPost] public async Task<IActionResult> EditarEstudiante(Estudiante e) { var x = await _ctx.Estudiantes.FindAsync(e.Id); if (x != null) { x.CI = e.CI; x.Nombres = e.Nombres; x.Apellidos = e.Apellidos; x.FechaNacimiento = e.FechaNacimiento; x.Sexo = e.Sexo; x.Direccion = e.Direccion; x.Telefono = e.Telefono; x.CarreraId = e.CarreraId; x.InscripcionAprobada = e.InscripcionAprobada; await _ctx.SaveChangesAsync(); TempData["Success"] = "Estudiante actualizado."; } return RedirectToAction(nameof(Estudiantes)); }
        public async Task<IActionResult> EliminarEstudiante(int id) { await new EstudianteRepository(_ctx).DeleteAsync(id); TempData["Success"] = "Estudiante eliminado."; return RedirectToAction(nameof(Estudiantes)); }

        // Carreras
        public async Task<IActionResult> Carreras() => View(await new CarreraRepository(_ctx).GetAllAsync());
        public IActionResult CrearCarrera() => View("EditarCarrera", new Carrera());
        [HttpPost] public async Task<IActionResult> CrearCarrera(Carrera c) { if (ModelState.IsValid) { await new CarreraRepository(_ctx).AddAsync(c); TempData["Success"] = "Carrera creada."; return RedirectToAction(nameof(Carreras)); } return View("EditarCarrera", c); }
        public async Task<IActionResult> EditarCarrera(int id) { var c = await new CarreraRepository(_ctx).GetByIdAsync(id); return c == null ? NotFound() : View(c); }
        [HttpPost] public async Task<IActionResult> EditarCarrera(Carrera c) { if (ModelState.IsValid) { await new CarreraRepository(_ctx).UpdateAsync(c); TempData["Success"] = "Carrera actualizada."; return RedirectToAction(nameof(Carreras)); } return View(c); }
        public async Task<IActionResult> EliminarCarrera(int id) { await new CarreraRepository(_ctx).DeleteAsync(id); TempData["Success"] = "Carrera eliminada."; return RedirectToAction(nameof(Carreras)); }

        // Pagos
        public async Task<IActionResult> Pagos() { ViewBag.Estudiantes = await _ctx.Estudiantes.ToListAsync(); return View(await new PagoRepository(_ctx).GetAllAsync()); }
        public IActionResult CrearPago() { ViewBag.Estudiantes = _ctx.Estudiantes.ToList(); return View("EditarPago", new Pago { Fecha = DateTime.Now }); }
        [HttpPost] public async Task<IActionResult> CrearPago(Pago p) 
        { 
            p.Codigo = $"PG-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}";
            ModelState.Remove("Codigo");
            if (ModelState.IsValid) 
            { 
                await new PagoRepository(_ctx).AddAsync(p); 
                TempData["Success"] = "Pago registrado."; 
                return RedirectToAction(nameof(Pagos)); 
            } 
            ViewBag.Estudiantes = _ctx.Estudiantes.ToList(); 
            return View("EditarPago", p); 
        }
        public async Task<IActionResult> EditarPago(int id) { var p = await new PagoRepository(_ctx).GetByIdAsync(id); ViewBag.Estudiantes = _ctx.Estudiantes.ToList(); return p == null ? NotFound() : View(p); }
        [HttpPost] public async Task<IActionResult> EditarPago(Pago p) { if (ModelState.IsValid) { await new PagoRepository(_ctx).UpdateAsync(p); TempData["Success"] = "Pago actualizado."; return RedirectToAction(nameof(Pagos)); } ViewBag.Estudiantes = _ctx.Estudiantes.ToList(); return View(p); }
        public async Task<IActionResult> EliminarPago(int id) { await new PagoRepository(_ctx).DeleteAsync(id); TempData["Success"] = "Pago eliminado."; return RedirectToAction(nameof(Pagos)); }

        // Noticias
        public async Task<IActionResult> Noticias() => View(await new NoticiaRepository(_ctx).GetAllAsync());
        public IActionResult CrearNoticia() => View("EditarNoticia", new Noticia());
        [HttpPost] public async Task<IActionResult> CrearNoticia(Noticia n) { if (ModelState.IsValid) { n.Fecha = DateTime.UtcNow; await new NoticiaRepository(_ctx).AddAsync(n); TempData["Success"] = "Noticia publicada."; return RedirectToAction(nameof(Noticias)); } return View("EditarNoticia", n); }
        public async Task<IActionResult> EditarNoticia(int id) { var n = await new NoticiaRepository(_ctx).GetByIdAsync(id); return n == null ? NotFound() : View(n); }
        [HttpPost] public async Task<IActionResult> EditarNoticia(Noticia n) { if (ModelState.IsValid) { await new NoticiaRepository(_ctx).UpdateAsync(n); TempData["Success"] = "Noticia actualizada."; return RedirectToAction(nameof(Noticias)); } return View(n); }
        public async Task<IActionResult> EliminarNoticia(int id) { await new NoticiaRepository(_ctx).DeleteAsync(id); TempData["Success"] = "Noticia eliminada."; return RedirectToAction(nameof(Noticias)); }

        // Configuración
        public async Task<IActionResult> Configuracion()
        {
            var cfg = await _ctx.Configuraciones.FirstOrDefaultAsync() ?? new Configuracion();
            return View(cfg);
        }
        [HttpPost] public async Task<IActionResult> Configuracion(Configuracion model)
        {
            var cfg = await _ctx.Configuraciones.FirstOrDefaultAsync();
            if (cfg == null) _ctx.Configuraciones.Add(model);
            else {
                cfg.Historia = model.Historia; cfg.Mision = model.Mision; cfg.Vision = model.Vision;
                cfg.Objetivos = model.Objetivos; cfg.Valores = model.Valores; cfg.Autoridades = model.Autoridades;
                cfg.Direccion = model.Direccion; cfg.Telefono = model.Telefono; cfg.Correo = model.Correo;
                cfg.UrlMapa = model.UrlMapa; cfg.ImagenBanner = model.ImagenBanner; cfg.ImagenNosotros = model.ImagenNosotros;
            }
            await _ctx.SaveChangesAsync();
            TempData["Success"] = "Configuración actualizada.";
            return RedirectToAction(nameof(Configuracion));
        }

        // Usuarios
        public async Task<IActionResult> Usuarios() => View(await new UsuarioRepository(_ctx).GetAllAsync());
        public async Task<IActionResult> EliminarUsuario(int id) { await new UsuarioRepository(_ctx).DeleteAsync(id); TempData["Success"] = "Usuario eliminado."; return RedirectToAction(nameof(Usuarios)); }

        // Contactos
        public async Task<IActionResult> Contactos() => View(await new ContactoRepository(_ctx).GetAllAsync());
        public async Task<IActionResult> EliminarContacto(int id) { await new ContactoRepository(_ctx).DeleteAsync(id); TempData["Success"] = "Mensaje eliminado."; return RedirectToAction(nameof(Contactos)); }

        // Reportes
        public async Task<IActionResult> Reportes()
        {
            var estudiantes = await _ctx.Estudiantes.Include(e => e.Carrera).Include(e => e.Usuario).OrderBy(e => e.Apellidos).ToListAsync();
            var pagos = await _ctx.Pagos.Include(p => p.Estudiante).OrderByDescending(p => p.Fecha).ToListAsync();
            var grupos = estudiantes.GroupBy(e => e.Carrera!.Nombre).ToDictionary(g => g.Key, g => g.Count());
            var vm = new ReportesVM { Estudiantes = estudiantes, Pagos = pagos, InscritosPorCarrera = grupos, TotalPagado = pagos.Where(p => p.Estado == "Pagado").Sum(p => p.Monto) };
            return View(vm);
        }

        public IActionResult ExportarEstudiantesExcel()
        {
            var data = _ctx.Estudiantes.Include(e => e.Carrera).Include(e => e.Usuario).ToList();
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("CI;Nombres;Apellidos;Carrera;Estado;Fecha Inscripcion");
            foreach (var e in data)
                sb.AppendLine($"{e.CI};{e.Nombres};{e.Apellidos};{e.Carrera?.Nombre};{(e.InscripcionAprobada ? "Aprobado" : "Pendiente")};{e.FechaInscripcion:dd/MM/yyyy}");
            var bytes = System.Text.Encoding.UTF8.GetPreamble().Concat(System.Text.Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(bytes, "text/csv", "Estudiantes.csv");
        }

        public IActionResult ExportarPagosExcel()
        {
            var data = _ctx.Pagos.Include(p => p.Estudiante).ToList();
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Codigo;Estudiante;Concepto;Monto;Fecha;Estado");
            foreach (var p in data)
                sb.AppendLine($"{p.Codigo};{p.Estudiante?.Nombres} {p.Estudiante?.Apellidos};{p.Concepto};{p.Monto};{p.Fecha:dd/MM/yyyy};{p.Estado}");
            var bytes = System.Text.Encoding.UTF8.GetPreamble().Concat(System.Text.Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(bytes, "text/csv", "Pagos.csv");
        }
    }
}
