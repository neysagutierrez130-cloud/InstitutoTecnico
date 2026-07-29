using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using InstitutoTecnico.Data;
using InstitutoTecnico.Models;
using InstitutoTecnico.ViewModels;

namespace InstitutoTecnico.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public AccountController(ApplicationDbContext ctx) => _ctx = ctx;

        [HttpGet] public IActionResult Login(string? returnUrl = null) { ViewBag.ReturnUrl = returnUrl; return View(); }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM model, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _ctx.Usuarios.FirstOrDefaultAsync(u => u.Username == model.UsernameOrEmail || u.Correo == model.UsernameOrEmail);
            if (user == null || !SeedData.VerifyPassword(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos");
                return View(model);
            }
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.Username),
                new(ClaimTypes.Email, user.Correo),
                new(ClaimTypes.Role, user.Rol),
                new("NombreCompleto", $"{user.Nombre} {user.Apellido}"),
                new("UserId", user.Id.ToString())
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("Rol", user.Rol);
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return user.Rol == "Administrador" ? RedirectToAction("Index", "Admin") : RedirectToAction("Dashboard", "Estudiante");
        }

        [HttpGet] public async Task<IActionResult> Register() { ViewBag.Carreras = await _ctx.Carreras.ToListAsync(); return View(); }

        [HttpPost]
        public async Task<IActionResult> Register(RegistroVM model)
        {
            if (!ModelState.IsValid) { ViewBag.Carreras = await _ctx.Carreras.ToListAsync(); return View(model); }
            if (await _ctx.Usuarios.AnyAsync(u => u.Username == model.Username || u.Correo == model.Correo))
            { ModelState.AddModelError("", "El usuario o correo ya existe"); ViewBag.Carreras = await _ctx.Carreras.ToListAsync(); return View(model); }
            if (await _ctx.Estudiantes.AnyAsync(e => e.CI == model.CI))
            { ModelState.AddModelError("", "El CI ya está registrado"); ViewBag.Carreras = await _ctx.Carreras.ToListAsync(); return View(model); }

            var user = new Usuario
            {
                Nombre = model.Nombres,
                Apellido = model.Apellidos,
                Username = model.Username,
                Correo = model.Correo,
                PasswordHash = SeedData.HashPassword(model.Password),
                Rol = "Estudiante"
            };
            _ctx.Usuarios.Add(user);
            await _ctx.SaveChangesAsync();

            var est = new Estudiante
            {
                CI = model.CI,
                Nombres = model.Nombres,
                Apellidos = model.Apellidos,
                FechaNacimiento = model.FechaNacimiento,
                Sexo = model.Sexo,
                Direccion = model.Direccion,
                Telefono = model.Telefono,
                UsuarioId = user.Id,
                CarreraId = model.CarreraId
            };
            _ctx.Estudiantes.Add(est);
            await _ctx.SaveChangesAsync();

            TempData["Success"] = "Registro exitoso. La entrada al Instituto es GRATUITA. Ahora puede iniciar sesión.";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); HttpContext.Session.Clear(); return RedirectToAction("Index", "Home"); }
        public IActionResult AccessDenied() => View();

        [HttpGet] public IActionResult ForgotPassword() => View();

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string correo)
        {
            var u = await _ctx.Usuarios.FirstOrDefaultAsync(x => x.Correo == correo);
            if (u != null)
            {
                u.ResetToken = Guid.NewGuid().ToString("N");
                u.ResetTokenExpiry = DateTime.UtcNow.AddHours(2);
                await _ctx.SaveChangesAsync();
                TempData["Success"] = $"Se ha generado un token de recuperación (dev): {u.ResetToken}";
            }
            else ModelState.AddModelError("", "Correo no encontrado");
            return View();
        }
    }
}
