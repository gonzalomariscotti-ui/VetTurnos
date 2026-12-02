using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using VetTurnosApp.Data;
using VetTurnosApp.Models;

namespace VetTurnosApp.Controllers
{
    public class TurnosController : Controller
    {
        private readonly VetContext _context;

        public TurnosController(VetContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            string rol = HttpContext.Session.GetString("UsuarioRol");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Rol = rol;
            ViewBag.UsuarioNombre = HttpContext.Session.GetString("UsuarioNombre");

            var consulta = _context.Turnos
                .Include(t => t.Mascota)
                .Include(t => t.Especialista)
                .Include(t => t.Usuario)
                .AsQueryable();

            if (rol != "Admin")
            {
                consulta = consulta.Where(t => t.UsuarioId == usuarioId.Value);
            }

            var turnos = consulta
                .OrderByDescending(t => t.EsUrgencia)
                .ThenBy(t => t.Fecha)
                .ThenBy(t => t.Hora)
                .ToList();

            return View(turnos);
        }

        public IActionResult Create()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            string rol = HttpContext.Session.GetString("UsuarioRol");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (rol == "Admin")
            {
                return RedirectToAction("Index");
            }

            ViewBag.Rol = rol;
            ViewBag.UsuarioNombre = HttpContext.Session.GetString("UsuarioNombre");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Mascota mascota, string motivoConsulta, DateTime fecha, string hora, bool esUrgencia, string? comentarioUrgencia)
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Rol = HttpContext.Session.GetString("UsuarioRol");
            ViewBag.UsuarioNombre = HttpContext.Session.GetString("UsuarioNombre");

            if (fecha.Date < DateTime.Today)
            {
                ViewBag.Error = "La fecha del turno no puede ser anterior a hoy.";
                return View(mascota);
            }

            if (esUrgencia && string.IsNullOrWhiteSpace(comentarioUrgencia))
            {
                ViewBag.Error = "Al marcar urgencia tenés que detallar qué le ocurre a tu mascota.";
                return View(mascota);
            }

            string especialidadBuscada = "Clínica General";

            if (motivoConsulta == "piel")
            {
                especialidadBuscada = "Dermatología";
            }
            else if (motivoConsulta == "huesos")
            {
                especialidadBuscada = "Traumatología";
            }
            else if (motivoConsulta == "digestivo")
            {
                especialidadBuscada = "Gastroenterología";
            }

            var especialista = _context.Especialistas
                .FirstOrDefault(e => e.Especialidad == especialidadBuscada);

            bool horarioOcupado = _context.Turnos.Any(t =>
                t.EspecialistaId == especialista.Id &&
                t.Fecha.Date == fecha.Date &&
                t.Hora == hora &&
                t.Estado != "Cancelado");

            if (horarioOcupado)
            {
                ViewBag.Error = "El especialista " + especialista.NombreCompleto + " ya tiene un turno asignado ese día a las " + hora + ".";
                return View(mascota);
            }

            decimal costoBase = 15000m;
            if (mascota.Peso >= 10 && mascota.Peso <= 25)
            {
                costoBase *= 1.20m;
            }
            else if (mascota.Peso > 25)
            {
                costoBase *= 1.40m;
            }

            if (esUrgencia)
            {
                costoBase += 8000m;
            }

            mascota.NombreDueno = HttpContext.Session.GetString("UsuarioNombre");
            _context.Mascotas.Add(mascota);
            _context.SaveChanges();

            var nuevoTurno = new Turno
            {
                Fecha = fecha,
                Hora = hora,
                MotivoConsulta = motivoConsulta,
                EsUrgencia = esUrgencia,
                ComentarioUrgencia = esUrgencia ? comentarioUrgencia : null,
                CostoTotal = costoBase,
                Estado = "Pendiente",
                UsuarioId = usuarioId.Value,
                MascotaId = mascota.Id,
                EspecialistaId = especialista.Id
            };

            _context.Turnos.Add(nuevoTurno);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("UsuarioRol") != "Admin")
            {
                return RedirectToAction("Index");
            }

            var turno = _context.Turnos
                .Include(t => t.Mascota)
                .Include(t => t.Especialista)
                .FirstOrDefault(t => t.Id == id);

            if (turno == null)
            {
                return NotFound();
            }

            return View(turno);
        }

        [HttpPost]
        public IActionResult Edit(int id, DateTime fecha, string hora)
        {
            if (HttpContext.Session.GetString("UsuarioRol") != "Admin")
            {
                return RedirectToAction("Index");
            }

            var turno = _context.Turnos
                .Include(t => t.Mascota)
                .Include(t => t.Especialista)
                .FirstOrDefault(t => t.Id == id);

            if (turno == null)
            {
                return NotFound();
            }

            if (fecha.Date < DateTime.Today)
            {
                ViewBag.Error = "La nueva fecha no puede ser anterior a hoy.";
                return View(turno);
            }

            bool horarioOcupado = _context.Turnos.Any(t =>
                t.Id != id &&
                t.EspecialistaId == turno.EspecialistaId &&
                t.Fecha.Date == fecha.Date &&
                t.Hora == hora &&
                t.Estado != "Cancelado");

            if (horarioOcupado)
            {
                ViewBag.Error = "Ese horario ya está ocupado para " + turno.Especialista.NombreCompleto + ".";
                return View(turno);
            }

            turno.Fecha = fecha;
            turno.Hora = hora;
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult MarcarAtendido(int id, string observacionesMedico)
        {
            if (HttpContext.Session.GetString("UsuarioRol") != "Admin")
            {
                return RedirectToAction("Index");
            }

            var turno = _context.Turnos.Find(id);
            if (turno != null)
            {
                turno.Estado = "Atendido";
                turno.ObservacionesMedico = string.IsNullOrWhiteSpace(observacionesMedico)
                    ? "Control realizado sin observaciones."
                    : observacionesMedico;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remover(int id)
        {
            if (HttpContext.Session.GetString("UsuarioRol") != "Admin")
            {
                return RedirectToAction("Index");
            }

            var turno = _context.Turnos.Find(id);
            if (turno != null)
            {
                _context.Turnos.Remove(turno);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}