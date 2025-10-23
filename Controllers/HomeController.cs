using Microsoft.AspNetCore.Mvc;

namespace GestionTareas.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            return RedirectToAction("Index", "Tareas");
        }
    }
}
