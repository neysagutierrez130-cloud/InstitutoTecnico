using Microsoft.AspNetCore.Mvc;
using InstitutoTecnico.Data;
using InstitutoTecnico.Models;

namespace InstitutoTecnico.Controllers
{
    public class ContactoController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public ContactoController(ApplicationDbContext ctx) => _ctx = ctx;

        [HttpPost]
        public async Task<IActionResult> Enviar(Contacto model)
        {
            if (ModelState.IsValid)
            {
                model.Fecha = DateTime.UtcNow;
                _ctx.Contactos.Add(model);
                await _ctx.SaveChangesAsync();
                TempData["Success"] = "Mensaje enviado correctamente. Le responderemos pronto.";
            }
            else TempData["Error"] = "Complete todos los campos correctamente.";
            return RedirectToAction("Contacto", "Home");
        }
    }
}
