using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionTareas.Models;
using GestionTareas.Data;

namespace GestionTareas.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Usuarios (Solo administradores)
        public async Task<IActionResult> Index()
        {
            var usuarioRol = HttpContext.Session.GetString("UsuarioRol");
            if (usuarioRol != "administrador")
                return RedirectToAction("Index", "Tareas");

            var usuarios = await _context.Usuarios.ToListAsync();
            return View(usuarios);
        }

        // GET: Usuarios/Crear
        public IActionResult Crear()
        {
            var usuarioRol = HttpContext.Session.GetString("UsuarioRol");
            if (usuarioRol != "administrador")
                return RedirectToAction("Index", "Tareas");

            return View();
        }

        // POST: Usuarios/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Usuario usuario)
        {
            var usuarioRol = HttpContext.Session.GetString("UsuarioRol");
            if (usuarioRol != "administrador")
                return RedirectToAction("Index", "Tareas");

            if (ModelState.IsValid)
            {
                // Verificar si el email ya existe
                if (await _context.Usuarios.AnyAsync(u => u.Email == usuario.Email))
                {
                    ModelState.AddModelError("Email", "El email ya está registrado");
                    return View(usuario);
                }

                usuario.Password = HashPassword(usuario.Password);
                _context.Add(usuario);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Usuario creado exitosamente";
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        // GET: Usuarios/Editar/5
        public async Task<IActionResult> Editar(int? id)
        {
            var usuarioRol = HttpContext.Session.GetString("UsuarioRol");
            if (usuarioRol != "administrador")
                return RedirectToAction("Index", "Tareas");

            if (id == null)
                return NotFound();

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // POST: Usuarios/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Usuario usuario)
        {
            var usuarioRol = HttpContext.Session.GetString("UsuarioRol");
            if (usuarioRol != "administrador")
                return RedirectToAction("Index", "Tareas");

            if (id != usuario.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Si no se cambió la contraseña, mantener la actual
                    var usuarioExistente = await _context.Usuarios.AsNoTracking()
                        .FirstOrDefaultAsync(u => u.Id == id);

                    if (string.IsNullOrEmpty(usuario.Password))
                    {
                        usuario.Password = usuarioExistente.Password;
                    }
                    else
                    {
                        usuario.Password = HashPassword(usuario.Password);
                    }

                    _context.Update(usuario);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Usuario actualizado exitosamente";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(usuario.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        // GET: Usuarios/Eliminar/5
        public async Task<IActionResult> Eliminar(int? id)
        {
            var usuarioRol = HttpContext.Session.GetString("UsuarioRol");
            if (usuarioRol != "administrador")
                return RedirectToAction("Index", "Tareas");

            if (id == null)
                return NotFound();

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // POST: Usuarios/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuarioRol = HttpContext.Session.GetString("UsuarioRol");
            if (usuarioRol != "administrador")
                return RedirectToAction("Index", "Tareas");

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Usuario eliminado exitosamente";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }

        private string HashPassword(string password)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}