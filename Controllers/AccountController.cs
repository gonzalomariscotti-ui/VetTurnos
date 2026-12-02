using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using VetTurnosApp.Data;
using VetTurnosApp.Models;

namespace VetTurnosApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly VetContext _context;

        public AccountController(VetContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Email == email && u.Password == password);

            if (usuario == null)
            {
                ViewBag.Error = "Gmail o contraseña incorrectos.";
                return View();
            }

            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
            HttpContext.Session.SetString("UsuarioNombre", usuario.NombreCompleto);
            HttpContext.Session.SetString("UsuarioRol", usuario.Rol);

            if (usuario.Rol == "Admin")
            {
                return RedirectToAction("Index", "Turnos");
            }

            return RedirectToAction("Create", "Turnos");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Usuario usuario)
        {
            if (_context.Usuarios.Any(u => u.Email == usuario.Email))
            {
                ViewBag.Error = "Ese Gmail ya está registrado.";
                return View(usuario);
            }

            usuario.Rol = "Usuario";
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();

            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
            HttpContext.Session.SetString("UsuarioNombre", usuario.NombreCompleto);
            HttpContext.Session.SetString("UsuarioRol", usuario.Rol);

            return RedirectToAction("Create", "Turnos");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}