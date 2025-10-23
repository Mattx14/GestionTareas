using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionTareas.Models;
using GestionTareas.Data;

namespace GestionTareas.Controllers
{
    public class TareasController : Controller
    {
        private readonly AppDbContext _context;

        public TareasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Tareas
        public async Task<IActionResult> Index(string estado, string categoria, string prioridad,
            DateTime? fechaInicio, DateTime? fechaFin)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            IQueryable<Tarea> tareasQuery = _context.Tareas.Where(t => t.UsuarioId == usuarioId);

            if (!string.IsNullOrEmpty(estado))
                tareasQuery = tareasQuery.Where(t => t.Estado == estado);

            if (!string.IsNullOrEmpty(categoria))
                tareasQuery = tareasQuery.Where(t => t.Categoria == categoria);

            if (!string.IsNullOrEmpty(prioridad))
                tareasQuery = tareasQuery.Where(t => t.Prioridad == prioridad);

            if (fechaInicio.HasValue)
                tareasQuery = tareasQuery.Where(t => t.FechaVencimiento >= fechaInicio);

            if (fechaFin.HasValue)
                tareasQuery = tareasQuery.Where(t => t.FechaVencimiento <= fechaFin);

            var tareas = await tareasQuery.OrderByDescending(t => t.FechaCreacion).ToListAsync();

            ViewBag.Estados = new List<string> { "Pendiente", "En Progreso", "Completada" };
            ViewBag.Prioridades = new List<string> { "Alta", "Media", "Baja" };
            ViewBag.Categorias = await _context.Tareas
                .Where(t => t.UsuarioId == usuarioId)
                .Select(t => t.Categoria)
                .Distinct()
                .ToListAsync();

            ViewBag.Filtros = new { estado, categoria, prioridad, fechaInicio, fechaFin };
            return View(tareas);
        }

        // GET: Tareas/Crear
        public IActionResult Crear()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            ViewBag.Estados = new List<string> { "Pendiente", "En Progreso", "Completada" };
            ViewBag.Prioridades = new List<string> { "Alta", "Media", "Baja" };
            return View();
        }

        // POST: Tareas/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Tarea tarea)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            if (ModelState.IsValid)
            {
                tarea.UsuarioId = usuarioId.Value;
                _context.Add(tarea);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Tarea creada exitosamente";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Estados = new List<string> { "Pendiente", "En Progreso", "Completada" };
            ViewBag.Prioridades = new List<string> { "Alta", "Media", "Baja" };
            return View(tarea);
        }

        // GET: Tareas/Editar/5
        public async Task<IActionResult> Editar(int? id)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            if (id == null)
                return NotFound();

            var tarea = await _context.Tareas
                .FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId);

            if (tarea == null)
                return NotFound();

            ViewBag.Estados = new List<string> { "Pendiente", "En Progreso", "Completada" };
            ViewBag.Prioridades = new List<string> { "Alta", "Media", "Baja" };
            return View(tarea);
        }

        // POST: Tareas/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Tarea tarea)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            if (id != tarea.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    tarea.UsuarioId = usuarioId.Value;
                    _context.Update(tarea);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Tarea actualizada exitosamente";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TareaExists(tarea.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Estados = new List<string> { "Pendiente", "En Progreso", "Completada" };
            ViewBag.Prioridades = new List<string> { "Alta", "Media", "Baja" };
            return View(tarea);
        }

        // GET: Tareas/Eliminar/5
        public async Task<IActionResult> Eliminar(int? id)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            if (id == null)
                return NotFound();

            var tarea = await _context.Tareas
                .FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId);

            if (tarea == null)
                return NotFound();

            return View(tarea);
        }

        // POST: Tareas/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            var tarea = await _context.Tareas
                .FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId);

            if (tarea != null)
            {
                _context.Tareas.Remove(tarea);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Tarea eliminada exitosamente";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Tareas/Reportes
        public async Task<IActionResult> Reportes()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            var tareas = await _context.Tareas
                .Where(t => t.UsuarioId == usuarioId)
                .ToListAsync();

            // Estadísticas
            ViewBag.TotalTareas = tareas.Count;
            ViewBag.TareasCompletadas = tareas.Count(t => t.Estado == "Completada");
            ViewBag.TareasPendientes = tareas.Count(t => t.Estado == "Pendiente");
            ViewBag.TareasEnProgreso = tareas.Count(t => t.Estado == "En Progreso");
            ViewBag.TareasVencidas = tareas.Count(t => t.FechaVencimiento.HasValue &&
                                                     t.FechaVencimiento < DateTime.Today &&
                                                     t.Estado != "Completada");

            // Datos para gráficos
            ViewBag.EstadisticasPorEstado = tareas
                .GroupBy(t => t.Estado)
                .Select(g => new { Estado = g.Key, Count = g.Count() })
                .ToList();

            ViewBag.EstadisticasPorPrioridad = tareas
                .GroupBy(t => t.Prioridad)
                .Select(g => new { Prioridad = g.Key, Count = g.Count() })
                .ToList();

            ViewBag.EstadisticasPorCategoria = tareas
                .GroupBy(t => t.Categoria)
                .Select(g => new { Categoria = g.Key, Count = g.Count() })
                .ToList();

            return View(tareas);
        }

        private bool TareaExists(int id)
        {
            return _context.Tareas.Any(e => e.Id == id);
        }
    }
}