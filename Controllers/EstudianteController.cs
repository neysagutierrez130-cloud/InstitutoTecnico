using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InstitutoTecnico.Data;
using InstitutoTecnico.Models;

namespace InstitutoTecnico.Controllers
{
    [Authorize(Policy = "EstudianteOnly")]
    public class EstudianteController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public EstudianteController(ApplicationDbContext ctx) => _ctx = ctx;

        private async Task<Estudiante?> GetCurrent()
        {
            var uid = int.Parse(User.FindFirst("UserId")!.Value);
            return await _ctx.Estudiantes.Include(e => e.Usuario).Include(e => e.Carrera).ThenInclude(c => c!.Materias).FirstOrDefaultAsync(e => e.UsuarioId == uid);
        }

        public async Task<IActionResult> Dashboard()
        {
            var est = await GetCurrent();
            if (est == null) return RedirectToAction("Login", "Account");
            ViewBag.Pagos = await _ctx.Pagos.Where(p => p.EstudianteId == est.Id).OrderByDescending(p => p.Fecha).ToListAsync();
            return View(est);
        }

        public async Task<IActionResult> Perfil()
        {
            var est = await GetCurrent();
            ViewBag.Carreras = await _ctx.Carreras.ToListAsync();
            return View(est);
        }

        [HttpPost]
        public async Task<IActionResult> Perfil(Estudiante model)
        {
            var est = await _ctx.Estudiantes.FindAsync(model.Id);
            if (est != null)
            {
                est.Nombres = model.Nombres; est.Apellidos = model.Apellidos;
                est.FechaNacimiento = model.FechaNacimiento; est.Sexo = model.Sexo;
                est.Direccion = model.Direccion; est.Telefono = model.Telefono;
                est.CarreraId = model.CarreraId;
                await _ctx.SaveChangesAsync();
                TempData["Success"] = "Perfil actualizado.";
            }
            return RedirectToAction(nameof(Perfil));
        }

        public async Task<IActionResult> Pagos()
        {
            var est = await GetCurrent();
            if (est == null) return RedirectToAction("Login", "Account");
            ViewBag.Pagos = await _ctx.Pagos.Where(p => p.EstudianteId == est.Id).OrderByDescending(p => p.Fecha).ToListAsync();
            return View(est);
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarPago(decimal monto, string concepto, string? comprobante)
        {
            var est = await GetCurrent();
            if (est == null) return RedirectToAction("Login", "Account");
            var p = new Pago
            {
                Codigo = $"PG-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}",
                EstudianteId = est.Id,
                Concepto = concepto,
                Monto = monto,
                Fecha = DateTime.UtcNow,
                Estado = "Pendiente",
                Comprobante = comprobante
            };
            _ctx.Pagos.Add(p);
            await _ctx.SaveChangesAsync();
            TempData["Success"] = "Pago registrado, pendiente de verificación.";
            return RedirectToAction(nameof(Pagos));
        }

        public async Task<IActionResult> DescargarComprobante(int id)
        {
            var est = await GetCurrent();
            var pago = await _ctx.Pagos.FirstOrDefaultAsync(p => p.Id == id && p.EstudianteId == est!.Id);
            if (pago == null) return NotFound();
            var html = System.Text.Encoding.UTF8.GetBytes(
              $"<!DOCTYPE html><html><head><meta charset='utf-8'><title>Comprobante {pago.Codigo}</title>" +
              $"<style>body{{font-family:Arial;padding:40px;}} h1{{color:#0d6e3a;border-bottom:3px solid #0d6e3a;padding-bottom:10px;}}" +
              $".field{{margin:8px 0;font-size:14px;}} .label{{font-weight:bold;color:#0d6e3a;}} " +
              $".footer{{margin-top:40px;border-top:2px solid #0d6e3a;padding-top:10px;color:#666;font-size:12px;}}</style></head><body>" +
              $"<h1><i>Instituto Técnico 2 de Agosto</i></h1>" +
              $"<h2>Comprobante de Inscripción</h2>" +
              $"<div class='field'><span class='label'>Estudiante:</span> {est!.Nombres} {est.Apellidos}</div>" +
              $"<div class='field'><span class='label'>CI:</span> {est.CI}</div>" +
              $"<div class='field'><span class='label'>Carrera:</span> {est.Carrera!.Nombre}</div>" +
              $"<div class='field'><span class='label'>Código de Pago:</span> {pago.Codigo}</div>" +
              $"<div class='field'><span class='label'>Concepto:</span> {pago.Concepto}</div>" +
              $"<div class='field'><span class='label'>Monto:</span> Bs. {pago.Monto}</div>" +
              $"<div class='field'><span class='label'>Estado:</span> {pago.Estado}</div>" +
              $"<div class='field'><span class='label'>Fecha:</span> {pago.Fecha:dd/MM/yyyy}</div>" +
              $"<div class='footer'>Este comprobante es válido como constancia de inscripción/registro. Entrada al Instituto GRATUITA.</div>" +
              $"<script>window.onload=function(){{window.print();}}</script></body></html>");
            return File(html, "text/html", $"Comprobante_{pago.Codigo}.html");
        }
    }
}
